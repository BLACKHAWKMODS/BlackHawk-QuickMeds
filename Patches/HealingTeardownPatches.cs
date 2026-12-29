using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System;
using System.Reflection;

namespace QuickMeds.Patches
{
    /// <summary>
    /// Owner-aware teardown for SPT 5 IL2CPP.
    /// Reset is not patched because its native body is shared with unrelated reset methods.
    /// Remove is AOT-inlined into the generated RemoveWithDelay state machine.
    /// </summary>
    internal class HealingFinishedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.DeclaredMethod(
                typeof(Player.MedsController.MedsInHandsOperation),
                nameof(Player.MedsController.MedsInHandsOperation.Finish));

        [PatchPrefix]
        private static void Prefix(
            Player.MedsController.MedsInHandsOperation __instance,
            out Player.MedsController __state)
        {
            __state = HealSpeed.GetOperationController(__instance);
        }

        [PatchPostfix]
        private static void Postfix(Player.MedsController __state)
        {
            try { HealSpeed.ClearIfOwner(__state, "finish"); }
            catch (Exception ex) { Plugin.LogSource?.LogError($"QuickMeds: finish teardown failed.\n{ex}"); }
        }
    }

    internal class HealingRemovedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.DeclaredMethod(
                typeof(Player.MedsController._RemoveWithDelay_d__27),
                "MoveNext");

        [PatchPostfix]
        private static void Postfix(Player.MedsController._RemoveWithDelay_d__27 __instance)
        {
            try
            {
                if (__instance == null || __instance.__1__state != -2)
                    return;

                HealSpeed.ClearIfOwner(__instance.__4__this, "remove");
            }
            catch (Exception ex) { Plugin.LogSource?.LogError($"QuickMeds: remove teardown failed.\n{ex}"); }
        }
    }
}
