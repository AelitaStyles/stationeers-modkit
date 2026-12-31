// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Entities;
using Assets.Scripts.Objects.Items;
using UnityEngine;

namespace Stationeers.ModKit.Networking;

/// <summary>
/// Server-side authority and vector sanitisation helpers for client-to-server handheld item
/// and weapon action messages.
/// </summary>
public static class HeldItemValidation {
	/// <summary>
	/// Resolves the live, non-dead <see cref="Human"/> controlled by <paramref name="clientId"/>.
	/// </summary>
	public static bool TryResolveAliveSender(long clientId, out Human sender) {
		sender = Client.Find(clientId)?.RegisteredHuman;
		return sender.IsAlive() && !sender.IsDead;
	}

	/// <summary>
	/// Verifies that <paramref name="clientId"/> controls an alive <see cref="Human"/> holding
	/// <paramref name="item"/>, validates that <paramref name="direction"/> is finite and non-zero,
	/// and clamps untrusted <paramref name="origin"/> offsets against the sender's position.
	/// </summary>
	public static bool TryValidateAim(
		long clientId,
		DynamicThing item,
		Vector3 origin,
		Vector3 direction,
		Vector3 fallbackOrigin,
		out Vector3 validatedOrigin,
		out Vector3 validatedDir,
		float maxOriginOffsetMeters = 4f
	) {
		validatedOrigin = fallbackOrigin;
		validatedDir = Vector3.zero;

		if (!item.IsAlive() || !TryResolveAliveSender(clientId, out Human sender) || item.RootParentHuman != sender) {
			return false;
		}
		if (!IsFinite(direction) || direction.sqrMagnitude < 0.0001f) {
			return false;
		}

		if (IsFinite(origin) && Vector3.Distance(origin, sender.Position) <= maxOriginOffsetMeters) {
			validatedOrigin = origin;
		}
		validatedDir = direction.normalized;
		return true;
	}

	/// <summary>Returns <c>true</c> when all components of <paramref name="v"/> are finite numbers.</summary>
	public static bool IsFinite(Vector3 v) =>
		!float.IsNaN(v.x) && !float.IsInfinity(v.x)
		&& !float.IsNaN(v.y) && !float.IsInfinity(v.y)
		&& !float.IsNaN(v.z) && !float.IsInfinity(v.z);

	/// <summary>
	/// Verifies that <paramref name="clientId"/> maps to an alive, non-dead <see cref="Human"/>
	/// within <paramref name="maxDistanceMeters"/> of <paramref name="targetPosition"/>.
	/// </summary>
	public static bool TryValidateSenderInRange(
		long clientId,
		Vector3 targetPosition,
		float maxDistanceMeters,
		out Human sender
	) {
		return TryResolveAliveSender(clientId, out sender)
			&& Vector3.Distance(sender.Position, targetPosition) <= maxDistanceMeters;
	}

	/// <summary>Returns <c>true</c> if <paramref name="human"/> is holding <paramref name="item"/> in either hand.</summary>
	public static bool IsHeldInHand(Human human, DynamicThing item) =>
		human.IsAlive()
		&& item.IsAlive()
		&& (item.ParentSlot == human.LeftHandSlot || item.ParentSlot == human.RightHandSlot);

	/// <summary>
	/// Resolves a live <see cref="Human"/> from a Steam client ID or <see cref="Brain"/> reference ID.
	/// </summary>
	public static bool TryResolveHumanByNetId(ulong netId, out Human human) {
		human = null;
		if (netId == 0UL) {
			return false;
		}
		Human bySteam = Human.Find(netId);
		if (bySteam.IsAlive()) {
			human = bySteam;
			return true;
		}
		Brain brain = Thing.Find<Brain>((long)netId);
		if (brain.IsAlive() && brain.ParentEntity is Human byBrain && byBrain.IsAlive()) {
			human = byBrain;
			return true;
		}
		return false;
	}

	/// <summary>Returns <c>true</c> if <paramref name="human"/> is holding <paramref name="prefabName"/> in either hand.</summary>
	public static bool IsHoldingPrefab(Human human, string prefabName) {
		if (!human.IsAlive() || string.IsNullOrEmpty(prefabName)) {
			return false;
		}
		return MatchesHand(human.LeftHandSlot, prefabName) || MatchesHand(human.RightHandSlot, prefabName);
	}

	private static bool MatchesHand(Slot handSlot, string prefabName) {
		DynamicThing item = handSlot?.Get();
		return item.IsAlive() && string.Equals(item.PrefabName, prefabName, System.StringComparison.Ordinal);
	}
}
