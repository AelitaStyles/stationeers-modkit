// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Electrical;
using Assets.Scripts.Objects.Items;

namespace Stationeers.ModKit;

/// <summary>
/// Off-thread-safe helpers for resolving the seated <see cref="ProgrammableChip"/> inside an <see cref="ICircuitHolder"/>.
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

	/// <summary>
	/// Attempts to resolve the <see cref="ProgrammableChip"/> seated inside <paramref name="holder"/>.
	/// </summary>
	public static bool TryGetChip(ICircuitHolder holder, out ProgrammableChip chip) {
		chip = GetChip(holder);
		return chip != null;
	}
}
