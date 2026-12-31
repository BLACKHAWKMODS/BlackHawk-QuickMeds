# Changelog

## v2.0.0 — SPT 5.0.1 port
- Ported from BepInEx 5 / Mono to BepInEx 6 / IL2CPP and .NET 10.
- Switched references to SPT 5 interop assemblies and SPTushonka.Reflection.
- Uses the SPT 5 `SPTushonka.Reflection.Il2Cpp` namespace for IL2CPP class registration.
- Added injected runner for delayed per-medicine F12 catalog binding.
- Replaced Chainloader plugin discovery with IL2CPPChainloader.
- Updated patch access to generated IL2CPP properties.
- Replaced inlined Remove target with the generated RemoveWithDelay state machine.
- Removed the shared native Reset patch.
- Preserved v1.2.0 gameplay rules, configuration keys, category defaults and client-only package.
- Build and in-game verification against an installed SPT 5.0.1 client remain required.

## v1.2.0 — SPT 4.1.6
Stable release with adaptive timing/animation, per-medicine controls, medicine classification fixes and DLL-only packaging.
