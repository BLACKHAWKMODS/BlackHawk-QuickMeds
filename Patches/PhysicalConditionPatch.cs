using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;

namespace QuickMeds.Patches
{
    internal class PhysicalConditionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.DeclaredMethod(
                typeof(MovementContext),
                nameof(MovementContext.SetPhysicalCondition));

        [PatchPrefix]
        private static bool Prefix(
            MovementContext __instance,
            EPhysicalCondition c,
            bool val,
            ref bool __result)
        {
            try
            {
                if (c != EPhysicalCondition.UsingMeds && c != EPhysicalCondition.HealingLegs)
                    return true;

                // SPT 5 IL2CPP exposes MovementContext._player as an interop property.
                Player player = __instance?._player;
                if (!ModEnvironment.IsLocalLivingPlayer(player))
                    return true;

                if (!val)
                    return true;

                if (player.HandsController is not Player.MedsController liveMeds ||
                    !HealSpeed.IsMedicineItem(liveMeds.Item) ||
                    !Plugin.IsMedicineEnabled(liveMeds.Item))
                    return true;

                bool usingSurgeryItem = IsSurgeryOrSplint(player);

                if (Plugin.LogHealSpeed)
                {
                    Plugin.LogSource?.LogInfo(
                        $"QuickMedsDBG: CONDITION {c} surgeryOrSplint={usingSurgeryItem} {DescribeItem(player)} " +
                        $"sprintMeds={Plugin.SprintWhileUsingMeds} walkSurgery={Plugin.WalkWhileUsingSurgery} " +
                        $"sprintSurgery={Plugin.SprintWhileUsingSurgery}");
                }

                if (c == EPhysicalCondition.HealingLegs)
                {
                    if (Plugin.WalkWhileUsingSurgery)
                    {
                        __result = false;
                        return false;
                    }
                    return true;
                }

                bool allowSprint = usingSurgeryItem
                    ? Plugin.SprintWhileUsingSurgery
                    : Plugin.SprintWhileUsingMeds;

                if (allowSprint)
                {
                    __result = false;
                    return false;
                }
                return true;
            }
            catch (Exception ex)
            {
                Plugin.LogSource?.LogError(
                    $"QuickMeds: movement-condition check failed; vanilla condition preserved.\n{ex}");
                return true;
            }
        }

        private static bool IsSurgeryOrSplint(Player player)
        {
            if (player?.HandsController is not Player.MedsController meds)
                return false;
            if (meds.Item is not Meds med)
                return false;

            var effects = med.HealthEffectsComponent;
            if (effects == null)
                return false;
            if (effects.AffectsAny(SurgeryEffect))
                return true;
            if (!effects.AffectsAny(FractureEffect))
                return false;
            return med is Medical;
        }

        private static string DescribeItem(Player player)
        {
            if (player?.HandsController is not Player.MedsController meds)
                return "[no-meds-controller]";
            if (meds.Item is not Meds med)
                return "[not-meds-item]";

            var effects = med.HealthEffectsComponent;
            var medKit = med.MedKitComponent;
            return $"[item={med.TemplateId} type={med.GetType().Name} medicalClass={med is Medical} " +
                   $"destroyed={effects?.AffectsAny(SurgeryEffect)} fracture={effects?.AffectsAny(FractureEffect)} " +
                   $"maxHp={(medKit == null ? -1 : medKit.MaxHpResource)}]";
        }

        private static readonly EDamageEffectType[] SurgeryEffect = { EDamageEffectType.DestroyedPart };
        private static readonly EDamageEffectType[] FractureEffect = { EDamageEffectType.Fracture };
    }
}
