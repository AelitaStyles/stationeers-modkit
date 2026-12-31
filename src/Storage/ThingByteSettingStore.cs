// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Globalization;
using Assets.Scripts.Networking;
using Assets.Scripts.Objects;

namespace Stationeers.ModKit;

/// <summary>
/// Thread-safe per-<see cref="Thing.ReferenceId"/> store for compact byte-packed settings,
/// backed by <see cref="ThingStatePersistence"/> for saves and <see cref="BinaryIoHelper"/>
/// for multiplayer join snapshots.
/// </summary>
public sealed class ThingByteSettingStore<T> {
	private readonly ThingValueStoreCore<T> _core;
	private readonly string _statePrefix;
	private readonly Func<T, byte> _pack;
	private readonly Func<byte, T> _unpack;
	private readonly int _maxJoinEntries;

	/// <summary>Creates a byte-packed setting store.</summary>
	public ThingByteSettingStore(
		string statePrefix,
		T defaultValue,
		Func<T, bool> isDefault,
		Func<T, byte> pack,
		Func<byte, T> unpack,
		int maxJoinEntries = 32768
	) {
		_statePrefix = statePrefix ?? throw new ArgumentNullException(nameof(statePrefix));
		_core = new ThingValueStoreCore<T>(defaultValue, isDefault);
		_pack = pack ?? throw new ArgumentNullException(nameof(pack));
		_unpack = unpack ?? throw new ArgumentNullException(nameof(unpack));
		_maxJoinEntries = maxJoinEntries;
	}

	/// <summary>Returns the stored value for <paramref name="thingId"/>, or the configured default.</summary>
	public T Get(long thingId) => _core.Get(thingId);

	/// <summary>Updates or evicts (when default) the local value for <paramref name="thingId"/>.</summary>
	public void SetLocal(long thingId, T value) => _core.SetLocal(thingId, value);

	/// <summary>Evicts any stored value for <paramref name="thingId"/>.</summary>
	public void Remove(long thingId) => _core.Remove(thingId);

	/// <summary>Writes a non-default setting into <paramref name="saveData"/>.</summary>
	public void WriteToSaveData(long thingId, ThingSaveData saveData) {
		if (saveData == null) {
			return;
		}
		T value = Get(thingId);
		if (_core.IsDefault(value)) {
			return;
		}
		ThingStatePersistence.Write(saveData, _statePrefix, _pack(value).ToString(CultureInfo.InvariantCulture));
	}

	/// <summary>Restores a setting from <paramref name="saveData"/> into local storage.</summary>
	public bool ReadFromSaveData(long thingId, ThingSaveData saveData, Action<long, T> onApplied = null) {
		if (thingId <= 0 || saveData == null) {
			return false;
		}
		if (!ThingStatePersistence.TryRead(saveData, _statePrefix, out string raw)
			|| !byte.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out byte packed)) {
			return false;
		}
		T parsed = _unpack(packed);
		SetLocal(thingId, parsed);
		onApplied?.Invoke(thingId, parsed);
		return true;
	}

	/// <summary>Serialises all non-default entries to <paramref name="writer"/> using <see cref="BinaryIoHelper"/>.</summary>
	public void SerializeJoinSnapshot(RocketBinaryWriter writer) {
		BinaryIoHelper.WriteIdBytePairs(writer, _core.SnapshotAll(), _pack);
	}

	/// <summary>Deserialises a join snapshot from <paramref name="reader"/> on remote multiplayer clients.</summary>
	public bool DeserializeJoinSnapshot(RocketBinaryReader reader, Action<long, T> onApplied = null) {
		bool isRemoteClient = NetworkRoles.IsRemoteClient;
		if (isRemoteClient) {
			Clear();
		}
		return BinaryIoHelper.ReadIdBytePairs(reader, _maxJoinEntries, (id, packed) => {
			if (!isRemoteClient || id <= 0) {
				return;
			}
			T parsed = _unpack(packed);
			SetLocal(id, parsed);
			onApplied?.Invoke(id, parsed);
		});
	}

	/// <summary>Clears all cached entries.</summary>
	public void Clear() => _core.Clear();
}
