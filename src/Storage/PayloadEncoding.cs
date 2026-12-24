// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Text;

namespace Stationeers.ModKit;

/// <summary>
/// Compact UTF-8 Base64 encoding helpers for delimiter-separated save and network payloads.
/// </summary>
public static class PayloadEncoding {
	/// <summary>
	/// Encodes a string as UTF-8 Base64 so delimiter characters never break separated payloads.
	/// </summary>
	public static string Encode(string value) =>
		Convert.ToBase64String(Encoding.UTF8.GetBytes(value ?? string.Empty));

	/// <summary>
	/// Decodes a UTF-8 Base64 token, returning <paramref name="defaultValue"/> if the input is malformed.
	/// </summary>
	public static string Decode(string encoded, string defaultValue = "") {
		return TryDecode(encoded, out string decoded) ? decoded : defaultValue;
	}

	/// <summary>
	/// Attempts to decode a UTF-8 Base64 token, returning <c>false</c> if the input is null, empty,
	/// or malformed Base64.
	/// </summary>
	public static bool TryDecode(string encoded, out string decoded) {
		decoded = null;
		if (string.IsNullOrEmpty(encoded)) {
			return false;
		}
		try {
			decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
			return true;
		} catch {
			decoded = null;
			return false;
		}
	}
}
