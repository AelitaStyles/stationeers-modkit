// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Text;

namespace Stationeers.ModKit;

/// <summary>
/// Pure C# signed 32-bit CRC32 hash matching Stationeers' <c>Animator.StringToHash</c>
/// and IC10 <c>HASH("...")</c> values without requiring a Unity runtime dependency.
/// </summary>
public static class StationeersHash {
	private static readonly uint[] CrcTable = BuildTable();

	/// <summary>Computes the Stationeers <c>HASH("...")</c> integer for <paramref name="input"/>.</summary>
	public static int Compute(string input) {
		if (string.IsNullOrEmpty(input)) {
			return 0;
		}
		byte[] bytes = Encoding.UTF8.GetBytes(input);
		uint crc = 0xFFFFFFFFu;
		for (int i = 0; i < bytes.Length; i++) {
			crc = (crc >> 8) ^ CrcTable[(crc ^ bytes[i]) & 0xFFu];
		}
		return unchecked((int)(crc ^ 0xFFFFFFFFu));
	}

	private static uint[] BuildTable() {
		uint[] table = new uint[256];
		for (uint i = 0; i < 256; i++) {
			uint c = i;
			for (int bit = 0; bit < 8; bit++) {
				c = (c & 1u) != 0 ? (0xEDB88320u ^ (c >> 1)) : (c >> 1);
			}
			table[i] = c;
		}
		return table;
	}
}
