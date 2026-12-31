// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Threading;

namespace Stationeers.ModKit;

/// <summary>
/// Thread-safe session generation guard for async tasks and multiplayer RPC responses, ensuring
/// stale callbacks from a previous world or disconnected session are silently ignored after <see cref="Invalidate"/>.
/// </summary>
public sealed class RpcSessionScope {
	private int _generation;

	/// <summary>Current monotonic session generation token.</summary>
	public int CurrentGeneration => Volatile.Read(ref _generation);

	/// <summary>Advances the session generation, invalidating all tokens captured before this call.</summary>
	public int Invalidate() => Interlocked.Increment(ref _generation);

	/// <summary>Returns <c>true</c> if <paramref name="generation"/> still matches <see cref="CurrentGeneration"/>.</summary>
	public bool IsCurrent(int generation) => Volatile.Read(ref _generation) == generation;

	/// <summary>Invokes <paramref name="action"/> only when <paramref name="generation"/> is still current.</summary>
	public bool RunIfCurrent(int generation, Action action) {
		if (!IsCurrent(generation) || action == null) {
			return false;
		}
		action();
		return true;
	}

	/// <summary>Invokes <paramref name="action"/> with <paramref name="arg"/> only when <paramref name="generation"/> is still current.</summary>
	public bool RunIfCurrent<T>(int generation, T arg, Action<T> action) {
		if (!IsCurrent(generation) || action == null) {
			return false;
		}
		action(arg);
		return true;
	}
}
