// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts.Objects;
using Xunit;

namespace Stationeers.ModKit.Tests;

public sealed class ThingLifetimeTests {
	[Theory]
	[InlineData(float.NaN, 5f, 0f, 10f, 5f)]
	[InlineData(float.PositiveInfinity, 5f, 0f, 10f, 5f)]
	[InlineData(float.NegativeInfinity, 5f, 0f, 10f, 5f)]
	[InlineData(-3.5f, 5f, 0f, 10f, 0f)]
	[InlineData(15.2f, 5f, 0f, 10f, 10f)]
	[InlineData(4.25f, 5f, 0f, 10f, 4.25f)]
	[InlineData(0f, 5f, 0f, 10f, 0f)]
	[InlineData(10f, 5f, 0f, 10f, 10f)]
	public void SanitizeFloat_ReturnsExpectedValue(float value, float fallback, float min, float max, float expected) {
		float result = ThingLifetime.SanitizeFloat(value, fallback, min, max);
		Assert.Equal(expected, result);
	}

	[Fact]
	public void ParseBuildTime_ValidUtcIso8601_ReturnsUtcDateTime() {
		DateTime parsed = ThingLifetime.ParseBuildTime("2026-04-15T12:34:56Z");

		Assert.Equal(new DateTime(2026, 4, 15, 12, 34, 56, DateTimeKind.Utc), parsed);
		Assert.Equal(DateTimeKind.Utc, parsed.Kind);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData("not-a-timestamp")]
	[InlineData("2026-99-99T00:00:00Z")]
	public void ParseBuildTime_InvalidOrEmpty_ReturnsDateTimeMinValue(string input) {
		DateTime parsed = ThingLifetime.ParseBuildTime(input);
		Assert.Equal(DateTime.MinValue, parsed);
	}

	[Fact]
	public void IsAlive_Thing_Null_ReturnsFalse() {
		Thing thing = null;
		Assert.False(thing.IsAlive());
	}

	[Fact]
	public void IsAlive_Thing_BeingDestroyed_ReturnsFalse() {
		var thing = new Thing { BeingDestroyed = true };
		Assert.False(thing.IsAlive());
	}

	[Fact]
	public void IsAlive_Thing_UnityDestroyed_ReturnsFalse() {
		var thing = new Thing { IsDestroyed = true };
		Assert.False(thing.IsAlive());
	}

	[Fact]
	public void IsAlive_Thing_Alive_ReturnsTrue() {
		var thing = new Thing { BeingDestroyed = false, IsDestroyed = false };
		Assert.True(thing.IsAlive());
	}

	[Fact]
	public void IsAlive_UnityObject_NullAndDestroyedAndAlive() {
		UnityEngine.Object nullObj = null;
		var destroyedObj = new UnityEngine.Object { IsDestroyed = true };
		var aliveObj = new UnityEngine.Object { IsDestroyed = false };

		Assert.False(nullObj.IsAlive());
		Assert.False(destroyedObj.IsAlive());
		Assert.True(aliveObj.IsAlive());
	}
}
