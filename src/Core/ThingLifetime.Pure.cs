// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Globalization;

namespace Stationeers.ModKit;

public static partial class ThingLifetime {
	/// <summary>
	/// Returns <paramref name="fallback"/> if <paramref name="value"/> is <see cref="float.NaN"/> or infinite;
	/// otherwise clamps <paramref name="value"/> to the inclusive range [<paramref name="min"/>, <paramref name="max"/>].
	/// </summary>
	public static float SanitizeFloat(float value, float fallback, float min, float max) {
		if (float.IsNaN(value) || float.IsInfinity(value)) {
			return fallback;
		}
		if (max < min) {
			float tmp = min;
			min = max;
			max = tmp;
		}
		if (value < min) return min;
		if (value > max) return max;
		return value;
	}

	/// <summary>
	/// Parses a UTC ISO-8601 build timestamp using <see cref="CultureInfo.InvariantCulture"/> and
	/// <see cref="DateTimeStyles.RoundtripKind"/>, returning <see cref="DateTime.MinValue"/> on failure.
	/// </summary>
	public static DateTime ParseBuildTime(string isoTimestamp) {
		if (string.IsNullOrWhiteSpace(isoTimestamp)) {
			return DateTime.MinValue;
		}
		return DateTime.TryParse(isoTimestamp, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime parsed)
			? parsed
			: DateTime.MinValue;
	}

	/// <summary>
	/// Parses a UTC ISO-8601 build timestamp and formats it in local time using ISO-8601 round-trip format.
	/// </summary>
	public static string FormatLocalBuildTime(string isoTimestamp) {
		DateTime parsed = ParseBuildTime(isoTimestamp);
		DateTime formatted = parsed == DateTime.MinValue ? parsed : parsed.ToLocalTime();
		return formatted.ToString("o", CultureInfo.InvariantCulture);
	}
}
