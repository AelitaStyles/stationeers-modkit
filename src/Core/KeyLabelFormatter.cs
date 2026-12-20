// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Formats Unity <see cref="KeyCode"/> values into short human-readable labels and queries modifier key state.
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

	/// <summary>
	/// Returns <c>true</c> when either Shift key is currently held on a non-headless client.
	/// </summary>
	public static bool IsShiftHeld() {
		if (GameManager.IsBatchMode) {
			return false;
		}
		return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
	}

	/// <summary>
	/// Returns <c>true</c> when <paramref name="key"/> is currently held on a non-headless client,
	/// treating <see cref="KeyCode.LeftShift"/> as matching either Shift key.
	/// </summary>
	public static bool IsKeyHeld(KeyCode key) {
		if (GameManager.IsBatchMode || key == KeyCode.None) {
			return false;
		}
		if (key == KeyCode.LeftShift) {
			return Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
		}
		return Input.GetKey(key);
	}
}
