// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using Xunit;

namespace Stationeers.ModKit.Tests;

public sealed class ModLifecycleTests {
	[Fact]
	public void RunClearWorld_InvokesCallbacksInRegistrationOrder() {
		var lifecycle = new ModLifecycle();
		var order = new List<int>();

		lifecycle.OnClearWorld(() => order.Add(1));
		lifecycle.OnClearWorld(() => order.Add(2));
		lifecycle.OnClearWorld(() => order.Add(3));

		lifecycle.RunClearWorld();

		Assert.Equal(new[] { 1, 2, 3 }, order);
	}

	[Fact]
	public void RunClearPrefabs_InvokesCallbacksInRegistrationOrder() {
		var lifecycle = new ModLifecycle();
		var order = new List<int>();

		lifecycle.OnClearPrefabs(() => order.Add(1));
		lifecycle.OnClearPrefabs(() => order.Add(2));
		lifecycle.OnClearPrefabs(() => order.Add(3));

		lifecycle.RunClearPrefabs();

		Assert.Equal(new[] { 1, 2, 3 }, order);
	}

	[Fact]
	public void RunShutdown_InvokesCallbacksInReverseRegistrationOrder() {
		var lifecycle = new ModLifecycle();
		var order = new List<int>();

		lifecycle.OnShutdown(() => order.Add(1));
		lifecycle.OnShutdown(() => order.Add(2));
		lifecycle.OnShutdown(() => order.Add(3));

		lifecycle.RunShutdown();

		Assert.Equal(new[] { 3, 2, 1 }, order);
	}

	[Fact]
	public void RunClearWorld_ThrowingCallback_InvokesOnErrorAndContinues() {
		var lifecycle = new ModLifecycle();
		var executed = new List<string>();
		var errors = new List<Exception>();
		var boom = new InvalidOperationException("world reset failed");

		lifecycle.OnClearWorld(() => executed.Add("first"));
		lifecycle.OnClearWorld(() => throw boom);
		lifecycle.OnClearWorld(() => executed.Add("third"));

		lifecycle.RunClearWorld(errors.Add);

		Assert.Equal(new[] { "first", "third" }, executed);
		Assert.Single(errors);
		Assert.Same(boom, errors[0]);
	}

	[Fact]
	public void RunClearPrefabs_ThrowingCallback_InvokesOnErrorAndContinues() {
		var lifecycle = new ModLifecycle();
		var executed = new List<string>();
		var errors = new List<Exception>();
		var boom = new InvalidOperationException("prefab reset failed");

		lifecycle.OnClearPrefabs(() => executed.Add("first"));
		lifecycle.OnClearPrefabs(() => throw boom);
		lifecycle.OnClearPrefabs(() => executed.Add("third"));

		lifecycle.RunClearPrefabs(errors.Add);

		Assert.Equal(new[] { "first", "third" }, executed);
		Assert.Single(errors);
		Assert.Same(boom, errors[0]);
	}

	[Fact]
	public void RunShutdown_ThrowingCallback_InvokesOnErrorAndContinuesInReverse() {
		var lifecycle = new ModLifecycle();
		var executed = new List<string>();
		var errors = new List<Exception>();
		var boom = new InvalidOperationException("shutdown failed");

		lifecycle.OnShutdown(() => executed.Add("first"));
		lifecycle.OnShutdown(() => throw boom);
		lifecycle.OnShutdown(() => executed.Add("third"));

		lifecycle.RunShutdown(errors.Add);

		Assert.Equal(new[] { "third", "first" }, executed);
		Assert.Single(errors);
		Assert.Same(boom, errors[0]);
	}

	[Fact]
	public void RunCallbacks_ThrowingWithoutOnError_SwallowsExceptionAndContinues() {
		var lifecycle = new ModLifecycle();
		int afterCount = 0;

		lifecycle.OnClearWorld(() => throw new Exception("ignored"));
		lifecycle.OnClearWorld(() => afterCount++);
		lifecycle.OnClearPrefabs(() => throw new Exception("ignored"));
		lifecycle.OnClearPrefabs(() => afterCount++);
		lifecycle.OnShutdown(() => afterCount++);
		lifecycle.OnShutdown(() => throw new Exception("ignored"));

		lifecycle.RunClearWorld();
		lifecycle.RunClearPrefabs();
		lifecycle.RunShutdown();

		Assert.Equal(3, afterCount);
	}

