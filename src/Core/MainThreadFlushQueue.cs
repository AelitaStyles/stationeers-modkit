// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace Stationeers.ModKit;

/// <summary>
/// Thread-safe, deduplicated queue for marshalling off-thread simulation or IC10 updates onto the
/// Unity main thread for multiplayer broadcasts or visual refreshes, with optional flush throttling.
/// </summary>
/// <typeparam name="TKey">Identifier type used to deduplicate pending updates.</typeparam>
public sealed class MainThreadFlushQueue<TKey> {
	private readonly ConcurrentDictionary<TKey, byte> _pending = new();
	private readonly List<TKey> _drainBuffer = new();
	private readonly float _minIntervalSeconds;
	private bool _hasFlushed;
	private float _lastFlushTime;
	private int _clearGeneration;

	/// <summary>
	/// Initialises a new queue with an optional minimum interval between throttled <see cref="Flush"/> calls.
	/// </summary>
	/// <param name="minIntervalSeconds">
	/// Minimum elapsed seconds between successive <see cref="Flush"/> drains. Values less than or equal
	/// to zero, <see cref="float.NaN"/>, or infinity disable throttling.
	/// </param>
	public MainThreadFlushQueue(float minIntervalSeconds = 0f) {
		_minIntervalSeconds = minIntervalSeconds > 0f && !float.IsInfinity(minIntervalSeconds)
			? minIntervalSeconds
			: 0f;
	}

	/// <summary>
	/// Returns <c>true</c> when at least one key is waiting to be flushed.
	/// </summary>
	public bool HasPending => !_pending.IsEmpty;

	/// <summary>
	/// Marks <paramref name="key"/> as pending flush. Safe to call from any thread; duplicate keys
	/// are coalesced until flushed.
	/// </summary>
	public void Enqueue(TKey key) {
		if (!typeof(TKey).IsValueType && ReferenceEquals(key, null)) {
			return;
		}
		_pending.TryAdd(key, 0);
	}

	/// <summary>
	/// Drains all pending keys and invokes <paramref name="handler"/> for each on the calling thread,
	/// respecting the configured minimum flush interval relative to <paramref name="currentTime"/>.
	/// </summary>
	/// <returns>The number of unique keys flushed during this call.</returns>
	public int Flush(float currentTime, Action<TKey> handler) {
		if (handler == null || _pending.IsEmpty) {
			return 0;
		}
		if (IsThrottled(currentTime)) {
			return 0;
		}
		int generationBefore = _clearGeneration;
		int flushed = Drain(handler);
		if (flushed > 0 && _clearGeneration == generationBefore) {
			_lastFlushTime = currentTime;
			_hasFlushed = true;
		}
		return flushed;
	}

	/// <summary>
	/// Immediately drains all pending keys and invokes <paramref name="handler"/> for each, bypassing
	/// any configured minimum flush interval.
	/// </summary>
	/// <returns>The number of unique keys flushed during this call.</returns>
	public int FlushAll(Action<TKey> handler) {
		return Drain(handler);
	}

	/// <summary>
	/// Discards all pending keys and resets the flush throttle state.
	/// </summary>
	public void Clear() {
		_clearGeneration++;
		_pending.Clear();
		_drainBuffer.Clear();
		_hasFlushed = false;
		_lastFlushTime = 0f;
	}

	private bool IsThrottled(float currentTime) {
		if (_minIntervalSeconds <= 0f || !_hasFlushed) {
			return false;
		}
		return currentTime >= _lastFlushTime && currentTime - _lastFlushTime < _minIntervalSeconds;
	}

	private int Drain(Action<TKey> handler) {
		if (handler == null || _pending.IsEmpty) {
			return 0;
		}
		_drainBuffer.Clear();
		using (IEnumerator<KeyValuePair<TKey, byte>> enumerator = _pending.GetEnumerator()) {
			while (enumerator.MoveNext()) {
				TKey key = enumerator.Current.Key;
				if (_pending.TryRemove(key, out _)) {
					_drainBuffer.Add(key);
				}
			}
		}
		int count = _drainBuffer.Count;
		if (count == 0) {
			return 0;
		}
		// Copy to a local snapshot so re-entrant Clear() or Flush() calls inside handler cannot corrupt iteration.
		TKey[] snapshot = _drainBuffer.ToArray();
		_drainBuffer.Clear();
		for (int i = 0; i < snapshot.Length; i++) {
			handler(snapshot[i]);
		}
		return count;
	}
}
