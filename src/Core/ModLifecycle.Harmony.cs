// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts;
using Assets.Scripts.Objects;
using Assets.Scripts.UI;
using HarmonyLib;

namespace Stationeers.ModKit;

public sealed partial class ModLifecycle {
	private static readonly object PatchGate = new();
	private static readonly List<PatchBinding> PatchedLifecycles = new();
	private static readonly List<AppliedPatch> AppliedPatches = new();
	private static Harmony _patchedHarmony;
	private static bool _prefabsLoadedSubscribed;
	private static readonly Action PrefabsLoadedHandler = OnPrefabsLoadedEvent;

	/// <summary>Associates a registered <see cref="ModLifecycle"/> instance with its error callback.</summary>
	private readonly struct PatchBinding {
		public readonly ModLifecycle Lifecycle;
		public readonly Action<Exception> OnError;

		public PatchBinding(ModLifecycle lifecycle, Action<Exception> onError) {
			Lifecycle = lifecycle;
			OnError = onError;
		}
	}

	/// <summary>Records an applied Harmony hook so it can be unpatched individually on detach.</summary>
	private readonly struct AppliedPatch {
		public readonly MethodInfo Target;
		public readonly MethodInfo PatchMethod;

		public AppliedPatch(MethodInfo target, MethodInfo patchMethod) {
			Target = target;
			PatchMethod = patchMethod;
		}
	}

	/// <summary>
	/// Wires <see cref="WorldManager.ClearWorld"/>, <see cref="Prefab.Clear"/>,
	/// <see cref="WorldManager.BeforeLoadDataFiles"/>, <see cref="WorldManager.AfterLoadDataFiles"/>,
	/// <see cref="InputPrefabs.PopulateList"/>, <see cref="Stationpedia.Initialize"/>, and
	/// <see cref="Prefab.OnPrefabsLoaded"/> to dispatch lifecycle callbacks on this instance.
	/// </summary>
	public void Patch(Harmony harmony, Action<Exception> onError = null) {
		if (harmony == null) {
			throw new ArgumentNullException(nameof(harmony));
		}

		RegisterBinding(this, harmony, onError);
	}

	partial void DetachHarmony() {
		UnregisterBinding(this);
	}

	private static void RegisterBinding(ModLifecycle lifecycle, Harmony harmony, Action<Exception> onError) {
		lock (PatchGate) {
			UpsertBinding(lifecycle, onError);
			EnsureHarmonyPatched(harmony, onError);
			EnsurePrefabsLoadedSubscribed(onError);
		}
	}

	private static void UpsertBinding(ModLifecycle lifecycle, Action<Exception> onError) {
		for (int i = 0; i < PatchedLifecycles.Count; i++) {
			if (ReferenceEquals(PatchedLifecycles[i].Lifecycle, lifecycle)) {
				PatchedLifecycles[i] = new PatchBinding(lifecycle, onError);
				return;
			}
		}
		PatchedLifecycles.Add(new PatchBinding(lifecycle, onError));
	}

	private static void EnsureHarmonyPatched(Harmony harmony, Action<Exception> onError) {
		if (_patchedHarmony != null) {
			return;
		}
		try {
			ApplyPatch(harmony, typeof(WorldManager), nameof(WorldManager.ClearWorld), nameof(ClearWorldPostfix), isPrefix: false, onError);
			ApplyPatch(harmony, typeof(Prefab), nameof(Prefab.Clear), nameof(ClearPrefabsPostfix), isPrefix: false, onError);
			ApplyPatch(harmony, typeof(WorldManager), nameof(WorldManager.BeforeLoadDataFiles), nameof(BeforeLoadDataFilesPrefix), isPrefix: true, onError);
			ApplyPatch(harmony, typeof(WorldManager), nameof(WorldManager.AfterLoadDataFiles), nameof(AfterLoadDataFilesPostfix), isPrefix: false, onError);
			ApplyPatch(harmony, typeof(InputPrefabs), nameof(InputPrefabs.PopulateList), nameof(BeforePopulateInputPrefabsPrefix), isPrefix: true, onError);
			ApplyPatch(harmony, typeof(InputPrefabs), nameof(InputPrefabs.PopulateList), nameof(InputPrefabsPopulatedPostfix), isPrefix: false, onError);
			ApplyPatch(harmony, typeof(Stationpedia), nameof(Stationpedia.Initialize), nameof(BeforeStationpediaInitializePrefix), isPrefix: true, onError);
		} finally {
			if (AppliedPatches.Count > 0) {
				_patchedHarmony = harmony;
			}
		}
	}

