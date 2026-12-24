// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;

namespace Stationeers.ModKit;

/// <summary>
/// Per-mod lifecycle registry coordinating world unload, prefab cache reset, and plugin shutdown callbacks.
/// Instantiate one per mod so independent mods never collide.
/// </summary>
public sealed partial class ModLifecycle {
	private readonly object _gate = new();
	private readonly List<Action> _clearWorldCallbacks = new();
	private readonly List<Action> _clearPrefabsCallbacks = new();
	private readonly List<Action> _prefabsLoadedCallbacks = new();
	private readonly List<Action> _beforeLoadDataFilesCallbacks = new();
	private readonly List<Action> _afterLoadDataFilesCallbacks = new();
	private readonly List<Action> _beforePopulateInputPrefabsCallbacks = new();
	private readonly List<Action> _inputPrefabsPopulatedCallbacks = new();
	private readonly List<Action> _beforeStationpediaInitializeCallbacks = new();
	private readonly List<Action> _shutdownCallbacks = new();

	/// <summary>
	/// Registers a callback invoked during <see cref="RunClearWorld"/> (typically from a <c>WorldManager.ClearWorld</c> postfix).
	/// </summary>
	public void OnClearWorld(Action callback) {
		Register(_clearWorldCallbacks, callback);
	}

	/// <summary>
	/// Registers a callback invoked during <see cref="RunClearPrefabs"/> (typically from a <c>Prefab.Clear</c> postfix).
	/// </summary>
	public void OnClearPrefabs(Action callback) {
		Register(_clearPrefabsCallbacks, callback);
	}

	/// <summary>
	/// Registers a callback invoked during <see cref="RunPrefabsLoaded"/> (when <c>Prefab.OnPrefabsLoaded</c> fires).
	/// </summary>
	public void OnPrefabsLoaded(Action callback) {
		Register(_prefabsLoadedCallbacks, callback);
	}

	/// <summary>
	/// Registers a callback invoked during <see cref="RunBeforeLoadDataFiles"/> (from a <c>WorldManager.BeforeLoadDataFiles</c> prefix).
	/// </summary>
	public void OnBeforeLoadDataFiles(Action callback) {
		Register(_beforeLoadDataFilesCallbacks, callback);
	}

	/// <summary>
	/// Registers a callback invoked during <see cref="RunAfterLoadDataFiles"/> (from a <c>WorldManager.AfterLoadDataFiles</c> postfix).
	/// </summary>
	public void OnAfterLoadDataFiles(Action callback) {
		Register(_afterLoadDataFilesCallbacks, callback);
	}

	/// <summary>
	/// Registers a callback invoked during <see cref="RunBeforePopulateInputPrefabs"/> (from an <c>InputPrefabs.PopulateList</c> prefix).
	/// </summary>
	public void OnBeforePopulateInputPrefabs(Action callback) {
		Register(_beforePopulateInputPrefabsCallbacks, callback);
	}

	/// <summary>
	/// Registers a callback invoked during <see cref="RunInputPrefabsPopulated"/> (from an <c>InputPrefabs.PopulateList</c> postfix).
	/// </summary>
	public void OnInputPrefabsPopulated(Action callback) {
		Register(_inputPrefabsPopulatedCallbacks, callback);
	}

	/// <summary>
	/// Registers a callback invoked during <see cref="RunBeforeStationpediaInitialize"/> (from a <c>Stationpedia.Initialize</c> prefix).
	/// </summary>
	public void OnBeforeStationpediaInitialize(Action callback) {
		Register(_beforeStationpediaInitializeCallbacks, callback);
	}

	/// <summary>
	/// Registers a callback invoked during <see cref="RunShutdown"/> (typically from plugin <c>OnDestroy</c>), in reverse registration order.
	/// </summary>
	public void OnShutdown(Action callback) {
		Register(_shutdownCallbacks, callback);
	}

	/// <summary>
	/// Invokes all world-clear callbacks in registration order, forwarding any exceptions to <paramref name="onError"/>
	/// so one failing reset never blocks subsequent callbacks.
	/// </summary>
	public void RunClearWorld(Action<Exception> onError = null) {
		InvokeForward(_clearWorldCallbacks, onError);
	}

