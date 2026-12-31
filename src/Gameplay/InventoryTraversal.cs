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
	private const int MaxSlotTreeDepth = 16;

	/// <summary>
	/// Returns <c>true</c> if any alive item inside <paramref name="root"/> (including <paramref name="root"/>
	/// itself when <paramref name="includeRoot"/> is <c>true</c>) matches <paramref name="predicate"/>.
	/// </summary>
	public static bool Any(Thing root, Func<Thing, bool> predicate, bool includeRoot = false) {
		if (!root.IsAlive() || predicate == null) {
			return false;
		}
		HashSet<int> visited = new();
		return FindFirstRecursive(root, predicate, includeRoot, visited, MaxSlotTreeDepth) != null;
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
		CollectRecursive(root, predicate, includeRoot, visited, results, MaxSlotTreeDepth);
	}

	/// <summary>
	/// Recursively searches <paramref name="root"/>'s <see cref="Thing.Slots"/> tree for the first
	/// alive occupant of type <typeparamref name="T"/> matching <paramref name="predicate"/>.
	/// </summary>
	public static T FindFirst<T>(Thing root, Func<T, bool> predicate = null, bool includeRoot = false) where T : Thing {
		if (!root.IsAlive()) {
			return null;
		}
		HashSet<int> visited = new();
		return FindFirstRecursive(root, item => item is T match && (predicate == null || predicate(match)), includeRoot, visited, MaxSlotTreeDepth) as T;
	}

	/// <summary>
	/// Recursively searches <paramref name="slot"/> and any nested container slots inside its occupant
	/// for the first alive item of type <typeparamref name="T"/> matching <paramref name="predicate"/>.
	/// </summary>
	public static T FindFirst<T>(Slot slot, Func<T, bool> predicate = null) where T : DynamicThing {
		DynamicThing occupant = slot?.Get();
		return occupant.IsAlive() ? FindFirst(occupant, predicate, includeRoot: true) : null;
	}

	private static Thing FindFirstRecursive(
		Thing current,
		Func<Thing, bool> predicate,
		bool checkCurrent,
		HashSet<int> visited,
		int remainingDepth
	) {
		if (!current.IsAlive() || remainingDepth <= 0 || !visited.Add(current.GetInstanceID())) {
			return null;
		}
		if (checkCurrent && predicate(current)) {
			return current;
		}
		if (current.Slots == null) {
			return null;
		}
		for (int i = 0; i < current.Slots.Count; i++) {
			DynamicThing occupant = current.Slots[i]?.Get();
			if (occupant != null) {
				Thing found = FindFirstRecursive(occupant, predicate, checkCurrent: true, visited, remainingDepth - 1);
				if (found != null) {
					return found;
				}
			}
		}
		return null;
	}

	private static void CollectRecursive(
		Thing current,
		Func<Thing, bool> predicate,
		bool checkCurrent,
		HashSet<int> visited,
		List<Thing> results,
		int remainingDepth
	) {
		if (!current.IsAlive() || remainingDepth <= 0 || !visited.Add(current.GetInstanceID())) {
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
				CollectRecursive(occupant, predicate, checkCurrent: true, visited, results, remainingDepth - 1);
			}
		}
	}
}
