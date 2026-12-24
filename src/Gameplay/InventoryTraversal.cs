// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using Assets.Scripts.Objects;

namespace Stationeers.ModKit;

/// <summary>
/// Cycle-safe recursive slot traversal helpers for scanning a <see cref="Thing"/>'s inventory
/// hierarchy (hands, uniform, backpack, belt, pockets, and nested containers).
/// </summary>
public static class InventoryTraversal {
	/// <summary>
	/// Returns <c>true</c> if any alive item inside <paramref name="root"/> (including <paramref name="root"/>
	/// itself when <paramref name="includeRoot"/> is <c>true</c>) matches <paramref name="predicate"/>.
	/// </summary>
	public static bool Any(Thing root, Func<Thing, bool> predicate, bool includeRoot = false) {
		if (!root.IsAlive() || predicate == null) {
			return false;
		}
		HashSet<int> visited = new();
		return AnyRecursive(root, predicate, includeRoot, visited);
	}

	/// <summary>
	/// Collects all alive items inside <paramref name="root"/> matching <paramref name="predicate"/>
	/// into <paramref name="results"/>.
	/// </summary>
	public static void Collect(Thing root, Func<Thing, bool> predicate, List<Thing> results, bool includeRoot = false) {
		if (!root.IsAlive() || predicate == null || results == null) {
			return;
		}
		HashSet<int> visited = new();
		CollectRecursive(root, predicate, includeRoot, visited, results);
	}

	private static bool AnyRecursive(Thing current, Func<Thing, bool> predicate, bool checkCurrent, HashSet<int> visited) {
		if (!current.IsAlive() || !visited.Add(current.GetInstanceID())) {
			return false;
		}
		if (checkCurrent && predicate(current)) {
			return true;
		}
		if (current.Slots == null) {
			return false;
		}
		for (int i = 0; i < current.Slots.Count; i++) {
			DynamicThing occupant = current.Slots[i]?.Get();
			if (occupant != null && AnyRecursive(occupant, predicate, checkCurrent: true, visited)) {
				return true;
			}
		}
		return false;
	}

	private static void CollectRecursive(
		Thing current,
		Func<Thing, bool> predicate,
		bool checkCurrent,
		HashSet<int> visited,
		List<Thing> results
	) {
		if (!current.IsAlive() || !visited.Add(current.GetInstanceID())) {
			return;
		}
		if (checkCurrent && predicate(current)) {
			results.Add(current);
		}
		if (current.Slots == null) {
			return;
		}
		for (int i = 0; i < current.Slots.Count; i++) {
			DynamicThing occupant = current.Slots[i]?.Get();
			if (occupant != null) {
				CollectRecursive(occupant, predicate, checkCurrent: true, visited, results);
			}
		}
	}
}
