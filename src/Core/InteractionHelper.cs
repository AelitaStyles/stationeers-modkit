// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using Assets.Scripts;
using Assets.Scripts.Inventory;
using Assets.Scripts.Objects;
using Assets.Scripts.Util;
using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Implemented by held items that cycle through presets via the mouse wheel when held in the active hand.
/// </summary>
public interface IScrollCycleItem {
	/// <summary>Advances (+1) or reverses (-1) the item's active selection.</summary>
	void OnScrollCycle(int delta);
}

/// <summary>
/// Shared helpers for custom <see cref="Thing.DelayedActionInstance"/> feedback, passive tooltips,
/// held-item scroll cycling, and recursive inventory slot lookups.
/// </summary>
public static class InteractionHelper {
	private const int MaxSlotTreeDepth = 16;

	/// <summary>
	/// Appends <paramref name="line"/> to <see cref="PassiveTooltip.Extended"/> on a new line if non-empty.
	/// </summary>
	public static void AppendPassiveTooltipLine(ref PassiveTooltip tooltip, string line) {
		if (string.IsNullOrEmpty(line)) {
			return;
		}
		tooltip.Extended = string.IsNullOrEmpty(tooltip.Extended)
			? line
			: $"{tooltip.Extended}\n{line}";
	}

	/// <summary>
	/// Handles mouse-wheel scrolling for an active-hand <see cref="IScrollCycleItem"/> inside
	/// <c>InventoryManager.CheckDisplaySlotInput</c>. Returns <c>true</c> if the scroll event was consumed.
	/// </summary>
	public static bool TryHandleHeldItemScroll(InventoryManager manager) {
		if (!IsScrollEligible(manager)) {
			return false;
		}

		float scrollY = Input.mouseScrollDelta.y;
		if (Mathf.Abs(scrollY) < 0.01f || manager.ActiveHand?.Slot?.Get() is not IScrollCycleItem scrollable) {
			return false;
		}

		// Match ConstructionPanel scroll direction: scroll down advances, scroll up reverses.
		scrollable.OnScrollCycle(scrollY < 0f ? 1 : -1);
		return true;
	}

	private static bool IsScrollEligible(InventoryManager manager) {
		return !GameManager.IsBatchMode
			&& manager != null
			&& (manager.ConstructionPanel == null || !manager.ConstructionPanel.IsVisible)
			&& !KeyManager.GetButton(KeyMap.QuantityModifier);
	}

	/// <summary>
	/// Builds a disabled failure <see cref="Thing.DelayedActionInstance"/> from plain strings
	/// (vanilla <c>DelayedActionInstance.Failure</c> only accepts <c>GameString</c>).
	/// </summary>
	public static Thing.DelayedActionInstance DelayedActionFailure(string actionMessage, string reason) {
		var action = new Thing.DelayedActionInstance {
			ActionMessage = actionMessage ?? string.Empty,
			IsDisabled = true
		};
		if (!string.IsNullOrEmpty(reason)) {
			action.AppendStateMessage(reason);
		}
		return action.Fail();
	}

	/// <summary>
	/// Recursively searches <paramref name="root"/>'s <see cref="Thing.Slots"/> tree (hands, belt,
	/// backpack, containers) for the first occupant of type <typeparamref name="T"/> matching
	/// <paramref name="predicate"/>.
	/// </summary>
	public static T FindInSlotTree<T>(Thing root, Func<T, bool> predicate = null) where T : DynamicThing {
		if (!root.IsAlive() || root.Slots == null) {
			return null;
		}
		for (int i = 0; i < root.Slots.Count; i++) {
			T found = FindInSlotTree(root.Slots[i], predicate, MaxSlotTreeDepth);
			if (found != null) {
				return found;
			}
		}
		return null;
	}

	/// <summary>
	/// Recursively searches <paramref name="slot"/> and any nested container slots inside its occupant
	/// for the first item of type <typeparamref name="T"/> matching <paramref name="predicate"/>.
	/// </summary>
	public static T FindInSlotTree<T>(Slot slot, Func<T, bool> predicate = null) where T : DynamicThing {
		return FindInSlotTree(slot, predicate, MaxSlotTreeDepth);
	}

	private static T FindInSlotTree<T>(Slot slot, Func<T, bool> predicate, int remainingDepth) where T : DynamicThing {
		if (slot == null || remainingDepth <= 0) {
			return null;
		}
		DynamicThing occupant = slot.Get();
		if (!occupant.IsAlive()) {
			return null;
		}
		if (occupant is T match && (predicate == null || predicate(match))) {
			return match;
		}
		if (occupant.Slots != null) {
			for (int i = 0; i < occupant.Slots.Count; i++) {
				T found = FindInSlotTree(occupant.Slots[i], predicate, remainingDepth - 1);
				if (found != null) {
					return found;
				}
			}
		}
		return null;
	}
}