	[Fact]
	public void Clear_RemovesAllRegisteredHooks() {
		var lifecycle = new ModLifecycle();
		int calls = 0;

		lifecycle.OnClearWorld(() => calls++);
		lifecycle.OnClearPrefabs(() => calls++);
		lifecycle.OnShutdown(() => calls++);

		lifecycle.Clear();

		lifecycle.RunClearWorld();
		lifecycle.RunClearPrefabs();
		lifecycle.RunShutdown();

		Assert.Equal(0, calls);
	}

	[Fact]
	public void NullCallbacks_AreIgnored() {
		var lifecycle = new ModLifecycle();
		var errors = new List<Exception>();

		lifecycle.OnClearWorld(null);
		lifecycle.OnClearPrefabs(null);
		lifecycle.OnShutdown(null);

		lifecycle.RunClearWorld(errors.Add);
		lifecycle.RunClearPrefabs(errors.Add);
		lifecycle.RunShutdown(errors.Add);

		Assert.Empty(errors);
	}

	[Fact]
	public void DuplicateCallback_IsRegisteredOnlyOnce() {
		var lifecycle = new ModLifecycle();
		int calls = 0;
		Action cb = () => calls++;

		lifecycle.OnClearWorld(cb);
		lifecycle.OnClearWorld(cb);

		lifecycle.RunClearWorld();

		Assert.Equal(1, calls);
	}

	[Fact]
	public void RunPrefabsLoadedAndAfterLoadDataFiles_InvokeInRegistrationOrder() {
		var lifecycle = new ModLifecycle();
		var order = new List<string>();

		lifecycle.OnPrefabsLoaded(() => order.Add("prefab-1"));
		lifecycle.OnPrefabsLoaded(() => order.Add("prefab-2"));
		lifecycle.OnAfterLoadDataFiles(() => order.Add("data-1"));
		lifecycle.OnAfterLoadDataFiles(() => order.Add("data-2"));

		lifecycle.RunPrefabsLoaded();
		lifecycle.RunAfterLoadDataFiles();

		Assert.Equal(new[] { "prefab-1", "prefab-2", "data-1", "data-2" }, order);
	}

	[Fact]
	public void Clear_RemovesPrefabsLoadedAndAfterLoadDataFilesHooks() {
		var lifecycle = new ModLifecycle();
		int calls = 0;

		lifecycle.OnPrefabsLoaded(() => calls++);
		lifecycle.OnAfterLoadDataFiles(() => calls++);

		lifecycle.Clear();

		lifecycle.RunPrefabsLoaded();
		lifecycle.RunAfterLoadDataFiles();

		Assert.Equal(0, calls);
	}

	[Fact]
	public void RunWorldLoadingAndSaving_InvokeInRegistrationOrderAndClear() {
		var lifecycle = new ModLifecycle();
		var order = new List<string>();

		lifecycle.OnWorldLoading(() => order.Add("load-1"));
		lifecycle.OnWorldLoading(() => order.Add("load-2"));
		lifecycle.OnWorldSaving(() => order.Add("save-1"));
		lifecycle.OnWorldSaving(() => order.Add("save-2"));

		lifecycle.RunWorldLoading();
		lifecycle.RunWorldSaving();

		Assert.Equal(new[] { "load-1", "load-2", "save-1", "save-2" }, order);

		lifecycle.Clear();
		order.Clear();
		lifecycle.RunWorldLoading();
		lifecycle.RunWorldSaving();
		Assert.Empty(order);
	}

