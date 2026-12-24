// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;

namespace Stationeers.ModKit;

/// <summary>
/// Safe numeric conversion helpers for IC10 logic callbacks.
/// </summary>
public static class LogicValueHelper {
	/// <summary>
	/// Rounds <paramref name="value"/> and clamps it to <see cref="int"/> bounds so large IC10
	/// doubles cannot wrap negative on cast. Returns <c>0</c> for <see cref="double.NaN"/>.
	/// </summary>
	public static int ClampToInt(double value) {
		if (double.IsNaN(value)) return 0;
		double rounded = Math.Round(value);
		if (rounded >= int.MaxValue) return int.MaxValue;
		if (rounded <= int.MinValue) return int.MinValue;
		return (int)rounded;
	}

	/// <summary>
	/// Rounds <paramref name="value"/> and clamps it to the inclusive range
	/// [<paramref name="min"/>, <paramref name="max"/>]. Returns <paramref name="min"/> for
	/// <see cref="double.NaN"/>.
	/// </summary>
	public static int ClampToInt(double value, int min, int max) {
		if (max < min) {
			int tmp = min;
			min = max;
			max = tmp;
		}
		if (double.IsNaN(value)) return min;
		double rounded = Math.Round(value);
		if (rounded <= min) return min;
		if (rounded >= max) return max;
		return (int)rounded;
	}
}
