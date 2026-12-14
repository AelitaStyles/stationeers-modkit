// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Globalization;

namespace Stationeers.ModKit;

/// <summary>
/// Pure, Unity-free metric unit and IC10 logic value formatters shared across Stationeers mods.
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
			float kw = watts / 1_000f;
			return kw >= 100f
				? kw.ToString("F0", CultureInfo.InvariantCulture) + " kW"
				: kw >= 10f
					? kw.ToString("F1", CultureInfo.InvariantCulture) + " kW"
					: kw.ToString("F2", CultureInfo.InvariantCulture) + " kW";
		}
		return Math.Round(watts).ToString("F0", CultureInfo.InvariantCulture) + " W";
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
			return "0 kPa";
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
	/// Formats an IC10 logic value cleanly, omitting trailing decimal zeroes for whole numbers.
	/// </summary>
	public static string FormatLogicValue(double value) {
		if (double.IsNaN(value) || double.IsInfinity(value)) {
			return "NaN";
		}
		double rounded = Math.Round(value, 3, MidpointRounding.AwayFromZero);
		if (Math.Abs(rounded - Math.Round(rounded)) < 0.0005) {
			return Math.Round(rounded).ToString("F0", CultureInfo.InvariantCulture);
		}
		return rounded.ToString("0.###", CultureInfo.InvariantCulture);
	}
}
