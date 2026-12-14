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
	private readonly List<Action> _clearWorldCallbacks = new();
	private readonly List<Action> _clearPrefabsCallbacks = new();
	private readonly List<Action> _prefabsLoadedCallbacks = new();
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
		_clearWorldCallbacks.Clear();
		_clearPrefabsCallbacks.Clear();
		_prefabsLoadedCallbacks.Clear();
		_shutdownCallbacks.Clear();
		DetachHarmony();
	}

	partial void DetachHarmony();

	private static void Register(List<Action> list, Action callback) {
		if (callback == null || list.Contains(callback)) return;
		list.Add(callback);
	}

	private static void InvokeForward(List<Action> list, Action<Exception> onError) {
		if (list.Count == 0) return;
		Action[] snapshot = list.ToArray();
		for (int i = 0; i < snapshot.Length; i++) {
			try {
				snapshot[i]();
			} catch (Exception ex) {
				onError?.Invoke(ex);
			}
		}
	}

	private static void InvokeReverse(List<Action> list, Action<Exception> onError) {
		if (list.Count == 0) return;
		Action[] snapshot = list.ToArray();
		for (int i = snapshot.Length - 1; i >= 0; i--) {
			try {
				snapshot[i]();
			} catch (Exception ex) {
				onError?.Invoke(ex);
			}
		}
	}
}
