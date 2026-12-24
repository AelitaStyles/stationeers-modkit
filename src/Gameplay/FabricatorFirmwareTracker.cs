// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Assets.Scripts;
using Assets.Scripts.Networking;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Electrical;
using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Tracks per-fabricator firmware unlock state, active flash sequences (with optional Delightful
/// Diegetics monitor overlay), <see cref="ThingSaveData.States"/> persistence, and multiplayer
/// join snapshots for a <see cref="SimpleFabricatorBase"/> type.
/// </summary>
public sealed class FabricatorFirmwareTracker<TFabricator>
	where TFabricator : SimpleFabricatorBase {
	private const double FlashGraceSeconds = 2.0;
	private const float MaxFlashDurationSeconds = 3600f;

	private readonly ThingByteSettingStore<bool> _unlockStore;
	private readonly Dictionary<long, long> _flashingDeadlines = new();

	/// <summary>Creates a firmware unlock tracker backed by <paramref name="statePrefix"/>.</summary>
	public FabricatorFirmwareTracker(string statePrefix) {
		_unlockStore = new ThingByteSettingStore<bool>(
			statePrefix: statePrefix,
			defaultValue: false,
			isDefault: static v => !v,
			pack: static v => v ? (byte)1 : (byte)0,
			unpack: static b => b != 0
		);
	}

	/// <summary>Returns <c>true</c> if <paramref name="fabricatorId"/> has firmware installed.</summary>
	public bool IsUnlocked(long fabricatorId) => _unlockStore.Get(fabricatorId);

	/// <summary>Returns <c>true</c> if <paramref name="fabricatorId"/> is currently mid-flash.</summary>
	public bool IsFlashing(long fabricatorId) => IsFlashingAtTick(fabricatorId, Stopwatch.GetTimestamp());

	/// <summary>
	/// Evaluates whether <paramref name="fabricatorId"/> is still mid-flash at <paramref name="nowTicks"/>,
	/// evicting expired, destroyed, or deactivated fabricator entries automatically.
	/// </summary>
	internal bool IsFlashingAtTick(long fabricatorId, long nowTicks) {
		if (fabricatorId <= 0L || !_flashingDeadlines.TryGetValue(fabricatorId, out long deadlineTicks)) {
			return false;
		}
		if (nowTicks >= deadlineTicks
			|| !ThingLifetime.TryFindAlive<TFabricator>(fabricatorId, out TFabricator live)
			|| !live.isActiveAndEnabled) {
			_flashingDeadlines.Remove(fabricatorId);
			return false;
		}
		return true;
	}

	/// <summary>Starts a firmware flash sequence on <paramref name="fabricator"/>.</summary>
	public void StartFlash(
		TFabricator fabricator,
		float durationSeconds,
		string title,
		bool verified,
		Action onBroadcast = null,
		Action<TFabricator> onUnlocked = null
	) {
		if (!CanStartFlash(fabricator)) {
			return;
		}

		long fabricatorId = fabricator.ReferenceId;
		float safeDuration = SanitiseDuration(durationSeconds);
		_flashingDeadlines[fabricatorId] = ComputeDeadlineTicks(Stopwatch.GetTimestamp(), safeDuration);
		onBroadcast?.Invoke();

		if (safeDuration <= 0f || !fabricator.isActiveAndEnabled) {
			CompleteFlash(fabricator, fabricatorId, onUnlocked);
			return;
		}

		bool handledByDd = !GameManager.IsBatchMode && DiegeticFirmwareUploadBridge.TryTrigger(
			fabricator,
			safeDuration,
			title,
			verified,
			() => CompleteFlash(fabricator, fabricatorId, onUnlocked)
		);
		if (!handledByDd) {
			StartVanillaFlash(fabricator, fabricatorId, safeDuration, onUnlocked);
		}
	}

	/// <summary>Validates that <paramref name="fabricator"/> is alive, registered, locked, and not already flashing.</summary>
	private bool CanStartFlash(TFabricator fabricator) =>
		fabricator.IsAlive()
		&& fabricator.ReferenceId > 0L
		&& !IsUnlocked(fabricator.ReferenceId)
		&& !IsFlashing(fabricator.ReferenceId);

	/// <summary>Clamps <paramref name="durationSeconds"/> to a finite non-negative flash duration.</summary>
	internal static float SanitiseDuration(float durationSeconds) {
		if (!(durationSeconds > 0f) || float.IsInfinity(durationSeconds)) {
			return 0f;
		}
		return durationSeconds > MaxFlashDurationSeconds ? MaxFlashDurationSeconds : durationSeconds;
	}

	/// <summary>Marks <paramref name="fabricator"/> unlocked immediately and refreshes its recipes.</summary>
	public void MarkUnlocked(TFabricator fabricator) {
		if (!fabricator.IsAlive() || fabricator.ReferenceId <= 0L) {
			return;
		}
		_unlockStore.SetLocal(fabricator.ReferenceId, true);
		_flashingDeadlines.Remove(fabricator.ReferenceId);
		fabricator.NeedsValidate = true;
		fabricator.RefreshDynamicThings();
	}

	/// <summary>Records a pending unlock received before the fabricator finished spawning.</summary>
	public void SetPendingUnlock(long fabricatorId) => _unlockStore.SetLocal(fabricatorId, true);

	/// <summary>Writes unlock state into <paramref name="savedData"/>.</summary>
	public void WriteToSaveData(TFabricator fabricator, ThingSaveData savedData) {
		if (fabricator != null) {
			_unlockStore.WriteToSaveData(fabricator.ReferenceId, savedData);
		}
	}

	/// <summary>Reads unlock state from <paramref name="saveData"/>.</summary>
	public void ReadFromSaveData(TFabricator fabricator, ThingSaveData saveData) {
		if (fabricator != null) {
			_unlockStore.ReadFromSaveData(fabricator.ReferenceId, saveData);
		}
	}

	/// <summary>Refreshes recipes on <paramref name="fabricator"/> if it already has a restored unlock.</summary>
	public void ApplyRestoredUnlock(TFabricator fabricator) {
		if (fabricator.IsAlive() && _unlockStore.Get(fabricator.ReferenceId)) {
			fabricator.NeedsValidate = true;
			fabricator.RefreshDynamicThings();
		}
	}

	/// <summary>Removes tracked state for a destroyed fabricator.</summary>
	public void Remove(long fabricatorId) {
		_unlockStore.Remove(fabricatorId);
		_flashingDeadlines.Remove(fabricatorId);
	}

	/// <summary>Serialises unlocked fabricator IDs into the multiplayer join prefix.</summary>
	public void SerializeJoinSnapshot(RocketBinaryWriter writer) => _unlockStore.SerializeJoinSnapshot(writer);

	/// <summary>Deserialises unlocked fabricator IDs from the multiplayer join prefix.</summary>
	public bool DeserializeJoinSnapshot(RocketBinaryReader reader) => _unlockStore.DeserializeJoinSnapshot(reader);

	/// <summary>Clears all per-world unlock and flashing state on <c>WorldManager.ClearWorld</c>.</summary>
	public void ClearSessionState() {
		_unlockStore.Clear();
		_flashingDeadlines.Clear();
	}

	/// <summary>Computes the monotonic <see cref="Stopwatch"/> deadline tick for a flash starting at <paramref name="startTicks"/>.</summary>
	internal static long ComputeDeadlineTicks(long startTicks, float durationSeconds) {
		long spanTicks = (long)((durationSeconds + FlashGraceSeconds) * Stopwatch.Frequency);
		return startTicks + spanTicks;
	}

	/// <summary>Starts the fallback real-time coroutine when no diegetic firmware overlay is handling the flash.</summary>
	private void StartVanillaFlash(
		TFabricator fabricator,
		long fabricatorId,
		float durationSeconds,
		Action<TFabricator> onUnlocked
	) {
		try {
			fabricator.StartCoroutine(VanillaFlashCoroutine(fabricator, fabricatorId, durationSeconds, onUnlocked));
		} catch (Exception) {
			// If Unity rejects the coroutine (e.g. fabricator deactivated mid-frame), finish cleanly so the ID never sticks.
			CompleteFlash(fabricator, fabricatorId, onUnlocked);
		}
	}

	/// <summary>Waits in real time (matching the <see cref="Stopwatch"/> deadline and diegetic overlay clock) before unlocking.</summary>
	private IEnumerator VanillaFlashCoroutine(
		TFabricator fabricator,
		long fabricatorId,
		float durationSeconds,
		Action<TFabricator> onUnlocked
	) {
		yield return new WaitForSecondsRealtime(durationSeconds);
		CompleteFlash(fabricator, fabricatorId, onUnlocked);
	}

	/// <summary>Finalises an in-flight flash, unlocking the fabricator once if still alive and not yet unlocked.</summary>
	private void CompleteFlash(TFabricator fabricator, long fabricatorId, Action<TFabricator> onUnlocked) {
		_flashingDeadlines.Remove(fabricatorId);
		if (!fabricator.IsAlive() || IsUnlocked(fabricatorId)) {
			return;
		}
		MarkUnlocked(fabricator);
		onUnlocked?.Invoke(fabricator);
	}
}
