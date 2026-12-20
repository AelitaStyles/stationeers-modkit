// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Unity-safe component lookup helpers using explicit <c>!= null</c> checks so destroyed Unity
/// objects are never treated as live references.
/// </summary>
public static class ComponentLookup {
	/// <summary>
	/// Returns the existing <typeparamref name="T"/> component on <paramref name="owner"/>, or
	/// attaches and returns a new one. Returns <c>null</c> when <paramref name="owner"/> is null or destroyed.
	/// </summary>
	public static T GetOrAdd<T>(GameObject owner) where T : Component {
		if (owner == null) {
			return null;
		}
		T existing = owner.GetComponent<T>();
		if (existing != null) {
			return existing;
		}
		return owner.AddComponent<T>();
	}

	/// <summary>
	/// Returns the existing <typeparamref name="T"/> component on <paramref name="owner"/>'s
	/// <see cref="GameObject"/>, or attaches and returns a new one. Returns <c>null</c> when
	/// <paramref name="owner"/> is null or destroyed.
	/// </summary>
	public static T GetOrAdd<T>(Component owner) where T : Component {
		if (owner == null) {
			return null;
		}
		return GetOrAdd<T>(owner.gameObject);
	}

	/// <summary>
	/// Searches <paramref name="owner"/> and then its child hierarchy for the first
	/// <typeparamref name="T"/> component. Returns <c>null</c> when <paramref name="owner"/> is null or destroyed.
	/// </summary>
	public static T FindInSelfOrChildren<T>(GameObject owner, bool includeInactive = true) where T : Component {
		if (owner == null) {
			return null;
		}
		T existing = owner.GetComponent<T>();
		if (existing != null) {
			return existing;
		}
		return owner.GetComponentInChildren<T>(includeInactive);
	}

	/// <summary>
	/// Searches <paramref name="owner"/>'s <see cref="GameObject"/> and then its child hierarchy for
	/// the first <typeparamref name="T"/> component. Returns <c>null</c> when <paramref name="owner"/>
	/// is null or destroyed.
	/// </summary>
	public static T FindInSelfOrChildren<T>(Component owner, bool includeInactive = true) where T : Component {
		if (owner == null) {
			return null;
		}
		return FindInSelfOrChildren<T>(owner.gameObject, includeInactive);
	}

	/// <summary>
	/// Searches <paramref name="owner"/> and its child hierarchy (including inactive children) for a
	/// <see cref="BoxCollider"/>. Returns <c>null</c> when <paramref name="owner"/> is null or destroyed.
	/// </summary>
	public static BoxCollider FindBoxCollider(GameObject owner) {
		return FindInSelfOrChildren<BoxCollider>(owner);
	}

	/// <summary>
	/// Searches <paramref name="owner"/>'s <see cref="GameObject"/> and its child hierarchy (including
	/// inactive children) for a <see cref="BoxCollider"/>. Returns <c>null</c> when <paramref name="owner"/>
	/// is null or destroyed.
	/// </summary>
	public static BoxCollider FindBoxCollider(Component owner) {
		return FindInSelfOrChildren<BoxCollider>(owner);
	}
}
