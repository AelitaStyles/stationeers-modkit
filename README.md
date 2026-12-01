# Stationeers Mod Kit

Zero-dependency source package for Stationeers BepInEx / StationeersLaunchPad mods providing shared lifetime guards, per-mod lifecycle teardown registries, soft cross-mod reflection and Harmony patching utilities, and `LaunchPadBooster` Major.Minor version validation.

## Usage

Import in your mod's `.csproj`:
```xml
<Import Project="../stationeers-modkit/StationeersModKit.props" />
```

Client-only mods that do not reference `LaunchPadBooster` can opt out of the networking helpers:
```xml
<PropertyGroup>
	<StationeersModKitNetworking>false</StationeersModKitNetworking>
</PropertyGroup>
```

## Modules

- **`Stationeers.ModKit.ThingLifetime`** (`src/Core/ThingLifetime.cs`): Unity/`Thing` alive checks (`IsAlive`), `SanitizeFloat`, and ISO-8601 `ParseBuildTime`.
- **`Stationeers.ModKit.ModLifecycle`** (`src/Core/ModLifecycle.cs`): Per-mod instance registry for `WorldManager.ClearWorld`, `Prefab.Clear`, and plugin shutdown callbacks with isolated exception handling.
- **`Stationeers.ModKit.AssemblyProbe` & `SoftModCompat`** (`src/Compat/SoftModCompat.cs`): Assembly-count-aware re-probing, safe `AccessTools.TypeByName` lookup, and guarded runtime Harmony patching.
- **`Stationeers.ModKit.Networking.MajorMinorVersionValidator`** (`src/Networking/MajorMinorVersionValidator.cs`): `LaunchPadBooster.Networking.IVersionValidator` comparing Major.Minor versions so patch releases interoperate cleanly.

## Contributing

AI tools are used for C# coding assistance only; design, review, and in-game testing are human-led.

## Licence

[MIT License](LICENSE).
