// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Runtime environment queries shared across Stationeers mods and kits.
/// </summary>
public static class ModRuntime {
	/// <summary>
	/// <c>true</c> when running on a headless/dedicated server where visuals, audio, and UI must be skipped.
	/// </summary>
	public static bool IsHeadless => GameManager.IsBatchMode || Application.isBatchMode;
}
