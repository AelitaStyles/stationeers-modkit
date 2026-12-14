// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Globalization;
using Assets.Scripts.Objects;
using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Lifetime guards, numeric sanitisation, and build timestamp parsing helpers shared across Stationeers mods.
/// </summary>
public static class ThingLifetime {
	/// <summary>
	/// Returns <c>true</c> when <paramref name="thing"/> is still alive in Unity and has not been marked for destruction.
	/// </summary>
	public static bool IsAlive(this Thing thing) {
		return thing != null && !thing.BeingDestroyed;
	}

	/// <summary>
	/// Returns <c>true</c> when <paramref name="obj"/> is non-null and its underlying native Unity object has not been destroyed.
	/// </summary>
	public static bool IsAlive(this UnityEngine.Object obj) {
		return obj != null;
	}

	/// <summary>
	/// Returns <c>true</c> when a reflection-held reference is non-null, not a destroyed
	/// <see cref="UnityEngine.Object"/>, and (if a <see cref="Thing"/>) not marked <c>BeingDestroyed</c>.
	/// </summary>
	public static bool IsAlive(object obj) {
		if (obj == null) {
			return false;
		}
		if (obj is Thing thing) {
			return thing != null && !thing.BeingDestroyed;
		}
		if (obj is UnityEngine.Object unityObj) {
			return unityObj != null;
		}
		return true;
	}

	/// <summary>
	/// Returns <c>true</c> when <paramref name="thing"/> is alive, unoccluded, within <paramref name="maxDistance"/>
	/// metres of <see cref="Camera.main"/>, and roughly in front of the camera.
	/// </summary>
	public static bool IsVisibleToCamera(this Thing thing, float maxDistance = 48f) {
		if (!thing.IsAlive() || thing.IsOccluded) {
			return false;
		}
		Camera cam = Camera.main;
		if (cam == null) {
			return false;
		}
		Vector3 delta = thing.transform.position - cam.transform.position;
		float sqrDist = delta.sqrMagnitude;
		if (sqrDist > maxDistance * maxDistance) {
			return false;
		}
		return sqrDist <= 9f || Vector3.Dot(cam.transform.forward, delta) >= -0.1f;
	}

	/// <summary>
	/// Returns <paramref name="fallback"/> if <paramref name="value"/> is <see cref="float.NaN"/> or infinite;
	/// otherwise clamps <paramref name="value"/> to the inclusive range [<paramref name="min"/>, <paramref name="max"/>].
	/// </summary>
	public static float SanitizeFloat(float value, float fallback, float min, float max) {
		if (float.IsNaN(value) || float.IsInfinity(value)) {
			return fallback;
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
}
