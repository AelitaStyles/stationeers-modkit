# Stationeers Mod Kit Agent Notes

## Structure & Consumption
- Source-only MSBuild `.props` package (`StationeersModKit.props`); compiles directly into consuming mods' assemblies with zero extra runtime DLLs or BepInEx dependency collisions.
- `src/**/*.cs` excluding `src/Networking/**/*.cs` (`src/Audio/`, `src/Compat/`, `src/Core/`, `src/Gameplay/`, `src/Security/`, `src/Storage/`) compile with `LinkBase="StationeersModKit"`.
- `src/Networking/**/*.cs` compiles with `LinkBase="StationeersModKit/Networking"` when `$(StationeersModKitNetworking) != 'false'`. Client-only mods without `LaunchPadBooster` set `<StationeersModKitNetworking>false</StationeersModKitNetworking>`.

## Design Invariants
- Target `net48` with `LangVersion latest`; avoid nullable reference type syntax or .NET 5+ APIs so any Stationeers mod project can import it cleanly.
- Keep `ModLifecycle` an instance class (never a single shared static) so independent mods own isolated registries.
- Never permanently cache negative cross-mod reflection checks; use `AssemblyProbe` (driven by `AppDomain.CurrentDomain.AssemblyLoad` with a `volatile bool` dirty flag; call `Dispose()` on plugin shutdown) or `SoftTypeProbe` (which automatically unsubscribes once its target type resolves) so newly loaded assemblies trigger a fresh probe without per-frame allocations.
- Use `LaunchPadBooster.Networking.VersionValidators.SameMinor(mod)` directly for version validation; keep `src/Networking/` focused on genuinely missing LPB helpers such as `NetworkMessageExtensions.SendToPeers`.
- Guard all runtime Harmony patches and type lookups against reflection/patching exceptions so optional third-party mod integrations fail softly.
- Never use Harmony `__state` parameters in source-imported kit patch classes: HarmonyX keys `__state` locals by `DeclaringType.FullName` (not assembly-qualified name), so two mods importing the kit will clobber each other's `__state`. Use per-assembly `[ThreadStatic]` storage instead.

## Conventions
- Tabs, file-scoped namespaces (`Stationeers.ModKit` / `Stationeers.ModKit.Networking`), `// SPDX-License-Identifier: MIT` header on `.cs` files, British English in comments/docs, concise XML `<summary>` docs on all public types and members.
