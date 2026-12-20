// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using BepInEx.Configuration;

namespace Stationeers.ModKit;

/// <summary>
/// Null-safe helpers for reading BepInEx <see cref="ConfigEntry{T}"/> values.
/// </summary>
public static class ConfigHelper {
	/// <summary>
	/// Returns <c>entry.Value</c> when <paramref name="entry"/> is bound, or <paramref name="fallback"/> otherwise.
	/// </summary>
	public static T Read<T>(ConfigEntry<T> entry, T fallback) {
		return entry != null ? entry.Value : fallback;
	}
}