	private static void EnsurePrefabsLoadedSubscribed(Action<Exception> onError) {
		if (_prefabsLoadedSubscribed) {
			return;
		}
		try {
			// Use reflection because Krafs.Publicizer exposes both the event and backing field (CS0229).
			EventInfo evt = typeof(Prefab).GetEvent("OnPrefabsLoaded");
			if (evt != null) {
				evt.AddEventHandler(null, PrefabsLoadedHandler);
				_prefabsLoadedSubscribed = true;
			}
		} catch (Exception ex) {
			onError?.Invoke(ex);
		}
	}

	private static void UnregisterBinding(ModLifecycle lifecycle) {
		lock (PatchGate) {
			for (int i = PatchedLifecycles.Count - 1; i >= 0; i--) {
				if (ReferenceEquals(PatchedLifecycles[i].Lifecycle, lifecycle)) {
					PatchedLifecycles.RemoveAt(i);
				}
			}

			if (PatchedLifecycles.Count != 0) {
				return;
			}

			UnsubscribePrefabsLoaded();
			UnpatchHarmony();
		}
	}

	private static void UnsubscribePrefabsLoaded() {
		if (!_prefabsLoadedSubscribed) {
			return;
		}
		try {
			typeof(Prefab).GetEvent("OnPrefabsLoaded")?.RemoveEventHandler(null, PrefabsLoadedHandler);
		} catch {
			// Ignore teardown errors if the game event is no longer accessible.
		}
		_prefabsLoadedSubscribed = false;
	}

	private static void UnpatchHarmony() {
		if (_patchedHarmony == null) {
			return;
		}
		for (int i = 0; i < AppliedPatches.Count; i++) {
			try {
				_patchedHarmony.Unpatch(AppliedPatches[i].Target, AppliedPatches[i].PatchMethod);
			} catch {
				// Ignore if the caller already called Harmony.UnpatchSelf().
			}
		}
		AppliedPatches.Clear();
		_patchedHarmony = null;
	}

	private static void ApplyPatch(
		Harmony harmony,
		Type targetType,
		string targetMethodName,
		string patchMethodName,
		bool isPrefix,
		Action<Exception> onError
	) {
		try {
			MethodInfo target = AccessTools.Method(targetType, targetMethodName);
			MethodInfo patchMethod = AccessTools.Method(typeof(ModLifecycle), patchMethodName);
			if (target == null || patchMethod == null) {
				return;
			}
			HarmonyMethod hm = new(patchMethod);
			if (isPrefix) {
				harmony.Patch(target, prefix: hm);
			} else {
				harmony.Patch(target, postfix: hm);
			}
			AppliedPatches.Add(new AppliedPatch(target, patchMethod));
		} catch (Exception ex) {
			onError?.Invoke(ex);
		}
	}

	private static PatchBinding[] SnapshotBindings() {
		lock (PatchGate) {
			return PatchedLifecycles.Count == 0 ? Array.Empty<PatchBinding>() : PatchedLifecycles.ToArray();
		}
	}

	private static void OnPrefabsLoadedEvent() {
		PatchBinding[] snapshot = SnapshotBindings();
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunPrefabsLoaded(snapshot[i].OnError);
		}
	}

	private static void ClearWorldPostfix() {
		PatchBinding[] snapshot = SnapshotBindings();
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunClearWorld(snapshot[i].OnError);
		}
	}

	private static void ClearPrefabsPostfix() {
		PatchBinding[] snapshot = SnapshotBindings();
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunClearPrefabs(snapshot[i].OnError);
		}
	}

	private static void BeforeLoadDataFilesPrefix() {
		PatchBinding[] snapshot = SnapshotBindings();
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunBeforeLoadDataFiles(snapshot[i].OnError);
		}
	}

	private static void AfterLoadDataFilesPostfix() {
		PatchBinding[] snapshot = SnapshotBindings();
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunAfterLoadDataFiles(snapshot[i].OnError);
		}
	}

	private static void BeforePopulateInputPrefabsPrefix() {
		PatchBinding[] snapshot = SnapshotBindings();
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunBeforePopulateInputPrefabs(snapshot[i].OnError);
		}
	}

	private static void InputPrefabsPopulatedPostfix() {
		PatchBinding[] snapshot = SnapshotBindings();
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunInputPrefabsPopulated(snapshot[i].OnError);
		}
	}

	private static void BeforeStationpediaInitializePrefix() {
		PatchBinding[] snapshot = SnapshotBindings();
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunBeforeStationpediaInitialize(snapshot[i].OnError);
		}
	}
}
