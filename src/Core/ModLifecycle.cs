// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;

namespace Stationeers.ModKit;

/// <summary>
/// Named Stationeers lifecycle phases managed by <see cref="ModLifecycle"/>.
/// </summary>
public enum LifecycleHook {
	/// <summary>Invoked from <c>WorldManager.ClearWorld</c> postfix.</summary>
	ClearWorld = 0,
	/// <summary>Invoked from <c>Prefab.Clear</c> postfix.</summary>
	ClearPrefabs = 1,
	/// <summary>Invoked when <c>Prefab.OnPrefabsLoaded</c> fires.</summary>
	PrefabsLoaded = 2,
	/// <summary>Invoked from <c>WorldManager.BeforeLoadDataFiles</c> prefix.</summary>
	BeforeLoadDataFiles = 3,
	/// <summary>Invoked from <c>WorldManager.AfterLoadDataFiles</c> postfix.</summary>
	AfterLoadDataFiles = 4,
	/// <summary>Invoked from <c>InputPrefabs.PopulateList</c> prefix.</summary>
	BeforePopulateInputPrefabs = 5,
	/// <summary>Invoked from <c>InputPrefabs.PopulateList</c> postfix.</summary>
	InputPrefabsPopulated = 6,
	/// <summary>Invoked from <c>Stationpedia.Initialize</c> prefix.</summary>
	BeforeStationpediaInitialize = 7,
	/// <summary>Invoked from <c>XmlSaveLoad.LoadWorld</c> prefix.</summary>
	WorldLoading = 8,
	/// <summary>Invoked from <c>XmlSaveLoad.GetWorldData</c> postfix.</summary>
	WorldSaving = 9,
	/// <summary>Invoked on permanent plugin teardown in reverse registration order.</summary>
	Shutdown = 10
}

/// <summary>
/// Per-mod lifecycle registry coordinating world unload, prefab cache reset, and plugin shutdown callbacks.
/// Instantiate one per mod so independent mods never collide.
/// </summary>
public sealed partial class ModLifecycle : IDisposable {
	private const int HookCount = 11;

	private readonly object _gate = new();
	private readonly List<Action>[] _hooks = CreateHookTable();
	private readonly List<IDisposable> _disposables = new();

	private static List<Action>[] CreateHookTable() {
		var table = new List<Action>[HookCount];
		for (int i = 0; i < table.Length; i++) {
			table[i] = new List<Action>();
		}
		return table;
	}

	/// <summary>Registers <paramref name="callback"/> for the specified <paramref name="hook"/>.</summary>
	public void On(LifecycleHook hook, Action callback) {
		int index = (int)hook;
		if (callback == null || (uint)index >= HookCount) {
			return;
		}
		lock (_gate) {
			List<Action> list = _hooks[index];
			if (!list.Contains(callback)) {
				list.Add(callback);
			}
		}
	}

	/// <summary>
	/// Registers a tracked <see cref="IDisposable"/> to be disposed in reverse order during
	/// <see cref="RunShutdown"/> or <see cref="Dispose"/>, returning it unchanged for inline use.
	/// </summary>
	public T TrackDisposable<T>(T disposable) where T : class, IDisposable {
		if (disposable == null) {
			return null;
		}
		lock (_gate) {
			if (!_disposables.Contains(disposable)) {
				_disposables.Add(disposable);
			}
		}
		return disposable;
	}

	/// <summary>
	/// Invokes all callbacks registered for <paramref name="hook"/>, forwarding any exceptions to
	/// <paramref name="onError"/> so one failing callback never blocks subsequent callbacks.
	/// </summary>
	public void Run(LifecycleHook hook, Action<Exception> onError = null) {
		int index = (int)hook;
		if ((uint)index >= HookCount) {
			return;
		}
		if (hook == LifecycleHook.Shutdown) {
			RunShutdown(onError);
			return;
		}
		InvokeForward(_hooks[index], onError);
	}

	/// <summary>Registers a callback invoked during <see cref="RunClearWorld"/>.</summary>
	public void OnClearWorld(Action callback) => On(LifecycleHook.ClearWorld, callback);

	/// <summary>Registers a callback invoked during <see cref="RunClearPrefabs"/>.</summary>
	public void OnClearPrefabs(Action callback) => On(LifecycleHook.ClearPrefabs, callback);

	/// <summary>Registers a callback invoked during <see cref="RunPrefabsLoaded"/>.</summary>
	public void OnPrefabsLoaded(Action callback) => On(LifecycleHook.PrefabsLoaded, callback);

	/// <summary>Registers a callback invoked during <see cref="RunBeforeLoadDataFiles"/>.</summary>
	public void OnBeforeLoadDataFiles(Action callback) => On(LifecycleHook.BeforeLoadDataFiles, callback);

	/// <summary>Registers a callback invoked during <see cref="RunAfterLoadDataFiles"/>.</summary>
	public void OnAfterLoadDataFiles(Action callback) => On(LifecycleHook.AfterLoadDataFiles, callback);

	/// <summary>Registers a callback invoked during <see cref="RunBeforePopulateInputPrefabs"/>.</summary>
	public void OnBeforePopulateInputPrefabs(Action callback) => On(LifecycleHook.BeforePopulateInputPrefabs, callback);

	/// <summary>Registers a callback invoked during <see cref="RunInputPrefabsPopulated"/>.</summary>
	public void OnInputPrefabsPopulated(Action callback) => On(LifecycleHook.InputPrefabsPopulated, callback);

	/// <summary>Registers a callback invoked during <see cref="RunBeforeStationpediaInitialize"/>.</summary>
	public void OnBeforeStationpediaInitialize(Action callback) => On(LifecycleHook.BeforeStationpediaInitialize, callback);

