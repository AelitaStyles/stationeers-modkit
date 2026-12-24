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

	/// <summary>
	/// Writes a count-prefixed sequence of <c>(Int64, Byte)</c> pairs to <paramref name="writer"/>,
	/// encoding <c>null</c> as count zero.
	/// </summary>
	public static void WriteIdBytePairs<T>(
		RocketBinaryWriter writer,
		IReadOnlyCollection<KeyValuePair<long, T>> entries,
		Func<T, byte> toByte
	) {
		if (writer == null) {
			throw new ArgumentNullException(nameof(writer));
		}
		if (toByte == null) {
			throw new ArgumentNullException(nameof(toByte));
		}
		if (entries == null) {
			writer.WriteInt32(0);
			return;
		}
		writer.WriteInt32(entries.Count);
		foreach (KeyValuePair<long, T> entry in entries) {
			writer.WriteInt64(entry.Key);
			writer.WriteByte(toByte(entry.Value));
		}
	}

	/// <summary>
	/// Reads a count-prefixed sequence of <c>(Int64, Byte)</c> pairs from <paramref name="reader"/>,
	/// invoking <paramref name="onEntry"/> for each pair. Returns <c>false</c> without reading pairs
	/// when the count is negative or exceeds <paramref name="maxAllowed"/>.
	/// </summary>
	public static bool ReadIdBytePairs(
		RocketBinaryReader reader,
		int maxAllowed,
		Action<long, byte> onEntry
	) {
		if (reader == null) {
			throw new ArgumentNullException(nameof(reader));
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
			byte value = reader.ReadByte();
			onEntry(id, value);
		}
		return true;
	}

	/// <summary>
	/// Writes a count-prefixed sequence of <c>(Int64, String)</c> pairs to <paramref name="writer"/>,
	/// encoding <c>null</c> as count zero.
	/// </summary>
	public static void WriteIdStringPairs<T>(
		RocketBinaryWriter writer,
		IReadOnlyCollection<KeyValuePair<long, T>> entries,
		Func<T, string> toString
	) {
		if (writer == null) {
			throw new ArgumentNullException(nameof(writer));
		}
		if (toString == null) {
			throw new ArgumentNullException(nameof(toString));
		}
		if (entries == null) {
			writer.WriteInt32(0);
			return;
		}
		writer.WriteInt32(entries.Count);
		foreach (KeyValuePair<long, T> entry in entries) {
			writer.WriteInt64(entry.Key);
			writer.WriteString(toString(entry.Value) ?? string.Empty);
		}
	}

	/// <summary>
	/// Reads a count-prefixed sequence of <c>(Int64, String)</c> pairs from <paramref name="reader"/>,
	/// invoking <paramref name="onEntry"/> for each pair. Returns <c>false</c> when the count is
	/// negative or exceeds <paramref name="maxAllowed"/>.
	/// </summary>
	public static bool ReadIdStringPairs(
		RocketBinaryReader reader,
		int maxAllowed,
		Action<long, string> onEntry
	) {
		if (reader == null) {
			throw new ArgumentNullException(nameof(reader));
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
			string value = reader.ReadString() ?? string.Empty;
			onEntry(id, value);
		}
		return true;
	}
}
