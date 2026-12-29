# BlackHawk QuickMeds — SPT 5.0.1 v2.0.0

This is the SPT 5.0.1 client-side port of BlackHawk QuickMeds. The `spt-5.0.1` branch is kept separate from the SPT 4.1.6 release.

## Features
- Sprint while using normal medicine, with independent movement controls for splints and surgery.
- Heal auto-cancel for heal/repair items.
- Adaptive medicine timing and animation for standing, walking and sprinting.
- Live retargeting when movement changes during an application.
- Grouped pill and injector switches, plus per-template switches for other medicine.
- Food/drink remain vanilla.
- Local-player ownership checks and compatibility detection for Fika, Make Meds Great Again, HealingAutoCancel and ContinuousHealing.

## Requirements
- SPT 5.0.1 (EFT client 1.3.5.1.48982).
- Launch SPT once after installation/update so BepInEx generates `BepInEx\interop\Assembly-CSharp.dll`.
- .NET 10 SDK to compile.
- BepInEx 6 / IL2CPP and the SPT 5 client libraries from the same install.

Client plugin only; no server mod or profile migration.

## Build
```powershell
.\build.ps1 -SptPath "C:\SPT 5"
```

The script compiles against the selected install's own interop DLLs. It does not write into the SPT folder. Output:
- `dist\QuickMeds.dll`
- `dist\BlackHawk-QuickMeds-SPT-5.0.1-v2.0.0.zip`
- `dist\BUILD-INFO.txt`

The runtime ZIP contains only `BepInEx/plugins/QuickMeds/QuickMeds.dll`. Do not install a build if compilation reports errors. This source branch has not yet been compiled against your local SPT interop files.

## Settings
F12 sections: Movement, Healing, Healing speed, Per-medicine QuickMeds, Debug. Pills and injectors default OFF; other individually listed medicines default ON, matching v1.2.0.

## Timing behavior
QuickMeds leaves the initial MedEffect Added/start-delay phase vanilla. When the exact locally-owned MedEffect reaches Started, it adjusts running work time through EFT's `AddWorkTime(..., reset: true)` path and applies the same multiplier to the medicine animator. Movement changes during Started preserve treatment progress and retarget timing/animation together.

## SPT 5 implementation notes
- BepInEx 6 `BasePlugin.Load` and .NET 10.
- Injected runner registered with `Il2CppInjection.RegisterAll` handles delayed medicine-catalog binding.
- Patches use `SPTushonka.Reflection.Patching.ModulePatch`.
- IL2CPP fields exposed as properties are read directly (`MedsInHandsOperation._controller`, `MovementContext._player`).
- The shared/native Reset hook is omitted; Remove cleanup hooks the generated `RemoveWithDelay` state machine instead.

See [TESTING.md](TESTING.md) and [SOURCE-VERIFICATION.md](SOURCE-VERIFICATION.md) before considering it a tested release. MIT licensed; see [LICENSE](LICENSE).
