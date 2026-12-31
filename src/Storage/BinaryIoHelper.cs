// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using Assets.Scripts.Networking;

namespace Stationeers.ModKit;

/// <summary>
/// Bounded binary read/write helpers for Stationeers <see cref="RocketBinaryWriter"/> and
/// <see cref="RocketBinaryReader"/> streams.
/// </summary>
public static class BinaryIoHelper {
	/// <summary>
	/// Writes a length-prefixed byte array to <paramref name="writer"/>, encoding <c>null</c>
	/// as length zero.
	/// </summary>
	public static void WriteByteArray(RocketBinaryWriter writer, byte[] data) {
		if (writer == null) {
			throw new ArgumentNullException(nameof(writer));
		}
		if (data == null) {
			writer.WriteInt32(0);
			return;
		}
		writer.WriteInt32(data.Length);
		for (int i = 0; i < data.Length; i++) {
			writer.WriteByte(data[i]);
		}
	}

	/// <summary>
	/// Reads a length-prefixed byte array from <paramref name="reader"/>, returning an empty
	/// array if the length is non-positive or exceeds <paramref name="maxAllowed"/>.
	/// </summary>
	public static byte[] ReadByteArray(RocketBinaryReader reader, int maxAllowed) {
		if (reader == null) {
			throw new ArgumentNullException(nameof(reader));
		}
		int len = reader.ReadInt32();
		if (len <= 0 || len > maxAllowed) {
			return Array.Empty<byte>();
		}
		byte[] buf = new byte[len];
		for (int i = 0; i < len; i++) {
			buf[i] = reader.ReadByte();
		}
		return buf;
	}

	/// <summary>
	/// Writes a count-prefixed string array to <paramref name="writer"/>, clamping the written count
	/// to <paramref name="maxCount"/> and encoding <c>null</c> elements as empty strings.
	/// </summary>
	public static void WriteStringArray(RocketBinaryWriter writer, string[] items, int maxCount) {
		if (writer == null) {
			throw new ArgumentNullException(nameof(writer));
		}
		int count = items != null ? Math.Min(items.Length, Math.Max(0, maxCount)) : 0;
		writer.WriteInt32(count);
		for (int i = 0; i < count; i++) {
			writer.WriteString(items[i] ?? string.Empty);
		}
	}

	/// <summary>
	/// Reads a count-prefixed string array from <paramref name="reader"/>, returning an empty
	/// array if the count is non-positive or exceeds <paramref name="maxAllowed"/>.
	/// </summary>
	public static string[] ReadStringArray(RocketBinaryReader reader, int maxAllowed) {
		if (reader == null) {
			throw new ArgumentNullException(nameof(reader));
		}
		int count = reader.ReadInt32();
		if (count <= 0 || count > maxAllowed) {
			return Array.Empty<string>();
		}
		string[] result = new string[count];
		for (int i = 0; i < count; i++) {
			result[i] = reader.ReadString() ?? string.Empty;
		}
		return result;
	}

	/// <summary>Writes a count-prefixed sequence of <c>(Int64, T)</c> pairs using <paramref name="writeValue"/>.</summary>
	public static void WriteIdPairs<T>(
		RocketBinaryWriter writer,
		IReadOnlyCollection<KeyValuePair<long, T>> entries,
		Action<RocketBinaryWriter, T> writeValue
	) {
		if (writer == null) {
			throw new ArgumentNullException(nameof(writer));
		}
		if (writeValue == null) {
			throw new ArgumentNullException(nameof(writeValue));
		}
		if (entries == null) {
			writer.WriteInt32(0);
			return;
		}
		writer.WriteInt32(entries.Count);
		foreach (KeyValuePair<long, T> entry in entries) {
			writer.WriteInt64(entry.Key);
			writeValue(writer, entry.Value);
		}
	}

	/// <summary>Reads a count-prefixed sequence of <c>(Int64, T)</c> pairs using <paramref name="readValue"/>.</summary>
	public static bool ReadIdPairs<T>(
		RocketBinaryReader reader,
		int maxAllowed,
		Func<RocketBinaryReader, T> readValue,
		Action<long, T> onEntry
	) {
		if (reader == null) {
			throw new ArgumentNullException(nameof(reader));
		}
		if (readValue == null) {
			throw new ArgumentNullException(nameof(readValue));
		}
		if (onEntry == null) {
			throw new ArgumentNullException(nameof(onEntry));
		}
		int count = reader.ReadInt32();
		if (count < 0 || count > maxAllowed) {
			return false;
		}
		for (int i = 0; i < count; i++) {
			long id = reader.ReadInt64();
			onEntry(id, readValue(reader));
		}
		return true;
	}

