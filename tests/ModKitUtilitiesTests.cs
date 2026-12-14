// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Xunit;

namespace Stationeers.ModKit.Tests;

public sealed class ModKitUtilitiesTests {
	[Theory]
	[InlineData(5.4, 0, 10, 5)]
	[InlineData(-100.0, 0, 10, 0)]
	[InlineData(999.0, 0, 10, 10)]
	[InlineData(double.NaN, 2, 8, 2)]
	[InlineData(double.PositiveInfinity, 0, 5, 5)]
	[InlineData(double.NegativeInfinity, 0, 5, 0)]
	public void ClampToIntRange_ClampsAndHandlesSpecialDoubles(double input, int min, int max, int expected) {
		Assert.Equal(expected, LogicValueHelper.ClampToInt(input, min, max));
	}

	[Fact]
	public void ClampToInt_HandlesNaNAsZero() {
		Assert.Equal(0, LogicValueHelper.ClampToInt(double.NaN));
	}

	[Fact]
	public void PayloadEncoding_TryDecodeRoundTripsAndRejectsMalformed() {
		string encoded = PayloadEncoding.Encode("Hello, Stationeers!");
		Assert.True(PayloadEncoding.TryDecode(encoded, out string decoded));
		Assert.Equal("Hello, Stationeers!", decoded);

		Assert.False(PayloadEncoding.TryDecode("!!!not-base64!!!", out string bad));
		Assert.Null(bad);
		Assert.False(PayloadEncoding.TryDecode(string.Empty, out _));
	}

	[Theory]
	[InlineData(0f, "0 W")]
	[InlineData(420f, "420 W")]
	[InlineData(1500f, "1.50 kW")]
	[InlineData(25000f, "25.0 kW")]
	[InlineData(150000f, "150 kW")]
	[InlineData(2500000f, "2.50 MW")]
	public void UnitFormatting_FormatPowerWatts(float watts, string expected) {
		Assert.Equal(expected, UnitFormatting.FormatPowerWatts(watts));
	}

	[Theory]
	[InlineData(0.0, "0.0 kPa")]
	[InlineData(101.325, "101.3 kPa")]
	[InlineData(2500.4, "2500 kPa")]
	public void UnitFormatting_FormatPressureKpa(double kpa, string expected) {
		Assert.Equal(expected, UnitFormatting.FormatPressureKpa(kpa));
	}

	[Theory]
	[InlineData(0.0, "-")]
	[InlineData(293.15, "20.0 °C")]
	public void UnitFormatting_FormatCelsiusFromKelvin(double kelvin, string expected) {
		Assert.Equal(expected, UnitFormatting.FormatCelsiusFromKelvin(kelvin));
	}

	[Theory]
	[InlineData(-1f, "?")]
	[InlineData(42f, "42 m")]
	[InlineData(1500f, "1.5 km")]
	[InlineData(150000f, "150 km")]
	public void UnitFormatting_FormatDistanceMetres(float metres, string expected) {
		Assert.Equal(expected, UnitFormatting.FormatDistanceMetres(metres));
	}

	[Theory]
	[InlineData(double.NaN, "NaN")]
	[InlineData(42.0, "42")]
	[InlineData(3.125, "3.125")]
	public void UnitFormatting_FormatLogicValue(double value, string expected) {
		Assert.Equal(expected, UnitFormatting.FormatLogicValue(value));
	}
}
