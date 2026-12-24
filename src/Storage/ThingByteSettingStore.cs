// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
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
	private readonly ConcurrentDictionary<long, T> _values = new();
	private readonly string _statePrefix;
	private readonly T _defaultValue;
	private readonly Func<T, bool> _isDefault;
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
		_defaultValue = defaultValue;
		_isDefault = isDefault ?? throw new ArgumentNullException(nameof(isDefault));
		_pack = pack ?? throw new ArgumentNullException(nameof(pack));
		_unpack = unpack ?? throw new ArgumentNullException(nameof(unpack));
		_maxJoinEntries = maxJoinEntries;
	}

	/// <summary>Returns the stored value for <paramref name="thingId"/>, or the configured default.</summary>
	public T Get(long thingId) {
		if (thingId <= 0) {
			return _defaultValue;
		}
		return _values.TryGetValue(thingId, out T value) ? value : _defaultValue;
	}

	/// <summary>Updates or evicts (when default) the local value for <paramref name="thingId"/>.</summary>
	public void SetLocal(long thingId, T value) {
		if (thingId <= 0) {
			return;
		}
		if (_isDefault(value)) {
			_values.TryRemove(thingId, out _);
		} else {
			_values[thingId] = value;
		}
	}

	/// <summary>Evicts any stored value for <paramref name="thingId"/>.</summary>
	public void Remove(long thingId) {
		if (thingId > 0) {
			_values.TryRemove(thingId, out _);
		}
	}

	/// <summary>Writes a non-default setting into <paramref name="saveData"/>.</summary>
	public void WriteToSaveData(long thingId, ThingSaveData saveData) {
		if (saveData == null) {
			return;
		}
		T value = Get(thingId);
		if (_isDefault(value)) {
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
		List<KeyValuePair<long, T>> entries = new();
		foreach (KeyValuePair<long, T> kvp in _values) {
			if (kvp.Key > 0 && !_isDefault(kvp.Value)) {
				entries.Add(kvp);
			}
		}
		BinaryIoHelper.WriteIdBytePairs(writer, entries, _pack);
	}

	/// <summary>Deserialises a join snapshot from <paramref name="reader"/> on remote multiplayer clients.</summary>
	public bool DeserializeJoinSnapshot(RocketBinaryReader reader, Action<long, T> onApplied = null) {
		bool isRemoteClient = NetworkManager.IsClient && !NetworkManager.IsServer;
		if (isRemoteClient) {
			_values.Clear();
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
	public void Clear() => _values.Clear();
}
