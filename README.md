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

- **Core (`src/Core/`)**: `ModLifecycle` (`ModLifecycle.cs`, `ModLifecycle.Harmony.cs`), `ThingLifetime` (`ThingLifetime.cs`, `ThingLifetime.Pure.cs`), `SingletonHost<T>`, `MainThreadFlushQueue<TKey>`, `ComponentLookup`, `ConfigHelper`, `UnitFormatting`, `KeyLabelFormatter`, and `StationeersHash`.
- **Gameplay (`src/Gameplay/`)**: `IScrollCycleItem` & `InteractionHelper`, `AttackInteractionHelper`, `DoorControlHelper`, `InventoryTraversal`, `LogicScrewHelper`, `LogicValueHelper`, `CircuitHolderHelper`, `FabricatorFirmwareTracker<TFabricator>`, `DiegeticFirmwareUploadBridge`, and `SyntheticCommsContactHelper`.
- **Storage & I/O (`src/Storage/`)**: `PayloadEncoding`, `ThingStatePersistence`, `ThingStateStore<T>` (`ThingStateStore.cs`, `ThingStateStore.Pure.cs`), `ThingByteSettingStore<T>`, `WorldSidecarStorage`, `BinaryIoHelper`, `NetworkChunkBuffer`, and `NativeDllLoader`.
- **Audio (`src/Audio/`)**: `PcmRingBuffer`, `SpatialAudioHelper`, and `SpeakerAcousticsHelper`.
- **Security (`src/Security/`)**: `PublicUrlValidator`, `ClientAccessList` (`ClientAccessListXml`), and `ServerPolicyConfig` (`StreamPolicyMode`).
- **Compat (`src/Compat/`)**: `AssemblyProbe`, `SoftTypeProbe`, and `SoftModCompat` (`AppDomain.AssemblyLoad`-driven zero-allocation re-probing, exception-safe lookup across non-dynamic assemblies, and guarded runtime Harmony patching).
- **Networking (`src/Networking/`, opt-out via `StationeersModKitNetworking=false`)**: `NetworkMessageExtensions` (`SendToPeers`, `SendToPeersExcept`, `SendToClientId`), `BoardPayloadMessageBase<T>`, `StreamPolicyMessageBase`, `ThingByteSyncMessage`, and `HeldItemValidation`.

## Contributing

AI tools are used for C# coding assistance only; design, review, and in-game testing are human-led.

## Licence

[MIT Licence](LICENSE).
