// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using Assets.Scripts;
using Assets.Scripts.Localization2;
using Assets.Scripts.Networks;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Electrical;
using Assets.Scripts.Objects.Items;
using Assets.Scripts.Objects.Pipes;
using Assets.Scripts.UI;

namespace Stationeers.ModKit;

/// <summary>
/// Shared screwdriver-terminal cycling and cable-network device lookup helpers for custom
/// <see cref="LogicUnitBase"/> devices.
/// </summary>
public static class LogicScrewHelper {
	/// <summary>
	/// Optional handler invoked when a <see cref="Labeller"/> interacts with a custom
	/// <see cref="LogicUnitBase"/> device screw. Allows mods like Delightful Diegetics to open
	/// a device picker on custom modded logic units without a compile-time dependency.
	/// </summary>
	public static Func<
		LogicUnitBase,
		Interactable,
		Interaction,
		bool,
		Device,
		IReadOnlyList<Device>,
		bool,
		Action<Device>,
		Thing.DelayedActionInstance
	> LabellerScrewHandler { get; set; }

	/// <summary>
	/// Cycles a screwdriver-configurable device slot across unique matching devices on
	/// <paramref name="unit"/>'s input and output cable networks.
	/// </summary>
	public static Thing.DelayedActionInstance HandleDeviceScrew<TDevice>(
		LogicUnitBase unit,
		Interactable interactable,
		Interaction interaction,
		bool doAction,
		TDevice current,
		Action<TDevice> assign,
		bool allowClear = true,
		Func<TDevice, bool> filter = null,
		Action onAssigned = null
	) where TDevice : Device {
		Thing.DelayedActionInstance result = new() {
			Duration = 0f,
			ActionMessage = interactable != null ? interactable.ContextualName : string.Empty
		};

		if (!unit.IsAlive()) {
			return result.Fail(GameStrings.RequiresScrewdriver);
		}

		CableNetwork primaryNet = unit.InputNetwork1 ?? unit.DataCableNetwork;
		List<TDevice> candidates = CollectNetworkDevices(primaryNet, unit.OutputNetwork1, filter);

		if (TryHandleLabellerScrew(unit, interactable, interaction, doAction, current, candidates, allowClear, assign, onAssigned, out Thing.DelayedActionInstance handled)) {
			return handled;
		}

		if (!IsHoldingAliveScrewdriver(interaction)) {
			return result.Fail(GameStrings.RequiresScrewdriver);
		}
		if (candidates.Count == 0 && !allowClear) {
			return result.Fail(GameStrings.LogicNoReadableDevices);
		}

		TDevice next = PickNextCandidate(candidates, current, interaction.AltKey, allowClear);
		AppendChangeSettingMessage(result, next);
		ApplyPreviousObjectHint(result);
		if (!doAction) {
			return result.Succeed();
		}

		CommitDeviceSelection(unit, next, assign, onAssigned);
		return result.Succeed();
	}

	private static bool TryHandleLabellerScrew<TDevice>(
		LogicUnitBase unit,
		Interactable interactable,
		Interaction interaction,
		bool doAction,
		TDevice current,
		List<TDevice> candidates,
		bool allowClear,
		Action<TDevice> assign,
		Action onAssigned,
		out Thing.DelayedActionInstance handled
	) where TDevice : Device {
		handled = null;
		if (LabellerScrewHandler == null || interaction.SourceSlot?.Get() is not Labeller) {
			return false;
		}
		List<Device> deviceCandidates = new(candidates.Count);
		for (int i = 0; i < candidates.Count; i++) {
			deviceCandidates.Add(candidates[i]);
		}
		handled = LabellerScrewHandler(
			unit,
			interactable,
			interaction,
			doAction,
			current,
			deviceCandidates,
			allowClear,
			chosen => CommitDeviceSelection(unit, chosen as TDevice, assign, onAssigned)
		);
		return handled != null;
	}

	private static bool IsHoldingAliveScrewdriver(Interaction interaction) =>
		interaction.SourceSlot?.Get() is Screwdriver screwdriver && screwdriver.IsAlive();

	private static void AppendChangeSettingMessage<TDevice>(Thing.DelayedActionInstance result, TDevice next) where TDevice : Device =>
		result.AppendStateMessage(
			GameStrings.GlobalChangeSettingTo,
			next != null ? next.ToTooltip() : GameStrings.LogicNoDevice.AsString()
		);

	private static void CommitDeviceSelection<TDevice>(
		LogicUnitBase unit,
		TDevice next,
		Action<TDevice> assign,
		Action onAssigned
	) where TDevice : Device {
		unit.ScrewSound();
		if (GameManager.RunSimulation) {
			assign?.Invoke(next);
			onAssigned?.Invoke();
		}
	}

	/// <summary>Applies the vanilla "Hold [Ctrl] for previous object" tooltip hint when the quantity modifier is not held.</summary>
	public static void ApplyPreviousObjectHint(Thing.DelayedActionInstance result) {
		if (!GameManager.IsBatchMode && result != null && !KeyManager.GetButton(KeyMap.QuantityModifier)) {
			result.ExtendedMessage = InterfaceStrings.HoldForPreviousObject;
		}
	}

	/// <summary>
	/// Collects unique live <typeparamref name="TDevice"/> instances across up to two cable networks,
	/// sorted alphabetically by <see cref="Thing.DisplayName"/>.
	/// </summary>
	public static List<TDevice> CollectNetworkDevices<TDevice>(
		CableNetwork inputNet,
		CableNetwork outputNet,
		Func<TDevice, bool> filter = null
	) where TDevice : Device {
		List<TDevice> list = new();
		HashSet<long> seen = new();
		CollectFromNetwork(inputNet, list, seen, filter);
		CollectFromNetwork(outputNet, list, seen, filter);
		list.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));
		return list;
	}

	/// <summary>
	/// Returns the next (or previous when <paramref name="reverse"/> is set) candidate in
	/// <paramref name="candidates"/>, optionally wrapping through <c>null</c> when <paramref name="allowClear"/> is true.
	/// </summary>
	public static TDevice PickNextCandidate<TDevice>(
		List<TDevice> candidates,
		TDevice current,
		bool reverse,
		bool allowClear
	) where TDevice : Device {
		int total = candidates.Count + (allowClear ? 1 : 0);
		if (total <= 0) {
			return null;
		}
		int idx = -1;
		if (current != null) {
			idx = candidates.IndexOf(current);
		} else if (allowClear) {
			idx = candidates.Count;
		}
		int nextIdx;
		if (idx < 0) {
			nextIdx = reverse ? Math.Max(0, candidates.Count - 1) : 0;
		} else if (reverse) {
			nextIdx = (idx - 1 + total) % total;
		} else {
			nextIdx = (idx + 1) % total;
		}
		return nextIdx < candidates.Count ? candidates[nextIdx] : null;
	}

	private static void CollectFromNetwork<TDevice>(
		CableNetwork net,
		List<TDevice> target,
		HashSet<long> seen,
		Func<TDevice, bool> filter
	) where TDevice : Device {
		if (net?.DataDeviceList == null) {
			return;
		}
		for (int i = 0; i < net.DataDeviceList.Count; i++) {
			if (net.DataDeviceList[i] is TDevice dev && dev.IsAlive() && seen.Add(dev.ReferenceId)
				&& (filter == null || filter(dev))) {
				target.Add(dev);
			}
		}
	}
}
