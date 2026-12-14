// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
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
}
