// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Globalization;

namespace Stationeers.ModKit;

/// <summary>
/// Pure C# metric unit and IC10 logic value formatters shared across Stationeers mods.
/// </summary>
public static class UnitFormatting {
	/// <summary>
	/// Formats electrical power in watts using clean human-scaled metric prefixes
	/// (<c>W</c>, <c>kW</c>, <c>MW</c>).
	/// </summary>
	public static string FormatPowerWatts(float watts) {
		if (float.IsNaN(watts) || float.IsInfinity(watts) || watts < 0.5f) {
			return "0 W";
		}
		if (watts >= 1_000_000f) {
			return (watts / 1_000_000f).ToString("F2", CultureInfo.InvariantCulture) + " MW";
		}
		if (watts >= 1_000f) {
			return FormatKilowatts(watts / 1_000f);
		}
		return Math.Round(watts).ToString("F0", CultureInfo.InvariantCulture) + " W";
	}

	private static string FormatKilowatts(float kw) {
		if (kw >= 100f) {
			return kw.ToString("F0", CultureInfo.InvariantCulture) + " kW";
		}
		if (kw >= 10f) {
			return kw.ToString("F1", CultureInfo.InvariantCulture) + " kW";
		}
		return kw.ToString("F2", CultureInfo.InvariantCulture) + " kW";
	}

	/// <summary>
	/// Formats a pressure reading in kilopascals with adaptive decimal precision.
	/// </summary>
	public static string FormatPressureKpa(double kPa) {
		if (double.IsNaN(kPa) || double.IsInfinity(kPa) || kPa <= 0.005) {
			return "0.0 kPa";
		}
		if (kPa >= 1000.0) {
			return Math.Round(kPa).ToString("F0", CultureInfo.InvariantCulture) + " kPa";
		}
		return kPa.ToString("F1", CultureInfo.InvariantCulture) + " kPa";
	}

	/// <summary>
	/// Formats a pressure reading compactly, scaling from <c>kPa</c> to <c>MPa</c> at 1000 kPa and above.
	/// </summary>
	public static string FormatPressureCompact(double kPa) {
		if (double.IsNaN(kPa) || double.IsInfinity(kPa) || kPa < 0.0) {
			return "0.0 kPa";
		}
		if (kPa >= 1000.0) {
			double mPa = kPa / 1000.0;
			return mPa >= 100.0
				? $"{mPa.ToString("0", CultureInfo.InvariantCulture)} MPa"
				: $"{mPa.ToString("0.0", CultureInfo.InvariantCulture)} MPa";
		}
		return FormatPressureKpa(kPa);
	}

	/// <summary>
	/// Formats a Kelvin temperature into Celsius, or <c>"-"</c> when vacuum or invalid.
	/// </summary>
	public static string FormatCelsiusFromKelvin(double kelvin) {
		if (double.IsNaN(kelvin) || double.IsInfinity(kelvin) || kelvin <= 0.01) {
			return "-";
		}
		double celsius = kelvin - 273.15;
		if (Math.Abs(celsius) < 0.05) {
			celsius = 0.0;
		}
		return celsius.ToString("F1", CultureInfo.InvariantCulture) + " °C";
	}

	/// <summary>
	/// Formats a distance in metres or kilometres with adaptive precision.
	/// </summary>
	public static string FormatDistanceMetres(float metres) {
		if (float.IsNaN(metres) || float.IsInfinity(metres) || metres < 0f) {
			return "?";
		}
		if (metres >= 1000f) {
			float km = metres / 1000f;
			return km >= 100f
				? km.ToString("F0", CultureInfo.InvariantCulture) + " km"
				: km.ToString("F1", CultureInfo.InvariantCulture) + " km";
		}
		return Math.Round(metres).ToString("F0", CultureInfo.InvariantCulture) + " m";
	}

	/// <summary>
	/// Formats a compact metric distance without spaces for narrow LCD readouts
	/// (<c>2.4m</c>, <c>15m</c>, <c>1.3km</c>), returning empty for invalid/infinite values.
	/// </summary>
	public static string FormatDistanceCompact(float metres) {
		if (float.IsNaN(metres) || float.IsInfinity(metres) || metres < 0f) {
			return string.Empty;
		}
		if (metres < 10f) {
			return string.Format(CultureInfo.InvariantCulture, "{0:0.0}m", metres);
		}
		if (metres < 1000f) {
			return string.Format(CultureInfo.InvariantCulture, "{0:0}m", Math.Round(metres));
		}
		return string.Format(CultureInfo.InvariantCulture, "{0:0.0}km", metres / 1000f);
	}

	/// <summary>
	/// Formats an IC10 logic value cleanly, omitting trailing decimal zeroes for whole numbers.
	/// </summary>
	public static string FormatLogicValue(double value) {
		if (double.IsNaN(value) || double.IsInfinity(value)) {
			return "NaN";
		}
		double rounded = Math.Round(value, 3, MidpointRounding.AwayFromZero);
		if (rounded == 0.0) {
			return "0";
		}
		if (Math.Abs(rounded - Math.Round(rounded)) < 0.0005) {
			return Math.Round(rounded).ToString("F0", CultureInfo.InvariantCulture);
		}
		return rounded.ToString("0.###", CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// Formats a duration in seconds as <c>mm:ss</c>, or <c>"--:--"</c> when invalid or negative.
	/// </summary>
	public static string FormatDuration(double seconds) {
		if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0.0) {
			return "--:--";
		}
		long total = seconds >= long.MaxValue ? long.MaxValue : (long)Math.Floor(seconds);
		long mins = total / 60L;
		long secs = total % 60L;
		return $"{mins.ToString("D2", CultureInfo.InvariantCulture)}:{secs.ToString("D2", CultureInfo.InvariantCulture)}";
	}

	/// <summary>
	/// Formats a 0..1 ratio as a whole-number percentage clamped to 0..100%.
	/// </summary>
	public static string FormatPercent(double ratio01) {
		if (double.IsNaN(ratio01) || double.IsInfinity(ratio01)) {
			return "0%";
		}
		double pct = Math.Max(0.0, Math.Min(100.0, ratio01 * 100.0));
		return $"{Math.Round(pct).ToString("F0", CultureInfo.InvariantCulture)}%";
	}

	/// <summary>
	/// Formats a byte count using human-scaled IEC units (<c>B</c>, <c>KB</c>, <c>MB</c>).
	/// </summary>
	public static string FormatBytes(long bytes) {
		if (bytes < 0L) {
			return "0 B";
		}
		if (bytes < 1024L) {
			return $"{bytes.ToString(CultureInfo.InvariantCulture)} B";
		}
		if (bytes < 1024L * 1024L) {
			double kb = bytes / 1024.0;
			return kb >= 100.0
				? $"{kb.ToString("F0", CultureInfo.InvariantCulture)} KB"
				: $"{kb.ToString("F1", CultureInfo.InvariantCulture)} KB";
		}
		double mb = bytes / (1024.0 * 1024.0);
		return $"{mb.ToString("F1", CultureInfo.InvariantCulture)} MB";
	}

	/// <summary>
	/// Formats a radio frequency in megahertz (e.g. <c>145.0 MHz</c> or <c>146.520 MHz</c>).
	/// </summary>
	public static string FormatFrequencyMHz(double mhz, int decimals = 1) {
		if (double.IsNaN(mhz) || double.IsInfinity(mhz) || mhz < 0.0) {
			return "--- MHz";
		}
		int clamped = Math.Max(0, Math.Min(6, decimals));
		return $"{mhz.ToString($"F{clamped}", CultureInfo.InvariantCulture)} MHz";
	}
}
