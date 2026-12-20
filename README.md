# Stationeers Mod Kit

Source-only MSBuild package (`net48`) for Stationeers BepInEx / StationeersLaunchPad mods: lifecycle hooks, Unity/`Thing` lifetime guards, singleton hosting, main-thread flush queues, Unity/slot/circuit/config helpers, persistence, binary I/O, formatting, soft cross-mod reflection/patching, and optional `LaunchPadBooster` peer dispatch.

## Usage

Import in your mod's `.csproj`:
```xml
<Import Project="../stationeers-modkit/StationeersModKit.props" />
```

Client-only mods without a `LaunchPadBooster` reference can omit the networking helpers by setting this above the `<Import>`:
```xml
<PropertyGroup>
	<StationeersModKitNetworking>false</StationeersModKitNetworking>
</PropertyGroup>
```

> For Major.Minor multiplayer version validation, use `LaunchPadBooster.Networking.VersionValidators.SameMinor(mod)` directly.

## Modules

- **`ModLifecycle`** (`src/Core/ModLifecycle.cs`, `ModLifecycle.Harmony.cs`): Per-mod registry for `WorldManager.ClearWorld`, `Prefab.Clear`, `Prefab.OnPrefabsLoaded`, `WorldManager.BeforeLoadDataFiles` / `AfterLoadDataFiles`, `InputPrefabs.PopulateList`, `Stationpedia.Initialize`, and plugin shutdown callbacks with exception isolation and automatic Harmony wiring.
- **`ThingLifetime`** (`src/Core/ThingLifetime.cs`, `ThingLifetime.Pure.cs`): Alive guards (`IsAlive`, `TryFindAlive<T>`), camera visibility culling (`IsVisibleToCamera`), `SanitizeFloat`, and ISO-8601 build timestamps (`ParseBuildTime`, `FormatLocalBuildTime`).
- **`SingletonHost<T>`** (`src/Core/SingletonHost.cs`): Lazy `DontDestroyOnLoad` `MonoBehaviour` host with `GetOrCreate`, `Destroy`, and `NotifyDestroyed`.
- **`MainThreadFlushQueue<TKey>`** (`src/Core/MainThreadFlushQueue.cs`): Thread-safe, deduplicated queue for marshalling off-thread simulation/IC10 updates onto the Unity main thread with optional throttling.
- **`ComponentLookup`** (`src/Core/ComponentLookup.cs`): Unity-safe `GetOrAdd<T>`, `FindInSelfOrChildren<T>`, and `FindBoxCollider`.
- **`IScrollCycleItem` & `InteractionHelper`** (`src/Core/InteractionHelper.cs`): Held-item scroll cycling, passive tooltip line appending, plain-string `DelayedActionFailure`, and recursive `FindInSlotTree<T>`.
- **`CircuitHolderHelper`** (`src/Core/CircuitHolderHelper.cs`): Off-thread-safe `GetChip` / `TryGetChip` for seated `ProgrammableChip` lookup on `ICircuitHolder`.
- **`ConfigHelper`** (`src/Core/ConfigHelper.cs`): Null-safe `Read<T>` for BepInEx `ConfigEntry<T>` with fallback.
- **`LogicValueHelper`** (`src/Core/LogicValueHelper.cs`): IC10 `double`-to-`int` rounding and clamping (`ClampToInt`, ranged overloads, `NaN` guards).
- **`PayloadEncoding`** (`src/Core/PayloadEncoding.cs`): UTF-8 Base64 `Encode`, `Decode`, and `TryDecode` for delimiter-separated payloads.
- **`ThingStatePersistence`** (`src/Core/ThingStatePersistence.cs`): Prefixed `InteractableState` persistence inside `ThingSaveData.States`, including `WriteXml<T>` / `TryReadXml<T>`.
- **`BinaryIoHelper`** (`src/Core/BinaryIoHelper.cs`): Length-prefixed, max-bounded `WriteByteArray` / `ReadByteArray` and count-prefixed `WriteIdBytePairs<T>` / `ReadIdBytePairs` for `RocketBinaryWriter` / `RocketBinaryReader`.
- **`UnitFormatting` & `KeyLabelFormatter`** (`src/Core/UnitFormatting.cs`, `src/Core/KeyLabelFormatter.cs`): Metric unit/IC10/duration/percentage formatters, compact `KeyCode` labels, and key-held checks.
- **`AssemblyProbe`, `SoftTypeProbe` & `SoftModCompat`** (`src/Compat/SoftModCompat.cs`): `AppDomain.AssemblyLoad`-driven zero-allocation re-probing, exception-safe type lookup across non-dynamic assemblies, and guarded runtime Harmony patching (`TryPatch`).
- **`Networking.NetworkMessageExtensions`** (`src/Networking/NetworkMessageExtensions.cs`): `SendToPeers` / `SendToPeersExcept` dispatching via `SendAll` on server and `SendToHost` on client.

## Contributing

AI tools are used for C# coding assistance only; design, review, and in-game testing are human-led.

## Licence

[MIT License](LICENSE).
