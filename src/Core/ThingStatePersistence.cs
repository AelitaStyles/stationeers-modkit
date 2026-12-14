// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;
using Assets.Scripts.Objects;

namespace Stationeers.ModKit;

/// <summary>
/// Persists mod metadata inside vanilla or third-party <see cref="ThingSaveData.States"/>
/// using a prefixed <see cref="InteractableState"/> entry (Stationeers ignores unmatched state names).
/// </summary>
public static class ThingStatePersistence {
	private static readonly ConcurrentDictionary<Type, XmlSerializer> XmlSerializers = new();

	/// <summary>
	/// Replaces any existing entries matching <paramref name="prefix"/> on <paramref name="saveData"/>
	/// with a single entry carrying <paramref name="payload"/>.
	/// </summary>
	public static void Write(ThingSaveData saveData, string prefix, string payload) {
		if (saveData == null || string.IsNullOrEmpty(prefix)) return;
		saveData.States ??= new List<InteractableState>();
		Remove(saveData, prefix);
		saveData.States.Add(new InteractableState {
			StateName = prefix + (payload ?? string.Empty),
			State = 0
		});
	}

	/// <summary>
	/// Removes all entries on <paramref name="saveData"/> whose <c>StateName</c> starts with <paramref name="prefix"/>.
	/// </summary>
	public static void Remove(ThingSaveData saveData, string prefix) {
		if (saveData?.States == null || string.IsNullOrEmpty(prefix)) return;
		saveData.States.RemoveAll(s => s?.StateName != null && s.StateName.StartsWith(prefix, StringComparison.Ordinal));
	}

	/// <summary>
	/// Reads the payload suffix of the first entry on <paramref name="saveData"/> matching <paramref name="prefix"/>.
	/// </summary>
	public static bool TryRead(ThingSaveData saveData, string prefix, out string payload) {
		payload = null;
		if (saveData?.States == null || string.IsNullOrEmpty(prefix)) return false;
		foreach (InteractableState entry in saveData.States) {
			string name = entry?.StateName;
			if (name != null && name.StartsWith(prefix, StringComparison.Ordinal)) {
				payload = name.Substring(prefix.Length);
				return true;
			}
		}
		return false;
	}

	/// <summary>
	/// XML-serialises <paramref name="value"/> into a Base64-encoded entry under <paramref name="prefix"/>
	/// on <paramref name="saveData"/>. Returns <c>false</c> if serialisation fails.
	/// </summary>
	public static bool WriteXml<T>(ThingSaveData saveData, string prefix, T value, Action<string> logWarning = null)
		where T : class {
		if (saveData == null || string.IsNullOrEmpty(prefix) || value == null) {
			return false;
		}
		try {
			XmlSerializer serializer = XmlSerializers.GetOrAdd(typeof(T), static t => new XmlSerializer(t));
			using MemoryStream ms = new();
			serializer.Serialize(ms, value);
			Write(saveData, prefix, Convert.ToBase64String(ms.ToArray()));
			return true;
		} catch (Exception ex) {
			logWarning?.Invoke($"Failed to embed XML state ({typeof(T).Name}): {ex.Message}");
			return false;
		}
	}

	/// <summary>
	/// Reads and XML-deserialises a Base64-encoded entry under <paramref name="prefix"/> from
	/// <paramref name="saveData"/>. Returns <c>false</c> if missing or malformed.
	/// </summary>
	public static bool TryReadXml<T>(ThingSaveData saveData, string prefix, out T value, Action<string> logWarning = null)
		where T : class {
		value = null;
		if (!TryRead(saveData, prefix, out string encoded)) {
			return false;
		}
		try {
			byte[] bytes = Convert.FromBase64String(encoded);
			XmlSerializer serializer = XmlSerializers.GetOrAdd(typeof(T), static t => new XmlSerializer(t));
			using MemoryStream ms = new(bytes);
			value = serializer.Deserialize(ms) as T;
			return value != null;
		} catch (Exception ex) {
			logWarning?.Invoke($"Failed to read embedded XML state ({typeof(T).Name}): {ex.Message}");
			value = null;
			return false;
		}
	}
}
