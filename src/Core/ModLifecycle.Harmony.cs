// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts;
using Assets.Scripts.Objects;
using Assets.Scripts.Serialization;
using Assets.Scripts.UI;
using HarmonyLib;

namespace Stationeers.ModKit;

public sealed partial class ModLifecycle {
	/// <summary>
	/// Wires <see cref="WorldManager.ClearWorld"/>, <see cref="Prefab.Clear"/>,
	/// <see cref="WorldManager.BeforeLoadDataFiles"/>, <see cref="WorldManager.AfterLoadDataFiles"/>,
	/// <see cref="InputPrefabs.PopulateList"/>, <see cref="Stationpedia.Initialize"/>,
	/// <see cref="XmlSaveLoad.LoadWorld"/>, <see cref="XmlSaveLoad.GetWorldData"/>, and
	/// <see cref="Prefab.OnPrefabsLoaded"/> to dispatch lifecycle callbacks on this instance.
	/// </summary>
	public void Patch(Harmony harmony, Action<Exception> onError = null) {
		if (harmony == null) {
			throw new ArgumentNullException(nameof(harmony));
		}
		ModLifecycleHarmony.Register(this, harmony, onError);
		PatchGameHooks(harmony, onError);
	}

	partial void PatchGameHooks(Harmony harmony, Action<Exception> onError);
	partial void DetachHarmony() => ModLifecycleHarmony.Unregister(this);
}

/// <summary>
/// Internal Harmony patch table and static dispatcher for <see cref="ModLifecycle"/> so the public
/// facade stays decoupled from game lifecycle types.
/// </summary>
internal static class ModLifecycleHarmony {
	private static readonly object PatchGate = new();
	private static readonly List<PatchBinding> PatchedLifecycles = new();
	private static readonly List<AppliedPatch> AppliedPatches = new();
	private static Harmony _patchedHarmony;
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

	private readonly struct AppliedPatch {
		public readonly MethodInfo Target;
		public readonly MethodInfo PatchMethod;

		public AppliedPatch(MethodInfo target, MethodInfo patchMethod) {
			Target = target;
			PatchMethod = patchMethod;
		}
	}

	private readonly struct HookSpec {
		public readonly Type TargetType;
		public readonly string TargetMethod;
		public readonly string PatchMethod;
		public readonly bool IsPrefix;

		public HookSpec(Type targetType, string targetMethod, string patchMethod, bool isPrefix) {
			TargetType = targetType;
			TargetMethod = targetMethod;
			PatchMethod = patchMethod;
			IsPrefix = isPrefix;
		}
	}

	private static readonly HookSpec[] Specs = {
		new(typeof(WorldManager), nameof(WorldManager.ClearWorld), nameof(ClearWorldPostfix), isPrefix: false),
		new(typeof(Prefab), nameof(Prefab.Clear), nameof(ClearPrefabsPostfix), isPrefix: false),
		new(typeof(WorldManager), nameof(WorldManager.BeforeLoadDataFiles), nameof(BeforeLoadDataFilesPrefix), isPrefix: true),
		new(typeof(WorldManager), nameof(WorldManager.AfterLoadDataFiles), nameof(AfterLoadDataFilesPostfix), isPrefix: false),
		new(typeof(InputPrefabs), nameof(InputPrefabs.PopulateList), nameof(BeforePopulateInputPrefabsPrefix), isPrefix: true),
		new(typeof(InputPrefabs), nameof(InputPrefabs.PopulateList), nameof(InputPrefabsPopulatedPostfix), isPrefix: false),
		new(typeof(Stationpedia), nameof(Stationpedia.Initialize), nameof(BeforeStationpediaInitializePrefix), isPrefix: true),
		new(typeof(XmlSaveLoad), nameof(XmlSaveLoad.LoadWorld), nameof(WorldLoadingPrefix), isPrefix: true),
		new(typeof(XmlSaveLoad), nameof(XmlSaveLoad.GetWorldData), nameof(WorldSavingPostfix), isPrefix: false)
	};

	internal static void Register(ModLifecycle lifecycle, Harmony harmony, Action<Exception> onError) {
		lock (PatchGate) {
			UpsertBinding(lifecycle, onError);
			EnsureHarmonyPatched(harmony, onError);
			EnsurePrefabsLoadedSubscribed(onError);
		}
	}

	internal static void Unregister(ModLifecycle lifecycle) {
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
			for (int i = 0; i < Specs.Length; i++) {
				ApplyPatch(harmony, Specs[i], onError);
			}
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
			if (evt == null) {
				onError?.Invoke(new MissingMemberException("ModLifecycle could not find event Prefab.OnPrefabsLoaded."));
				return;
			}
			evt.AddEventHandler(null, PrefabsLoadedHandler);
			_prefabsLoadedSubscribed = true;
		} catch (Exception ex) {
			onError?.Invoke(ex);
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

	private static void ApplyPatch(Harmony harmony, HookSpec spec, Action<Exception> onError) {
		try {
			MethodInfo target = AccessTools.Method(spec.TargetType, spec.TargetMethod);
			MethodInfo patchMethod = AccessTools.Method(typeof(ModLifecycleHarmony), spec.PatchMethod);
			if (target == null) {
				onError?.Invoke(new MissingMethodException($"ModLifecycle could not find target method {spec.TargetType.FullName}.{spec.TargetMethod}."));
				return;
			}
			if (patchMethod == null) {
				onError?.Invoke(new MissingMethodException($"ModLifecycle could not find patch method ModLifecycleHarmony.{spec.PatchMethod}."));
				return;
			}
			HarmonyMethod hm = new(patchMethod);
			if (spec.IsPrefix) {
				harmony.Patch(target, prefix: hm);
			} else {
				harmony.Patch(target, postfix: hm);
			}
			AppliedPatches.Add(new AppliedPatch(target, patchMethod));
		} catch (Exception ex) {
			onError?.Invoke(ex);
		}
	}

	private static void Dispatch(LifecycleHook hook) {
		PatchBinding[] snapshot;
		lock (PatchGate) {
			if (PatchedLifecycles.Count == 0) {
				return;
			}
			snapshot = PatchedLifecycles.ToArray();
		}
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.Run(hook, snapshot[i].OnError);
		}
	}

	private static void OnPrefabsLoadedEvent() => Dispatch(LifecycleHook.PrefabsLoaded);
	private static void ClearWorldPostfix() => Dispatch(LifecycleHook.ClearWorld);
	private static void ClearPrefabsPostfix() => Dispatch(LifecycleHook.ClearPrefabs);
	private static void BeforeLoadDataFilesPrefix() => Dispatch(LifecycleHook.BeforeLoadDataFiles);
	private static void AfterLoadDataFilesPostfix() => Dispatch(LifecycleHook.AfterLoadDataFiles);
	private static void BeforePopulateInputPrefabsPrefix() => Dispatch(LifecycleHook.BeforePopulateInputPrefabs);
	private static void InputPrefabsPopulatedPostfix() => Dispatch(LifecycleHook.InputPrefabsPopulated);
	private static void BeforeStationpediaInitializePrefix() => Dispatch(LifecycleHook.BeforeStationpediaInitialize);
	private static void WorldLoadingPrefix() => Dispatch(LifecycleHook.WorldLoading);
	private static void WorldSavingPostfix() => Dispatch(LifecycleHook.WorldSaving);
}
