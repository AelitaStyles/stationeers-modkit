// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace Stationeers.ModKit.Tests;

public sealed class MainThreadFlushQueueTests {
	[Fact]
	public void Enqueue_DeduplicatesKeysAndUpdatesHasPending() {
		var queue = new MainThreadFlushQueue<long>();
		Assert.False(queue.HasPending);

		queue.Enqueue(10L);
		queue.Enqueue(10L);
		queue.Enqueue(20L);
		queue.Enqueue(10L);
		Assert.True(queue.HasPending);

		var seen = new List<long>();
		int flushed = queue.Flush(1f, seen.Add);

		Assert.Equal(2, flushed);
		Assert.False(queue.HasPending);
		Assert.Equal(2, seen.Count);
		Assert.Contains(10L, seen);
		Assert.Contains(20L, seen);
	}

	[Fact]
	public void Flush_RespectsMinimumIntervalAndDrainsOnceElapsed() {
		var queue = new MainThreadFlushQueue<int>(minIntervalSeconds: 0.5f);
		var seen = new List<int>();

		queue.Enqueue(1);
		Assert.Equal(1, queue.Flush(10.0f, seen.Add));
		Assert.Equal(new[] { 1 }, seen);

		queue.Enqueue(2);
		Assert.Equal(0, queue.Flush(10.2f, seen.Add));
		Assert.True(queue.HasPending);
		Assert.Single(seen);

		Assert.Equal(0, queue.Flush(10.49f, seen.Add));
		Assert.True(queue.HasPending);

		Assert.Equal(1, queue.Flush(10.5f, seen.Add));
		Assert.False(queue.HasPending);
		Assert.Equal(new[] { 1, 2 }, seen);
	}

	[Fact]
	public void FlushAll_BypassesThrottleInterval() {
		var queue = new MainThreadFlushQueue<int>(minIntervalSeconds: 5.0f);
		var seen = new List<int>();

		queue.Enqueue(1);
		Assert.Equal(1, queue.Flush(1.0f, seen.Add));

		queue.Enqueue(2);
		queue.Enqueue(3);
		Assert.Equal(0, queue.Flush(2.0f, seen.Add));

		int flushed = queue.FlushAll(seen.Add);
		Assert.Equal(2, flushed);
		Assert.False(queue.HasPending);
		Assert.Contains(2, seen);
		Assert.Contains(3, seen);
	}

	[Fact]
	public void Clear_DropsPendingKeysAndResetsThrottle() {
		var queue = new MainThreadFlushQueue<string>(minIntervalSeconds: 10.0f);
		var seen = new List<string>();

		queue.Enqueue("a");
		Assert.Equal(1, queue.Flush(5.0f, seen.Add));

		queue.Enqueue("b");
		Assert.True(queue.HasPending);

		queue.Clear();
		Assert.False(queue.HasPending);
		Assert.Equal(0, queue.FlushAll(seen.Add));

		// Throttle was reset by Clear, so a new flush at t = 6.0f succeeds immediately.
		queue.Enqueue("c");
		Assert.Equal(1, queue.Flush(6.0f, seen.Add));
		Assert.Equal(new[] { "a", "c" }, seen);
	}

	[Fact]
	public void Enqueue_NullReferenceKeyAndNullHandler_FailSoftly() {
		var queue = new MainThreadFlushQueue<string>();
		queue.Enqueue(null);
		Assert.False(queue.HasPending);

		queue.Enqueue("item");
		Assert.Equal(0, queue.Flush(1f, null));
		Assert.Equal(0, queue.FlushAll(null));
		Assert.True(queue.HasPending);
	}

	[Fact]
	public void Enqueue_ConcurrentProducers_DeduplicateSafely() {
		var queue = new MainThreadFlushQueue<int>();
		const int keyCount = 200;

		Parallel.For(0, 8, _ => {
			for (int i = 0; i < keyCount; i++) {
				queue.Enqueue(i);
			}
		});

		var seen = new HashSet<int>();
		int flushed = queue.FlushAll(k => seen.Add(k));

		Assert.Equal(keyCount, flushed);
		Assert.Equal(keyCount, seen.Count);
		Assert.False(queue.HasPending);
	}

	[Fact]
	public void MainThreadFlushQueue_HandlesReentrantClearAndFlushSafely() {
		var queue = new MainThreadFlushQueue<int>();
		queue.Enqueue(1);
		queue.Enqueue(2);
		queue.Enqueue(3);

		var seen = new List<int>();
		int count = queue.FlushAll(key => {
			seen.Add(key);
			if (seen.Count == 1) {
				queue.Clear();
			}
		});

		Assert.Equal(3, count);
		Assert.Equal(3, seen.Count);
	}

	[Fact]
	public void MainThreadFlushQueue_ReentrantClearResetsThrottleState() {
		var queue = new MainThreadFlushQueue<int>(minIntervalSeconds: 10f);
		queue.Enqueue(1);

		int first = queue.Flush(100f, _ => queue.Clear());
		Assert.Equal(1, first);

		queue.Enqueue(2);
		int second = queue.Flush(101f, _ => { });
		Assert.Equal(1, second);
	}
}
