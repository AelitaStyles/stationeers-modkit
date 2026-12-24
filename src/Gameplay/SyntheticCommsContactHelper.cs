// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using Assets.Scripts;
using Assets.Scripts.Objects.Electrical;
using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Shared helpers for synthetic non-trading <see cref="TraderContact"/> entries and
/// <see cref="SatelliteDish"/> post-load pose synchronisation.
/// </summary>
public static class SyntheticCommsContactHelper {
	/// <summary>
	/// Clones the first valid <see cref="ContactSlot"/> with an icon sprite for synthetic contacts.
	/// </summary>
	public static ContactSlot CloneContactSlot() {
		if (ContactSlot.ContactSlots == null) {
			return null;
		}
		for (int i = 0; i < ContactSlot.ContactSlots.Count; i++) {
			ContactSlot existing = ContactSlot.ContactSlots[i];
			if (existing != null
				&& existing.ContactSlotData != null
				&& existing.ContactSlotData.Icon != null
				&& existing.ContactSlotData.Icon.IconSprite != null) {
				return new ContactSlot(existing.ContactSlotData);
			}
		}
		return null;
	}

	/// <summary>
	/// Syncs <see cref="SatelliteDish.DishForward"/> from <see cref="SatelliteDish.DishTransform"/>.up
	/// to work around vanilla <c>DeserializeSave</c> snapshotting <c>(0, 1, 0)</c> before the Animator evaluates.
	/// </summary>
	public static void SyncDishForward(SatelliteDish dish) {
		if (!dish.IsAlive() || dish.DishTransform == null) {
			return;
		}
		Vector3 liveForward = dish.DishTransform.up;
		if (liveForward.sqrMagnitude > 0.001f && (liveForward - dish.DishForward).sqrMagnitude > 0.0001f) {
			dish.DishForward = liveForward;
			dish._isDirty = true;
		}
	}

	/// <summary>
	/// Temporarily removes matching contacts from <see cref="TraderContact.AllStationContacts"/>
	/// before world save or multiplayer join serialisation.
	/// </summary>
	public static List<TraderContact> DetachMatching(Func<TraderContact, bool> predicate) {
		List<TraderContact> detached = new();
		if (predicate == null || TraderContact.AllStationContacts == null) {
			return detached;
		}
		for (int i = TraderContact.AllStationContacts.Count - 1; i >= 0; i--) {
			TraderContact contact = TraderContact.AllStationContacts[i];
			if (contact != null && predicate(contact)) {
				TraderContact.AllStationContacts.RemoveAt(i);
				detached.Add(contact);
			}
		}
		return detached;
	}

	/// <summary>
	/// Restores previously detached synthetic contacts back into <see cref="TraderContact.AllStationContacts"/>.
	/// </summary>
	public static void RestoreDetached(IReadOnlyList<TraderContact> detached, Func<TraderContact, bool> stillValid = null) {
		if (detached == null || TraderContact.AllStationContacts == null) {
			return;
		}
		for (int i = 0; i < detached.Count; i++) {
			TraderContact contact = detached[i];
			if (contact == null || (stillValid != null && !stillValid(contact))) {
				continue;
			}
			if (!TraderContact.AllStationContacts.Contains(contact)) {
				TraderContact.AllStationContacts.Add(contact);
			}
		}
	}
}