	/// <summary>Registers a callback invoked during <see cref="RunWorldLoading"/>.</summary>
	public void OnWorldLoading(Action callback) => On(LifecycleHook.WorldLoading, callback);

	/// <summary>Registers a callback invoked during <see cref="RunWorldSaving"/>.</summary>
	public void OnWorldSaving(Action callback) => On(LifecycleHook.WorldSaving, callback);

	/// <summary>Registers a callback invoked during <see cref="RunShutdown"/> in reverse registration order.</summary>
	public void OnShutdown(Action callback) => On(LifecycleHook.Shutdown, callback);

	/// <summary>Invokes all world-clear callbacks in registration order.</summary>
	public void RunClearWorld(Action<Exception> onError = null) => InvokeForward(_hooks[(int)LifecycleHook.ClearWorld], onError);

	/// <summary>Invokes all prefab-clear callbacks in registration order.</summary>
	public void RunClearPrefabs(Action<Exception> onError = null) => InvokeForward(_hooks[(int)LifecycleHook.ClearPrefabs], onError);

	/// <summary>Invokes all prefabs-loaded callbacks in registration order.</summary>
	public void RunPrefabsLoaded(Action<Exception> onError = null) => InvokeForward(_hooks[(int)LifecycleHook.PrefabsLoaded], onError);

	/// <summary>Invokes all before-load-data-files callbacks in registration order.</summary>
	public void RunBeforeLoadDataFiles(Action<Exception> onError = null) => InvokeForward(_hooks[(int)LifecycleHook.BeforeLoadDataFiles], onError);

	/// <summary>Invokes all after-load-data-files callbacks in registration order.</summary>
	public void RunAfterLoadDataFiles(Action<Exception> onError = null) => InvokeForward(_hooks[(int)LifecycleHook.AfterLoadDataFiles], onError);

	/// <summary>Invokes all before-populate-input-prefabs callbacks in registration order.</summary>
	public void RunBeforePopulateInputPrefabs(Action<Exception> onError = null) => InvokeForward(_hooks[(int)LifecycleHook.BeforePopulateInputPrefabs], onError);

	/// <summary>Invokes all input-prefabs-populated callbacks in registration order.</summary>
	public void RunInputPrefabsPopulated(Action<Exception> onError = null) => InvokeForward(_hooks[(int)LifecycleHook.InputPrefabsPopulated], onError);

	/// <summary>Invokes all <c>Stationpedia.Initialize</c> prefix callbacks in registration order.</summary>
	public void RunBeforeStationpediaInitialize(Action<Exception> onError = null) => InvokeForward(_hooks[(int)LifecycleHook.BeforeStationpediaInitialize], onError);

	/// <summary>Invokes all <c>XmlSaveLoad.LoadWorld</c> prefix callbacks in registration order.</summary>
	public void RunWorldLoading(Action<Exception> onError = null) => InvokeForward(_hooks[(int)LifecycleHook.WorldLoading], onError);

	/// <summary>Invokes all <c>XmlSaveLoad.GetWorldData</c> postfix callbacks in registration order.</summary>
	public void RunWorldSaving(Action<Exception> onError = null) => InvokeForward(_hooks[(int)LifecycleHook.WorldSaving], onError);

	/// <summary>
	/// Invokes all shutdown callbacks and disposes tracked <see cref="IDisposable"/> instances in
	/// reverse registration order, forwarding any exceptions to <paramref name="onError"/>.
	/// </summary>
	public void RunShutdown(Action<Exception> onError = null) {
		InvokeReverse(_hooks[(int)LifecycleHook.Shutdown], onError);
		DisposeTracked(onError);
	}

	/// <summary>
	/// Removes all registered lifecycle callbacks from this instance and detaches it from Harmony dispatch.
	/// </summary>
	public void Clear() {
		lock (_gate) {
			for (int i = 0; i < _hooks.Length; i++) {
				_hooks[i].Clear();
			}
			_disposables.Clear();
		}
		DetachHarmony();
		DetachCommands();
		ClearGameHooks();
	}

	/// <summary>
	/// Disposes any remaining tracked <see cref="IDisposable"/> instances, detaches Harmony and
	/// command registrations, and clears all callbacks.
	/// </summary>
	public void Dispose() {
		DisposeTracked(onError: null);
		Clear();
	}

	partial void DetachHarmony();
	partial void DetachCommands();
	partial void ClearGameHooks();

	private void DisposeTracked(Action<Exception> onError) {
		IDisposable[] snapshot;
		lock (_gate) {
			if (_disposables.Count == 0) {
				return;
			}
			snapshot = _disposables.ToArray();
			_disposables.Clear();
		}
		for (int i = snapshot.Length - 1; i >= 0; i--) {
			try {
				snapshot[i].Dispose();
			} catch (Exception ex) {
				onError?.Invoke(ex);
			}
		}
	}

	private void InvokeForward(List<Action> list, Action<Exception> onError) {
		Action[] snapshot = Snapshot(list);
		for (int i = 0; i < snapshot.Length; i++) {
			try {
				snapshot[i]();
			} catch (Exception ex) {
				onError?.Invoke(ex);
			}
		}
	}

	private void InvokeReverse(List<Action> list, Action<Exception> onError) {
		Action[] snapshot = Snapshot(list);
		for (int i = snapshot.Length - 1; i >= 0; i--) {
			try {
				snapshot[i]();
			} catch (Exception ex) {
				onError?.Invoke(ex);
			}
		}
	}

	private Action[] Snapshot(List<Action> list) {
		lock (_gate) {
			return list.Count == 0 ? Array.Empty<Action>() : list.ToArray();
		}
	}
}