	/// <summary>
	/// Writes a count-prefixed sequence of <c>(Int64, Byte)</c> pairs to <paramref name="writer"/>,
	/// encoding <c>null</c> as count zero.
	/// </summary>
	public static void WriteIdBytePairs<T>(
		RocketBinaryWriter writer,
		IReadOnlyCollection<KeyValuePair<long, T>> entries,
		Func<T, byte> toByte
	) {
		if (toByte == null) {
			throw new ArgumentNullException(nameof(toByte));
		}
		WriteIdPairs(writer, entries, (w, value) => w.WriteByte(toByte(value)));
	}

	/// <summary>
	/// Reads a count-prefixed sequence of <c>(Int64, Byte)</c> pairs from <paramref name="reader"/>,
	/// invoking <paramref name="onEntry"/> for each pair. Returns <c>false</c> when out of range.
	/// </summary>
	public static bool ReadIdBytePairs(
		RocketBinaryReader reader,
		int maxAllowed,
		Action<long, byte> onEntry
	) => ReadIdPairs(reader, maxAllowed, static r => r.ReadByte(), onEntry);

	/// <summary>
	/// Writes a count-prefixed sequence of <c>(Int64, String)</c> pairs to <paramref name="writer"/>,
	/// encoding <c>null</c> as count zero.
	/// </summary>
	public static void WriteIdStringPairs<T>(
		RocketBinaryWriter writer,
		IReadOnlyCollection<KeyValuePair<long, T>> entries,
		Func<T, string> toString
	) {
		if (toString == null) {
			throw new ArgumentNullException(nameof(toString));
		}
		WriteIdPairs(writer, entries, (w, value) => w.WriteString(toString(value) ?? string.Empty));
	}

	/// <summary>
	/// Reads a count-prefixed sequence of <c>(Int64, String)</c> pairs from <paramref name="reader"/>,
	/// invoking <paramref name="onEntry"/> for each pair. Returns <c>false</c> when out of range.
	/// </summary>
	public static bool ReadIdStringPairs(
		RocketBinaryReader reader,
		int maxAllowed,
		Action<long, string> onEntry
	) => ReadIdPairs(reader, maxAllowed, static r => r.ReadString() ?? string.Empty, onEntry);

	/// <summary>Writes a count-prefixed list of <see cref="long"/> values, clamped to <paramref name="maxCount"/>.</summary>
	public static void WriteInt64List(RocketBinaryWriter writer, IReadOnlyList<long> values, int maxCount) {
		WriteBoundedList(writer, values, maxCount, static (w, v) => w.WriteInt64(v));
	}

	/// <summary>Reads a bounded count-prefixed list of <see cref="long"/> values.</summary>
	public static List<long> ReadInt64List(RocketBinaryReader reader, int maxAllowed) =>
		ReadBoundedList(reader, maxAllowed, static r => r.ReadInt64());

	/// <summary>Writes a count-prefixed list of items using <paramref name="writeItem"/>, clamped to <paramref name="maxCount"/>.</summary>
	public static void WriteBoundedList<T>(
		RocketBinaryWriter writer,
		IReadOnlyList<T> items,
		int maxCount,
		Action<RocketBinaryWriter, T> writeItem
	) {
		if (writer == null) {
			throw new ArgumentNullException(nameof(writer));
		}
		if (writeItem == null) {
			throw new ArgumentNullException(nameof(writeItem));
		}
		int count = items != null ? Math.Min(items.Count, Math.Max(0, maxCount)) : 0;
		writer.WriteInt32(count);
		for (int i = 0; i < count; i++) {
			writeItem(writer, items[i]);
		}
	}

	/// <summary>Reads a count-prefixed list of items using <paramref name="readItem"/>, returning an empty list when out of range.</summary>
	public static List<T> ReadBoundedList<T>(
		RocketBinaryReader reader,
		int maxAllowed,
		Func<RocketBinaryReader, T> readItem
	) {
		if (reader == null) {
			throw new ArgumentNullException(nameof(reader));
		}
		if (readItem == null) {
			throw new ArgumentNullException(nameof(readItem));
		}
		int count = reader.ReadInt32();
		if (count <= 0 || count > maxAllowed) {
			return new List<T>();
		}
		List<T> result = new(count);
		for (int i = 0; i < count; i++) {
			result.Add(readItem(reader));
		}
		return result;
	}
}