	[Fact]
	public void PatchAndClear_UnpatchesCleanlyAndRePatchesWithoutDuplication() {
		var harmony = new HarmonyLib.Harmony();
		var lifecycle = new ModLifecycle();
		int prefabsLoadedCalls = 0;
		lifecycle.OnPrefabsLoaded(() => prefabsLoadedCalls++);

		try {
			lifecycle.Patch(harmony);
			Assert.Equal(9, harmony.Patches.Count);
			Assert.Empty(harmony.Unpatches);

			Assets.Scripts.Objects.Prefab.RaisePrefabsLoaded();
			Assert.Equal(1, prefabsLoadedCalls);

			lifecycle.Clear();
			Assert.Equal(9, harmony.Unpatches.Count);

			// Event should be unsubscribed after Clear().
			Assets.Scripts.Objects.Prefab.RaisePrefabsLoaded();
			Assert.Equal(1, prefabsLoadedCalls);

			// Re-patching should re-apply the 9 hooks cleanly.
			lifecycle.OnPrefabsLoaded(() => prefabsLoadedCalls++);
			lifecycle.Patch(harmony);
			Assert.Equal(18, harmony.Patches.Count);

			Assets.Scripts.Objects.Prefab.RaisePrefabsLoaded();
			Assert.Equal(2, prefabsLoadedCalls);
		} finally {
			lifecycle.Clear();
		}
	}

	[Fact]
	public void Patch_NullHarmony_ThrowsArgumentNullException() {
		var lifecycle = new ModLifecycle();
		Assert.Throws<ArgumentNullException>(() => lifecycle.Patch(null));
	}

	[Fact]
	public void Patch_WhenAllHarmonyPatchesThrow_AllowsCleanRetry() {
		var harmony = new HarmonyLib.Harmony { ThrowOnPatch = new InvalidOperationException("patch failed") };
		var lifecycle = new ModLifecycle();
		var errors = new List<Exception>();

		try {
			lifecycle.Patch(harmony, errors.Add);
			Assert.Equal(9, errors.Count);
			Assert.Empty(harmony.Patches);

			// Once Harmony succeeds, retrying Patch() should apply all 9 hooks cleanly.
			harmony.ThrowOnPatch = null;
			lifecycle.Patch(harmony, errors.Add);
			Assert.Equal(9, harmony.Patches.Count);
		} finally {
			lifecycle.Clear();
		}
	}

	[Fact]
	public void Patch_MultipleLifecycles_UnpatchesOnlyAfterLastClear() {
		var harmony = new HarmonyLib.Harmony();
		var first = new ModLifecycle();
		var second = new ModLifecycle();
		int firstCalls = 0;
		int secondCalls = 0;
		first.OnPrefabsLoaded(() => firstCalls++);
		second.OnPrefabsLoaded(() => secondCalls++);

		try {
			first.Patch(harmony);
			second.Patch(harmony);
			Assert.Equal(9, harmony.Patches.Count);

			Assets.Scripts.Objects.Prefab.RaisePrefabsLoaded();
			Assert.Equal(1, firstCalls);
			Assert.Equal(1, secondCalls);

			first.Clear();
			Assert.Empty(harmony.Unpatches);

			Assets.Scripts.Objects.Prefab.RaisePrefabsLoaded();
			Assert.Equal(1, firstCalls);
			Assert.Equal(2, secondCalls);

			second.Clear();
			Assert.Equal(9, harmony.Unpatches.Count);
		} finally {
			first.Clear();
			second.Clear();
		}
	}

	[Fact]
	public void TrackDisposable_DisposesInReverseOrderOnShutdownWithoutDoubleDispose() {
		var order = new List<string>();
		using var lifecycle = new ModLifecycle();
		lifecycle.OnShutdown(() => order.Add("cb"));
		lifecycle.TrackDisposable(new TrackingDisposable(() => order.Add("d1")));
		lifecycle.TrackDisposable(new TrackingDisposable(() => order.Add("d2")));

		lifecycle.RunShutdown();
		Assert.Equal(new[] { "cb", "d2", "d1" }, order);

		// Calling Dispose() afterwards must not dispose tracked instances a second time.
		lifecycle.Dispose();
		Assert.Equal(3, order.Count);
	}

	private sealed class TrackingDisposable : IDisposable {
		private readonly Action _onDispose;
		public TrackingDisposable(Action onDispose) => _onDispose = onDispose;
		public void Dispose() => _onDispose();
	}
}
