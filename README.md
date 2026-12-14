# Stationeers Mod Kit

Zero-dependency source package for Stationeers BepInEx / StationeersLaunchPad mods providing shared lifetime guards, per-mod lifecycle teardown registries, soft cross-mod reflection and Harmony patching utilities, persistence/encoding/formatting helpers, and optional `LaunchPadBooster` networking helpers.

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

> For Major.Minor multiplayer version validation, use `LaunchPadBooster.Networking.VersionValidators.SameMinor(mod)` directly.

## Modules

- **`Stationeers.ModKit.ThingLifetime`** (`src/Core/ThingLifetime.cs`): Unity/`Thing`/reflection-object alive checks (`IsAlive`), camera visibility culling (`IsVisibleToCamera`), `SanitizeFloat`, and ISO-8601 `ParseBuildTime`.
- **`Stationeers.ModKit.ModLifecycle`** (`src/Core/ModLifecycle.cs`, `ModLifecycle.Harmony.cs`): Per-mod instance registry for `WorldManager.ClearWorld`, `Prefab.Clear`, `Prefab.OnPrefabsLoaded`, and plugin shutdown callbacks with isolated exception handling.
- **`Stationeers.ModKit.LogicValueHelper`** (`src/Core/LogicValueHelper.cs`): Safe IC10 double-to-int rounding and clamping (`ClampToInt`, including ranged overloads with `NaN` guards).
- **`Stationeers.ModKit.PayloadEncoding`** (`src/Core/PayloadEncoding.cs`): UTF-8 Base64 `Encode`, `Decode`, and `TryDecode` helpers for delimiter-separated payloads.
- **`Stationeers.ModKit.ThingStatePersistence`** (`src/Core/ThingStatePersistence.cs`): Prefixed `InteractableState` persistence inside vanilla/third-party `ThingSaveData.States`, including `WriteXml<T>` / `TryReadXml<T>`.
- **`Stationeers.ModKit.BinaryIoHelper`** (`src/Core/BinaryIoHelper.cs`): Length-prefixed, max-bounded `WriteByteArray` / `ReadByteArray` helpers for `RocketBinaryWriter` / `RocketBinaryReader`.
- **`Stationeers.ModKit.UnitFormatting` & `KeyLabelFormatter`** (`src/Core/UnitFormatting.cs`, `src/Core/KeyLabelFormatter.cs`): Pure metric unit/IC10 formatters (`FormatPowerWatts`, `FormatPressureKpa`, `FormatCelsiusFromKelvin`, `FormatDistanceMetres`, `FormatLogicValue`) and compact `KeyCode` tooltip labels (`FormatKeyName`).
- **`Stationeers.ModKit.AssemblyProbe` & `SoftModCompat`** (`src/Compat/SoftModCompat.cs`): `AppDomain.AssemblyLoad`-driven zero-allocation re-probing, safe `AccessTools.TypeByName` lookup, and guarded runtime Harmony patching (`TryPatch`).
- **`Stationeers.ModKit.Networking.NetworkMessageExtensions`** (`src/Networking/NetworkMessageExtensions.cs`): `SendToPeers(this INetworkMessage)` helper dispatching via `SendAll(-1)` on server and `SendToHost()` on client.

## Contributing

AI tools are used for C# coding assistance only; design, review, and in-game testing are human-led.

## Licence

[MIT License](LICENSE).
