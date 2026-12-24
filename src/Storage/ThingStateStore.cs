// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts.Networking;
using Assets.Scripts.Objects;

namespace Stationeers.ModKit;

/// <summary>
/// Stationeers persistence (<see cref="ThingStatePersistence"/>) and multiplayer join-snapshot
/// (<see cref="BinaryIoHelper"/>) methods for <see cref="ThingStateStore{T}"/>.
/// </summary>
public sealed partial class ThingStateStore<T> {
	/// <summary>Writes a non-default state into <paramref name="saveData"/>.</summary>
	public void WriteToSaveData(long thingId, ThingSaveData saveData) {
		if (saveData == null) {
			return;
		}
		T value = Get(thingId);
		if (_isDefault(value)) {
			return;
		}
		ThingStatePersistence.Write(saveData, _statePrefix, _encode(value));
	}

	/// <summary>Restores a state from <paramref name="saveData"/> into local storage.</summary>
	public bool ReadFromSaveData(long thingId, ThingSaveData saveData, Action<long, T> onApplied = null) {
		if (thingId <= 0 || saveData == null) {
			return false;
		}
		if (!ThingStatePersistence.TryRead(saveData, _statePrefix, out string raw) || !_tryDecode(raw, out T parsed)) {
			return false;
		}
		SetLocal(thingId, parsed);
		onApplied?.Invoke(thingId, parsed);
		return true;
	}

	/// <summary>Serialises all non-default entries to <paramref name="writer"/>.</summary>
	public void SerializeJoinSnapshot(RocketBinaryWriter writer) {
		BinaryIoHelper.WriteIdStringPairs(writer, SnapshotAll(), _encode);
	}

	/// <summary>Deserialises a join snapshot from <paramref name="reader"/> on remote multiplayer clients.</summary>
	public bool DeserializeJoinSnapshot(RocketBinaryReader reader, Action<long, T> onApplied = null) {
		bool isRemoteClient = NetworkManager.IsClient && !NetworkManager.IsServer;
		if (isRemoteClient) {
			_values.Clear();
		}
		return BinaryIoHelper.ReadIdStringPairs(reader, _maxJoinEntries, (id, encoded) => {
			if (!isRemoteClient || id <= 0 || !_tryDecode(encoded, out T parsed)) {
				return;
			}
			SetLocal(id, parsed);
			onApplied?.Invoke(id, parsed);
		});
	}
}
