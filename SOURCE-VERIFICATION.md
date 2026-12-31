# QuickMeds v2.0.0 — source verification

SPT 5.0.1 IL2CPP port of the v1.2.0 SPT 4.1.6 source.

Reviewed port changes:
- .NET 10 and references to the selected SPT install's BepInEx 6, SPTushonka.Reflection and generated interop DLLs.
- BepInEx 6 `BasePlugin.Load`, `SPTushonka.Reflection.Il2Cpp.Il2CppInjection.RegisterAll`, and registered `QuickMedsRunner`.
- Plugin discovery through `IL2CPPChainloader.Instance.Plugins`.
- `SPTushonka.Reflection.Patching.ModulePatch` patch base.
- Direct access to IL2CPP properties for `MedsInHandsOperation._controller`, `ItemHandsController._player` and `MovementContext._player`.
- Finish and generated RemoveWithDelay cleanup; shared native Reset and AOT-inlined Remove methods are not patched.
- Existing embedded MIT notice and DLL-only runtime packaging retained.

## Verification still required
The authoring environment does not include the local SPT 5.0.1 interop assemblies or .NET SDK, so no successful compile is claimed. Run `build.ps1` against the real SPT 5.0.1 install, resolve any signature differences, then complete [TESTING.md](TESTING.md) in game. Do not treat this branch as a tested release until those steps pass.
