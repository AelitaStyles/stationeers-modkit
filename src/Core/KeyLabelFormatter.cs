// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Formats Unity <see cref="KeyCode"/> values into short human-readable labels for tooltips and prompts.
/// </summary>
public static class KeyLabelFormatter {
	/// <summary>
	/// Returns a compact display label for <paramref name="key"/> (normalising left/right modifier keys).
	/// </summary>
	public static string FormatKeyName(KeyCode key) => key switch {
		KeyCode.LeftShift or KeyCode.RightShift => "Shift",
		KeyCode.LeftControl or KeyCode.RightControl => "Ctrl",
		KeyCode.LeftAlt or KeyCode.RightAlt => "Alt",
		_ => key.ToString()
	};
}
