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

	[Fact]
	public void SanitizeFloat_InvertedBounds_SwapsMinAndMax() {
		Assert.Equal(5f, ThingLifetime.SanitizeFloat(5f, 0f, 10f, 0f));
		Assert.Equal(0f, ThingLifetime.SanitizeFloat(-2f, 0f, 10f, 0f));
		Assert.Equal(10f, ThingLifetime.SanitizeFloat(20f, 0f, 10f, 0f));
	}

	[Fact]
	public void IsAlive_ObjectOverload_HandlesManagedAndUnityTypes() {
		Assert.False(ThingLifetime.IsAlive((object)null));
		Assert.True(ThingLifetime.IsAlive((object)"plain managed"));
		Assert.False(ThingLifetime.IsAlive((object)new Thing { BeingDestroyed = true }));
		Assert.False(ThingLifetime.IsAlive((object)new UnityEngine.Object { IsDestroyed = true }));
		Assert.True(ThingLifetime.IsAlive((object)new Thing()));
	}

	[Fact]
	public void TryFindAlive_HandlesZeroMissingDestroyedWrongTypeAndAlive() {
		const long aliveId = 1001L;
		const long beingDestroyedId = 1002L;
		const long unityDestroyedId = 1003L;
		const long wrongTypeId = 1004L;
		const long missingId = 1005L;

		var aliveDynamic = new DynamicThing { Tag = "ok" };
		var beingDestroyed = new DynamicThing { BeingDestroyed = true };
		var unityDestroyed = new DynamicThing { IsDestroyed = true };
		var baseThing = new Thing();

		Thing.Register(aliveId, aliveDynamic);
		Thing.Register(beingDestroyedId, beingDestroyed);
		Thing.Register(unityDestroyedId, unityDestroyed);
		Thing.Register(wrongTypeId, baseThing);
		try {
			Assert.False(ThingLifetime.TryFindAlive<DynamicThing>(0L, out DynamicThing zeroResult));
			Assert.Null(zeroResult);

			Assert.False(ThingLifetime.TryFindAlive<DynamicThing>(missingId, out DynamicThing missingResult));
			Assert.Null(missingResult);

			Assert.False(ThingLifetime.TryFindAlive<DynamicThing>(beingDestroyedId, out DynamicThing dyingResult));
			Assert.Null(dyingResult);

			Assert.False(ThingLifetime.TryFindAlive<DynamicThing>(unityDestroyedId, out DynamicThing destroyedResult));
			Assert.Null(destroyedResult);

			Assert.False(ThingLifetime.TryFindAlive<DynamicThing>(wrongTypeId, out DynamicThing wrongTypeResult));
			Assert.Null(wrongTypeResult);

			Assert.True(ThingLifetime.TryFindAlive<DynamicThing>(aliveId, out DynamicThing found));
			Assert.Same(aliveDynamic, found);
		} finally {
			Thing.Unregister(aliveId);
			Thing.Unregister(beingDestroyedId);
			Thing.Unregister(unityDestroyedId);
			Thing.Unregister(wrongTypeId);
		}
	}

	[Fact]
	public void IsVisibleToCamera_HandlesDistanceOcclusionAndInvalidMaxDistance() {
		UnityEngine.Camera prev = UnityEngine.Camera.main;
		try {
			var cam = new UnityEngine.Camera();
			cam.transform.position = new UnityEngine.Vector3 { x = 0f, y = 0f, z = 0f };
			cam.transform.forward = new UnityEngine.Vector3 { x = 0f, y = 0f, z = 1f };
			UnityEngine.Camera.main = cam;

			var thing = new Thing();
			thing.transform.position = new UnityEngine.Vector3 { x = 0f, y = 0f, z = 10f };

			Assert.True(thing.IsVisibleToCamera(20f));
			Assert.False(thing.IsVisibleToCamera(5f));
			Assert.False(thing.IsVisibleToCamera(-20f));
			Assert.False(thing.IsVisibleToCamera(float.NaN));

			thing.IsOccluded = true;
			Assert.False(thing.IsVisibleToCamera(20f));
			thing.IsOccluded = false;

			// Behind camera beyond 3 m is not visible.
			thing.transform.position = new UnityEngine.Vector3 { x = 0f, y = 0f, z = -10f };
			Assert.False(thing.IsVisibleToCamera(20f));

			// Very close (<= 3 m) is still considered visible even slightly behind camera.
			thing.transform.position = new UnityEngine.Vector3 { x = 0f, y = 0f, z = -2f };
			Assert.True(thing.IsVisibleToCamera(20f));

			// Missing transform or camera fails softly.
			thing.transform = null;
			Assert.False(thing.IsVisibleToCamera(20f));
			UnityEngine.Camera.main = null;
			Assert.False(new Thing().IsVisibleToCamera(20f));
		} finally {
			UnityEngine.Camera.main = prev;
		}
	}
}
