// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts;
using Assets.Scripts.Objects;
using HarmonyLib;

namespace Stationeers.ModKit;

public sealed partial class ModLifecycle {
	private static readonly List<PatchBinding> PatchedLifecycles = new();
	private static bool _harmonyPatched;
	private static bool _prefabsLoadedSubscribed;
	private static readonly Action PrefabsLoadedHandler = OnPrefabsLoadedEvent;

	private readonly struct PatchBinding {
		public readonly ModLifecycle Lifecycle;
		public readonly Action<Exception> OnError;

		public PatchBinding(ModLifecycle lifecycle, Action<Exception> onError) {
			Lifecycle = lifecycle;
			OnError = onError;
		}
	}

	/// <summary>
	/// Wires <see cref="WorldManager.ClearWorld"/> and <see cref="Prefab.Clear"/> Harmony postfixes
	/// to invoke <see cref="RunClearWorld"/> and <see cref="RunClearPrefabs"/> on this lifecycle instance.
	/// </summary>
	public void Patch(Harmony harmony, Action<Exception> onError = null) {
		if (harmony == null) {
			throw new ArgumentNullException(nameof(harmony));
		}

		bool updated = false;
		for (int i = 0; i < PatchedLifecycles.Count; i++) {
			if (ReferenceEquals(PatchedLifecycles[i].Lifecycle, this)) {
				PatchedLifecycles[i] = new PatchBinding(this, onError);
				updated = true;
				break;
			}
		}
		if (!updated) {
			PatchedLifecycles.Add(new PatchBinding(this, onError));
		}

		if (_harmonyPatched) return;

		MethodInfo clearWorld = AccessTools.Method(typeof(WorldManager), nameof(WorldManager.ClearWorld));
		if (clearWorld != null) {
			harmony.Patch(clearWorld, postfix: new HarmonyMethod(typeof(ModLifecycle), nameof(ClearWorldPostfix)));
		}

		MethodInfo clearPrefabs = AccessTools.Method(typeof(Prefab), nameof(Prefab.Clear));
		if (clearPrefabs != null) {
			harmony.Patch(clearPrefabs, postfix: new HarmonyMethod(typeof(ModLifecycle), nameof(ClearPrefabsPostfix)));
		}

		if (!_prefabsLoadedSubscribed) {
			EventInfo evt = typeof(Prefab).GetEvent("OnPrefabsLoaded");
			if (evt != null) {
				evt.AddEventHandler(null, PrefabsLoadedHandler);
				_prefabsLoadedSubscribed = true;
			}
		}

		_harmonyPatched = true;
	}

	partial void DetachHarmony() {
		for (int i = PatchedLifecycles.Count - 1; i >= 0; i--) {
			if (ReferenceEquals(PatchedLifecycles[i].Lifecycle, this)) {
				PatchedLifecycles.RemoveAt(i);
			}
		}
		if (PatchedLifecycles.Count == 0) {
			if (_prefabsLoadedSubscribed) {
				typeof(Prefab).GetEvent("OnPrefabsLoaded")?.RemoveEventHandler(null, PrefabsLoadedHandler);
				_prefabsLoadedSubscribed = false;
			}
			_harmonyPatched = false;
		}
	}

	private static void OnPrefabsLoadedEvent() {
		if (PatchedLifecycles.Count == 0) return;
		PatchBinding[] snapshot = PatchedLifecycles.ToArray();
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunPrefabsLoaded(snapshot[i].OnError);
		}
	}

	private static void ClearWorldPostfix() {
		if (PatchedLifecycles.Count == 0) return;
		PatchBinding[] snapshot = PatchedLifecycles.ToArray();
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunClearWorld(snapshot[i].OnError);
		}
	}

	private static void ClearPrefabsPostfix() {
		if (PatchedLifecycles.Count == 0) return;
		PatchBinding[] snapshot = PatchedLifecycles.ToArray();
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunClearPrefabs(snapshot[i].OnError);
		}
	}
}
