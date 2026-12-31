// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using Assets.Scripts.Networks;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Electrical;
using Assets.Scripts.Objects.Items;

namespace Stationeers.ModKit;

/// <summary>
/// Off-thread-safe helpers for resolving seated <see cref="ProgrammableChip"/> instances and
/// discovering reachable <see cref="ICircuitHolder"/> targets from a host computer or network.
/// </summary>
public static class CircuitHolderHelper {
	/// <summary>
	/// Returns the <see cref="ProgrammableChip"/> seated inside <paramref name="holder"/>, or <c>null</c> if none is present.
	/// Safe to call from simulation threads without Unity <c>GetComponent</c> lookups.
	/// </summary>
	public static ProgrammableChip GetChip(ICircuitHolder holder) {
		if (holder == null) {
			return null;
		}

		if (holder is Laptop laptop) {
			if (!laptop.IsAlive()) {
				return null;
			}
			ProgrammableChip laptopChip = laptop.ProgrammableChip;
			return laptopChip.IsAlive() ? laptopChip : null;
		}

		return holder is Thing thing ? FindChipInSlots(thing) : null;
	}

	/// <summary>
	/// Attempts to resolve the <see cref="ProgrammableChip"/> seated inside <paramref name="holder"/>.
	/// </summary>
	public static bool TryGetChip(ICircuitHolder holder, out ProgrammableChip chip) {
		chip = GetChip(holder);
		return chip != null;
	}

	/// <summary>
	/// Collects all unique <see cref="ICircuitHolder"/> targets reachable from <paramref name="parentComputer"/>
	/// (itself, any slotted holders, and connected data-cable devices).
	/// </summary>
	public static List<ICircuitHolder> CollectReachableHolders(IComputer parentComputer) {
		List<ICircuitHolder> result = new();
		HashSet<ICircuitHolder> seen = new();
		CollectLocalHolders(parentComputer, result, seen);
		CollectNetworkHolders(parentComputer, result, seen);
		return result;
	}

	/// <summary>Formats a concise UI label for <paramref name="holder"/> indicating whether a chip is seated.</summary>
	public static string FormatHolderOption(ICircuitHolder holder) {
		string name = "IC Holder";
		if (holder is Thing thing) {
			name = string.IsNullOrWhiteSpace(thing.CustomName) ? thing.DisplayName : thing.CustomName;
		}
		ProgrammableChip chip = GetChip(holder);
		return chip != null ? $"{name} [{chip.DisplayName}]" : $"{name} [Empty]";
	}

	private static ProgrammableChip FindChipInSlots(Thing thing) {
		if (!thing.IsAlive() || thing.Slots == null) {
			return null;
		}
		for (int i = 0; i < thing.Slots.Count; i++) {
			Slot slot = thing.Slots[i];
			if (slot != null && slot.Get() is ProgrammableChip chip && chip.IsAlive()) {
				return chip;
			}
		}
		return null;
	}

	private static void CollectLocalHolders(IComputer parentComputer, List<ICircuitHolder> result, HashSet<ICircuitHolder> seen) {
		if (parentComputer is ICircuitHolder direct && seen.Add(direct)) {
			result.Add(direct);
		}
		if (parentComputer is not Thing hostThing || hostThing.Slots == null) {
			return;
		}
		for (int i = 0; i < hostThing.Slots.Count; i++) {
			if (hostThing.Slots[i]?.Get() is ICircuitHolder holder && seen.Add(holder)) {
				result.Add(holder);
			}
		}
	}

	private static void CollectNetworkHolders(IComputer parentComputer, List<ICircuitHolder> result, HashSet<ICircuitHolder> seen) {
		CableNetwork net = (parentComputer as Computer)?.DataCableNetwork;
		if (net?.DeviceList == null) {
			return;
		}
		for (int i = 0; i < net.DeviceList.Count; i++) {
			if (net.DeviceList[i] is ICircuitHolder holder && seen.Add(holder)) {
				result.Add(holder);
			}
		}
	}
}
