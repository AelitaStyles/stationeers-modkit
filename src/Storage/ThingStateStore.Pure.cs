// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Stationeers.ModKit;

/// <summary>
/// Shared thread-safe in-memory per-Thing value store backing both <see cref="ThingStateStore{T}"/>
/// and <see cref="ThingByteSettingStore{T}"/>.
/// </summary>
internal sealed class ThingValueStoreCore<T> {
	private readonly ConcurrentDictionary<long, T> _values = new();
	private readonly T _defaultValue;
	private readonly Func<T, bool> _isDefault;

	public ThingValueStoreCore(T defaultValue, Func<T, bool> isDefault) {
		_defaultValue = defaultValue;
		_isDefault = isDefault ?? throw new ArgumentNullException(nameof(isDefault));
	}

	public bool IsDefault(T value) => _isDefault(value);

	public T Get(long thingId) {
		if (thingId <= 0) {
			return _defaultValue;
		}
		return _values.TryGetValue(thingId, out T value) ? value : _defaultValue;
	}

	public bool HasCustomState(long thingId) =>
		thingId > 0 && _values.TryGetValue(thingId, out T value) && !_isDefault(value);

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

	public void Remove(long thingId) {
		if (thingId > 0) {
			_values.TryRemove(thingId, out _);
		}
	}

	public void Clear() => _values.Clear();

	public List<KeyValuePair<long, T>> SnapshotAll() {
		var result = new List<KeyValuePair<long, T>>();
		foreach (KeyValuePair<long, T> kvp in _values) {
			if (kvp.Key > 0 && !_isDefault(kvp.Value)) {
				result.Add(kvp);
			}
		}
		return result;
	}
}

/// <summary>
/// Thread-safe per-Thing reference ID store for string-encoded multi-field settings.
/// Pure in-memory operations live in this partial so pure-C# unit test projects can link it
/// without Unity or Stationeers assembly references.
/// </summary>
public sealed partial class ThingStateStore<T> {
	/// <summary>Parser delegate decoding a persisted string back into <typeparamref name="T"/>.</summary>
	public delegate bool TryDecodeDelegate(string encoded, out T value);

	private readonly ThingValueStoreCore<T> _core;
	private readonly string _statePrefix;
	private readonly Func<T, string> _encode;
	private readonly TryDecodeDelegate _tryDecode;
	private readonly int _maxJoinEntries;

	/// <summary>Creates a string-encoded state store.</summary>
	public ThingStateStore(
		string statePrefix,
		T defaultValue,
		Func<T, bool> isDefault,
		Func<T, string> encode,
		TryDecodeDelegate tryDecode,
		int maxJoinEntries = 32768
	) {
		_statePrefix = statePrefix ?? throw new ArgumentNullException(nameof(statePrefix));
		_core = new ThingValueStoreCore<T>(defaultValue, isDefault);
		_encode = encode ?? throw new ArgumentNullException(nameof(encode));
		_tryDecode = tryDecode ?? throw new ArgumentNullException(nameof(tryDecode));
		_maxJoinEntries = maxJoinEntries;
	}

	/// <summary>Persistence key prefix used when writing to <c>ThingSaveData.States</c>.</summary>
	public string StatePrefix => _statePrefix;

	/// <summary>Maximum number of entries accepted when deserialising a multiplayer join snapshot.</summary>
	public int MaxJoinEntries => _maxJoinEntries;

	/// <summary>Encodes <paramref name="value"/> using the configured serialiser.</summary>
	public string Encode(T value) => _encode(value);

	/// <summary>Decodes <paramref name="encoded"/> using the configured parser.</summary>
	public bool TryDecode(string encoded, out T value) => _tryDecode(encoded, out value);

	/// <summary>Returns the stored value for <paramref name="thingId"/>, or the configured default.</summary>
	public T Get(long thingId) => _core.Get(thingId);

	/// <summary>Returns <c>true</c> when <paramref name="thingId"/> has a non-default stored value.</summary>
	public bool HasCustomState(long thingId) => _core.HasCustomState(thingId);

	/// <summary>Updates or evicts (when default) the local value for <paramref name="thingId"/>.</summary>
	public void SetLocal(long thingId, T value) => _core.SetLocal(thingId, value);

	/// <summary>Evicts any stored value for <paramref name="thingId"/>.</summary>
	public void Remove(long thingId) => _core.Remove(thingId);

	/// <summary>Clears all stored values on world unload.</summary>
	public void Clear() => _core.Clear();

	/// <summary>Copies all active non-default entries for serialisation.</summary>
	public List<KeyValuePair<long, T>> SnapshotAll() => _core.SnapshotAll();
}
