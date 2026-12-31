// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Stationeers.ModKit;

/// <summary>
/// Monotonic <see cref="Stopwatch"/>-backed per-key cooldown rate limiter with automatic stale-entry pruning.
/// </summary>
public sealed class CooldownRateLimiter<TKey> {
	private readonly Dictionary<TKey, long> _lastTicks;
	private readonly long _minIntervalTicks;
	private readonly long _staleEntryTicks;
	private readonly int _pruneThreshold;

	/// <summary>Minimum elapsed <see cref="Stopwatch"/> ticks required between accepted events for the same key.</summary>
	public long MinIntervalTicks => _minIntervalTicks;

	/// <summary>Age threshold in <see cref="Stopwatch"/> ticks after which idle entries are pruned.</summary>
	public long StaleEntryTicks => _staleEntryTicks;

	/// <summary>Entry count at which stale pruning triggers.</summary>
	public int PruneThreshold => _pruneThreshold;

	/// <summary>Current number of tracked keys held in memory.</summary>
	public int TrackedCount => _lastTicks.Count;

	/// <summary>Creates a cooldown rate limiter using seconds converted to monotonic <see cref="Stopwatch"/> ticks.</summary>
	public CooldownRateLimiter(
		double minIntervalSeconds,
		double staleEntrySeconds = 60.0,
		int pruneThreshold = 64,
		IEqualityComparer<TKey> comparer = null
	) {
		_minIntervalTicks = Math.Max(0L, (long)(minIntervalSeconds * Stopwatch.Frequency));
		_staleEntryTicks = Math.Max(_minIntervalTicks, (long)(staleEntrySeconds * Stopwatch.Frequency));
		_pruneThreshold = Math.Max(1, pruneThreshold);
		_lastTicks = new Dictionary<TKey, long>(comparer);
	}

	/// <summary>Attempts to accept an event for <paramref name="key"/> at the current monotonic timestamp.</summary>
	public bool TryAcquire(TKey key) => TryAcquire(key, Stopwatch.GetTimestamp());

	/// <summary>
	/// Returns <c>true</c> and records <paramref name="nowTicks"/> when <paramref name="key"/> has exceeded
	/// <see cref="MinIntervalTicks"/> since its previous accepted event.
	/// </summary>
	public bool TryAcquire(TKey key, long nowTicks) {
		if (_lastTicks.Count >= _pruneThreshold) {
			PruneStale(nowTicks);
		}
		if (_lastTicks.TryGetValue(key, out long lastTicks)) {
			long elapsed = nowTicks - lastTicks;
			if (elapsed >= 0L && elapsed < _minIntervalTicks) {
				return false;
			}
		}
		_lastTicks[key] = nowTicks;
		return true;
	}

	/// <summary>Clears all tracked timestamps (call on world teardown).</summary>
	public void Clear() => _lastTicks.Clear();

	private void PruneStale(long nowTicks) {
		List<TKey> stale = null;
		foreach (KeyValuePair<TKey, long> pair in _lastTicks) {
			long age = nowTicks - pair.Value;
			if (age > _staleEntryTicks || age < 0L) {
				stale ??= new List<TKey>();
				stale.Add(pair.Key);
			}
		}
		if (stale == null) {
			return;
		}
		for (int i = 0; i < stale.Count; i++) {
			_lastTicks.Remove(stale[i]);
		}
	}
}

/// <summary>
/// Monotonic <see cref="Stopwatch"/>-backed per-key sliding-window rate limiter allowing up to
/// <see cref="MaxEventsPerWindow"/> events within <see cref="WindowTicks"/>, with stale-entry pruning.
/// </summary>
public sealed class SlidingWindowRateLimiter<TKey> {
	private readonly Dictionary<TKey, Queue<long>> _windows;
	private readonly int _maxEvents;
	private readonly long _windowTicks;
	private readonly int _pruneThreshold;

	/// <summary>Maximum number of accepted events per key inside one sliding window.</summary>
	public int MaxEventsPerWindow => _maxEvents;

	/// <summary>Duration of the sliding window in <see cref="Stopwatch"/> ticks.</summary>
	public long WindowTicks => _windowTicks;

	/// <summary>Current number of tracked keys held in memory.</summary>
	public int TrackedCount => _windows.Count;

	/// <summary>Creates a sliding-window rate limiter.</summary>
	public SlidingWindowRateLimiter(
		int maxEventsPerWindow,
		double windowSeconds,
		int pruneThreshold = 64,
		IEqualityComparer<TKey> comparer = null
	) {
		_maxEvents = Math.Max(1, maxEventsPerWindow);
		_windowTicks = Math.Max(1L, (long)(windowSeconds * Stopwatch.Frequency));
		_pruneThreshold = Math.Max(1, pruneThreshold);
		_windows = new Dictionary<TKey, Queue<long>>(comparer);
	}

	/// <summary>Attempts to accept an event for <paramref name="key"/> at the current monotonic timestamp.</summary>
	public bool TryAcquire(TKey key) => TryAcquire(key, Stopwatch.GetTimestamp());

	/// <summary>
	/// Returns <c>true</c> and records <paramref name="nowTicks"/> when <paramref name="key"/> has fewer
	/// than <see cref="MaxEventsPerWindow"/> events within the trailing <see cref="WindowTicks"/>.
	/// </summary>
	public bool TryAcquire(TKey key, long nowTicks) {
		if (_windows.Count >= _pruneThreshold) {
			PruneStale(nowTicks);
		}
		if (!_windows.TryGetValue(key, out Queue<long> timestamps)) {
			timestamps = new Queue<long>(_maxEvents);
			_windows[key] = timestamps;
		}
		TrimQueue(timestamps, nowTicks);
		if (timestamps.Count >= _maxEvents) {
			return false;
		}
		timestamps.Enqueue(nowTicks);
		return true;
	}

	/// <summary>Clears all tracked windows (call on world teardown).</summary>
	public void Clear() => _windows.Clear();

	private void TrimQueue(Queue<long> queue, long nowTicks) {
		while (queue.Count > 0) {
			long age = nowTicks - queue.Peek();
			if (age >= _windowTicks || age < 0L) {
				queue.Dequeue();
			} else {
				break;
			}
		}
	}

	private void PruneStale(long nowTicks) {
		List<TKey> empty = null;
		foreach (KeyValuePair<TKey, Queue<long>> pair in _windows) {
			TrimQueue(pair.Value, nowTicks);
			if (pair.Value.Count == 0) {
				empty ??= new List<TKey>();
				empty.Add(pair.Key);
			}
		}
		if (empty == null) {
			return;
		}
		for (int i = 0; i < empty.Count; i++) {
			_windows.Remove(empty[i]);
		}
	}
}
