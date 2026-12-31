// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.Objects;
using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Lifetime guards, numeric sanitisation, and build timestamp parsing helpers shared across Stationeers mods.
/// </summary>
public static partial class ThingLifetime {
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

	/// <summary>Destroys a Unity <see cref="UnityEngine.Object"/> asset if non-null and clears the reference.</summary>
	public static void DestroyAsset<T>(ref T asset) where T : UnityEngine.Object {
		if (asset != null) {
			UnityEngine.Object.Destroy(asset);
			asset = null;
		}
	}

	/// <summary>
	/// Looks up a <see cref="Thing"/> of type <typeparamref name="T"/> by <paramref name="referenceId"/>
	/// and returns <c>true</c> only when it exists and is still alive.
	/// </summary>
	public static bool TryFindAlive<T>(long referenceId, out T thing) where T : Thing {
		if (referenceId == 0) {
			thing = null;
			return false;
		}
		T found = Thing.Find<T>(referenceId);
		if (!found.IsAlive()) {
			thing = null;
			return false;
		}
		thing = found;
		return true;
	}

	/// <summary>
	/// Returns <c>true</c> when <paramref name="thing"/> is alive, unoccluded, within <paramref name="maxDistance"/>
	/// metres of <see cref="Camera.main"/>, and roughly in front of the camera.
	/// </summary>
	public static bool IsVisibleToCamera(this Thing thing, float maxDistance = 48f) {
		if (!thing.IsAlive() || thing.IsOccluded || float.IsNaN(maxDistance) || maxDistance < 0f) {
			return false;
		}
		Camera cam = Camera.main;
		if (cam == null) {
			return false;
		}
		Transform thingTransform = thing.transform;
		Transform camTransform = cam.transform;
		if (thingTransform == null || camTransform == null) {
			return false;
		}
		Vector3 delta = thingTransform.position - camTransform.position;
		float sqrDist = delta.sqrMagnitude;
		if (sqrDist > maxDistance * maxDistance) {
			return false;
		}
		return sqrDist <= 9f || Vector3.Dot(camTransform.forward, delta) >= -0.1f;
	}
}
