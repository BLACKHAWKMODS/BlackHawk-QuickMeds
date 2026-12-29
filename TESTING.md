# QuickMeds v2.0.0 — SPT 5.0.1 test checklist

## Build and startup
- Launch SPT 5.0.1 once to generate `BepInEx\interop`.
- Run `.\build.ps1 -SptPath "C:\SPT 5"` with .NET 10 SDK.
- Confirm zero compiler errors and inspect the DLL-only ZIP.
- Verify plugin load, component registration and every required ModulePatch target in LogOutput.log.
- Wait for the medicine F12 catalog-ready log.

## F12/catalog
- Check section order, pills OFF and injectors OFF defaults.
- Morphine belongs to injectors; balm-style Drugs remain individual.
- Medkits, bandages, splints and surgery kits appear as individual medicines.
- Disabling walk for splints/surgery also forces sprint OFF.
- Existing v1.2.0 config values remain present after update.

## Movement and adaptive speed
- Test normal medicine walk/sprint toggles.
- Test splint and surgery walk/sprint toggles independently.
- Disable an individual medicine and confirm its movement/timing remain vanilla.
- Confirm food and drink are unaffected.
- Compare standing, walking and sprinting speeds.
- Change movement during an active application; treatment progress, animation and timing must remain synchronized.
- Test all multipliers at 1.00 and adaptive speed OFF.
- Interrupt treatment and swap limbs; confirm no stuck movement or medicine-hands state.

## Auto-cancel
- Full-health limb cancels; ongoing bleeding and fracture treatment do not cancel early.
- Empty medkit resource cancels.
- Pills/injectors do not use the body-part-full heuristic.
- With HealingAutoCancel installed, QuickMeds does not run its internal watcher.

## Compatibility and teardown
- Confirm MMGA causes QuickMeds movement patch to stand down.
- Test ContinuousHealing chained body-part effects.
- In Fika, remote-player healing must not change local tracking.
- Finish, cancel and interrupt healing; confirm animator returns to its previous value and no stale session persists.
- Preserve `dist/BUILD-INFO.txt` with bug reports.
