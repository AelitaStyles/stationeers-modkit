// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Inventory;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Items;
using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Helpers for <see cref="Attack"/> geometry, stackable item consumption, and paint swatch lookups.
/// </summary>
public static class AttackInteractionHelper {
	/// <summary>
	/// Returns the world position of the attacker for <paramref name="attack"/>, falling back to the source item.
	/// </summary>
	public static Vector3 ResolveAttackerPosition(Attack attack) {
#pragma warning disable Harmony003
		if (attack.ActiveHand?.Parent != null) {
			return attack.ActiveHand.Parent.transform.position;
		}
		if (attack.SourceItem != null) {
			return attack.SourceItem.transform.position;
		}
#pragma warning restore Harmony003
		return Vector3.zero;
	}

	/// <summary>
	/// Returns <c>true</c> when <paramref name="attack"/> originates from the local player's active hand.
	/// </summary>
	public static bool IsLocalAttacker(Attack attack) {
#pragma warning disable Harmony003
		Thing attacker = attack.ActiveHand?.Parent;
		Thing localParent = InventoryManager.Parent;
		return !GameManager.IsBatchMode && attacker != null && attacker == localParent;
#pragma warning restore Harmony003
	}

	/// <summary>
	/// Returns <c>true</c> when <paramref name="attackerWorldPos"/> is behind <paramref name="target"/>'s forward plane.
	/// </summary>
	public static bool IsFacingBackSide(Transform target, Vector3 attackerWorldPos) =>
		target != null && Vector3.Dot(target.forward, attackerWorldPos - target.position) < 0f;

	/// <summary>
	/// Consumes one unit from <paramref name="stack"/>, destroying it on the server when depleted.
	/// </summary>
	public static void ConsumeStackUnit(Stackable stack) {
		if (!stack.IsAlive()) {
			return;
		}
		if (stack.Quantity <= 1) {
			OnServer.Destroy(stack);
		} else {
			stack.SetQuantity(stack.Quantity - 1);
		}
	}

	/// <summary>
	/// Returns the swatch index of <paramref name="can"/>'s paint material, or <c>-1</c> if empty or unmapped.
	/// </summary>
	public static int GetCanSwatchIndex(SprayCan can) {
		if (can == null || can.IsEmpty || can.PaintMaterial == null) {
			return -1;
		}
		ColorSwatch swatch = GameManager.GetColorSwatch(can.PaintMaterial);
		return swatch != null && swatch.IsSet ? swatch.Index : -1;
	}

	/// <summary>
	/// Returns <paramref name="thing"/>'s vanilla <see cref="Thing.CustomColor"/> swatch index, or <c>-1</c> if unpainted.
	/// </summary>
	public static int GetVanillaColorIndex(Thing thing) =>
		thing != null && thing.CustomColor != null && thing.CustomColor.IsSet ? thing.CustomColor.Index : -1;

	/// <summary>
	/// Returns the <see cref="ColorSwatch.Normal"/> material for <paramref name="swatchIndex"/>, or <c>null</c> if invalid.
	/// </summary>
	public static Material ResolveSwatchMaterial(int swatchIndex) {
		if (swatchIndex < 0 || !GameManager.IsValidColor(swatchIndex)) {
			return null;
		}
		ColorSwatch swatch = GameManager.GetColorSwatch(swatchIndex);
		return swatch != null && swatch.IsSet ? swatch.Normal : null;
	}
}