	/// <summary>
	/// Invokes all prefab-clear callbacks in registration order, forwarding any exceptions to <paramref name="onError"/>
	/// so one failing reset never blocks subsequent callbacks.
	/// </summary>
	public void RunClearPrefabs(Action<Exception> onError = null) {
		InvokeForward(_clearPrefabsCallbacks, onError);
	}

	/// <summary>
	/// Invokes all prefabs-loaded callbacks in registration order, forwarding any exceptions to <paramref name="onError"/>.
	/// </summary>
	public void RunPrefabsLoaded(Action<Exception> onError = null) {
		InvokeForward(_prefabsLoadedCallbacks, onError);
	}

	/// <summary>
	/// Invokes all before-load-data-files callbacks in registration order, forwarding any exceptions to <paramref name="onError"/>.
	/// </summary>
	public void RunBeforeLoadDataFiles(Action<Exception> onError = null) {
		InvokeForward(_beforeLoadDataFilesCallbacks, onError);
	}

	/// <summary>
	/// Invokes all after-load-data-files callbacks in registration order, forwarding any exceptions to <paramref name="onError"/>.
	/// </summary>
	public void RunAfterLoadDataFiles(Action<Exception> onError = null) {
		InvokeForward(_afterLoadDataFilesCallbacks, onError);
	}

	/// <summary>
	/// Invokes all before-populate-input-prefabs callbacks in registration order, forwarding any exceptions to <paramref name="onError"/>.
	/// </summary>
	public void RunBeforePopulateInputPrefabs(Action<Exception> onError = null) {
		InvokeForward(_beforePopulateInputPrefabsCallbacks, onError);
	}

	/// <summary>
	/// Invokes all input-prefabs-populated callbacks in registration order, forwarding any exceptions to <paramref name="onError"/>.
	/// </summary>
	public void RunInputPrefabsPopulated(Action<Exception> onError = null) {
		InvokeForward(_inputPrefabsPopulatedCallbacks, onError);
	}

	/// <summary>
	/// Invokes all <c>Stationpedia.Initialize</c> prefix callbacks in registration order, forwarding any exceptions to <paramref name="onError"/>.
	/// </summary>
	public void RunBeforeStationpediaInitialize(Action<Exception> onError = null) {
		InvokeForward(_beforeStationpediaInitializeCallbacks, onError);
	}

	/// <summary>
	/// Invokes all shutdown callbacks in reverse registration order, forwarding any exceptions to <paramref name="onError"/>
	/// so one failing teardown never blocks subsequent callbacks.
	/// </summary>
	public void RunShutdown(Action<Exception> onError = null) {
		InvokeReverse(_shutdownCallbacks, onError);
	}

	/// <summary>
	/// Removes all registered lifecycle callbacks from this instance and detaches it from Harmony dispatch.
	/// </summary>
	public void Clear() {
		lock (_gate) {
			_clearWorldCallbacks.Clear();
			_clearPrefabsCallbacks.Clear();
			_prefabsLoadedCallbacks.Clear();
			_beforeLoadDataFilesCallbacks.Clear();
			_afterLoadDataFilesCallbacks.Clear();
			_beforePopulateInputPrefabsCallbacks.Clear();
			_inputPrefabsPopulatedCallbacks.Clear();
			_beforeStationpediaInitializeCallbacks.Clear();
			_shutdownCallbacks.Clear();
		}
		DetachHarmony();
	}

	partial void DetachHarmony();

	private void Register(List<Action> list, Action callback) {
		if (callback == null) return;
		lock (_gate) {
			if (list.Contains(callback)) return;
			list.Add(callback);
		}
	}

	private void InvokeForward(List<Action> list, Action<Exception> onError) {
		Action[] snapshot;
		lock (_gate) {
			if (list.Count == 0) return;
			snapshot = list.ToArray();
		}
		for (int i = 0; i < snapshot.Length; i++) {
			try {
				snapshot[i]();
			} catch (Exception ex) {
				onError?.Invoke(ex);
			}
		}
	}

	private void InvokeReverse(List<Action> list, Action<Exception> onError) {
		Action[] snapshot;
		lock (_gate) {
			if (list.Count == 0) return;
			snapshot = list.ToArray();
		}
		for (int i = snapshot.Length - 1; i >= 0; i--) {
			try {
				snapshot[i]();
			} catch (Exception ex) {
				onError?.Invoke(ex);
			}
		}
	}
}
