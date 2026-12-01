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
}
