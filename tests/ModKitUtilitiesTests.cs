// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using Assets.Scripts.Networking;
using Assets.Scripts.Objects;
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
	[InlineData(273.14, "0.0 °C")]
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
	[InlineData(-0.0001, "0")]
	[InlineData(-0.0, "0")]
	public void UnitFormatting_FormatLogicValue(double value, string expected) {
		Assert.Equal(expected, UnitFormatting.FormatLogicValue(value));
	}

	public sealed class SampleStateDto {
		public string Label { get; set; }
		public int Count { get; set; }
	}

	[Fact]
	public void ThingStatePersistence_WriteReadRemoveAndXmlRoundTrip() {
		var saveData = new ThingSaveData();
		ThingStatePersistence.Write(saveData, "MOD:", "first");
		ThingStatePersistence.Write(saveData, "MOD:", "second");

		Assert.Single(saveData.States);
		Assert.True(ThingStatePersistence.TryRead(saveData, "MOD:", out string payload));
		Assert.Equal("second", payload);

		ThingStatePersistence.Remove(saveData, "MOD:");
		Assert.False(ThingStatePersistence.TryRead(saveData, "MOD:", out _));

		var dto = new SampleStateDto { Label = "Tea", Count = 7 };
		Assert.True(ThingStatePersistence.WriteXml(saveData, "XML:", dto));
		Assert.True(ThingStatePersistence.TryReadXml(saveData, "XML:", out SampleStateDto loaded));
		Assert.Equal("Tea", loaded.Label);
		Assert.Equal(7, loaded.Count);

		// Malformed XML entry fails softly and logs warning.
		ThingStatePersistence.Write(saveData, "XML:", "!!!bad-base64!!!");
		string warning = null;
		Assert.False(ThingStatePersistence.TryReadXml(saveData, "XML:", out SampleStateDto _, msg => warning = msg));
		Assert.NotNull(warning);
	}

	[Fact]
	public void BinaryIoHelper_RoundTripsAndEnforcesBounds() {
		byte[] sample = { 1, 2, 3, 250 };
		byte[] encoded;
		using (var writer = new RocketBinaryWriter()) {
			BinaryIoHelper.WriteByteArray(writer, sample);
			BinaryIoHelper.WriteByteArray(writer, null);
			encoded = writer.ToArray();
		}

		using (var reader = new RocketBinaryReader(encoded)) {
			Assert.Equal(sample, BinaryIoHelper.ReadByteArray(reader, 16));
			Assert.Empty(BinaryIoHelper.ReadByteArray(reader, 16));
		}

		// Exceeding maxAllowed returns empty without allocating oversized buffers.
		using (var reader = new RocketBinaryReader(encoded)) {
			Assert.Empty(BinaryIoHelper.ReadByteArray(reader, 2));
		}

		Assert.Throws<ArgumentNullException>(() => BinaryIoHelper.WriteByteArray(null, sample));
		Assert.Throws<ArgumentNullException>(() => BinaryIoHelper.ReadByteArray(null, 16));
	}

	[Fact]
	public void InteractionHelper_DelayedActionFailureAndSlotTreeLookup() {
		Thing.DelayedActionInstance failed = InteractionHelper.DelayedActionFailure("Open", "Locked");
		Assert.True(failed.IsDisabled);
		Assert.True(failed.Failed);
		Assert.Equal("Open", failed.ActionMessage);
		Assert.Equal(new[] { "Locked" }, failed.StateMessages);

		var target = new DynamicThing { Tag = "match" };
		var destroyed = new DynamicThing { Tag = "match", IsDestroyed = true };
		var bag = new DynamicThing { Slots = new List<Slot> { new(destroyed), new(target) } };
		var root = new Thing { Slots = new List<Slot> { new(bag) } };

		DynamicThing found = InteractionHelper.FindInSlotTree<DynamicThing>(root, d => d.Tag == "match");
		Assert.Same(target, found);

		// Cyclic slot graph terminates cleanly without StackOverflowException.
		var cyclicA = new DynamicThing();
		var cyclicB = new DynamicThing();
		cyclicA.Slots.Add(new Slot(cyclicB));
		cyclicB.Slots.Add(new Slot(cyclicA));
		Assert.Null(InteractionHelper.FindInSlotTree<DynamicThing>(cyclicA, d => d.Tag == "missing"));
	}

	[Fact]
	public void RpcSessionScope_InvalidatesStaleCallbacksAcrossSessions() {
		var scope = new RpcSessionScope();
		int gen1 = scope.CurrentGeneration;
		int ran = 0;

		Assert.True(scope.RunIfCurrent(gen1, () => ran++));
		Assert.Equal(1, ran);

		int gen2 = scope.Invalidate();
		Assert.NotEqual(gen1, gen2);
		Assert.False(scope.IsCurrent(gen1));
		Assert.False(scope.RunIfCurrent(gen1, () => ran++));
		Assert.Equal(1, ran);

		string captured = null;
		Assert.True(scope.RunIfCurrent(gen2, "ok", v => captured = v));
		Assert.Equal("ok", captured);
	}

	[Fact]
	public void BinaryIoHelper_RoundTripsBoundedListsAndInt64Lists() {
		long[] ids = { 10L, 20L, 30L };
		byte[] data;
		using (var writer = new RocketBinaryWriter()) {
			BinaryIoHelper.WriteInt64List(writer, ids, maxCount: 2);
			BinaryIoHelper.WriteBoundedList(writer, new[] { "a", "b" }, maxCount: 10, static (w, s) => w.WriteString(s));
			data = writer.ToArray();
		}

		using (var reader = new RocketBinaryReader(data)) {
			Assert.Equal(new[] { 10L, 20L }, BinaryIoHelper.ReadInt64List(reader, maxAllowed: 8));
			Assert.Equal(new[] { "a", "b" }, BinaryIoHelper.ReadBoundedList(reader, maxAllowed: 8, static r => r.ReadString()));
		}

		using (var reader = new RocketBinaryReader(data)) {
			Assert.Empty(BinaryIoHelper.ReadInt64List(reader, maxAllowed: 1));
		}
	}

	[Fact]
	public void UnitFormatting_FormatsBytesDurationAndFrequency() {
		Assert.Equal("512 B", UnitFormatting.FormatBytes(512));
		Assert.Equal("2.5 KB", UnitFormatting.FormatBytes(2560));
		Assert.Equal("1.5 MB", UnitFormatting.FormatBytes(1572864));
		Assert.Equal("03:05", UnitFormatting.FormatDuration(185));
		Assert.Equal("145.0 MHz", UnitFormatting.FormatFrequencyMHz(145.0));
		Assert.Equal("146.520 MHz", UnitFormatting.FormatFrequencyMHz(146.52, decimals: 3));
		Assert.Equal("--- MHz", UnitFormatting.FormatFrequencyMHz(-1));
	}
}
