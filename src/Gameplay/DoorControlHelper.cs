// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.GridSystem;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Structures;

namespace Stationeers.ModKit;

/// <summary>
/// Server-authoritative idempotent <see cref="Door"/> open and lock helpers for custom
/// airlock and checkpoint controllers.
/// </summary>
public static class DoorControlHelper {
	/// <summary>
	/// Synchronises <paramref name="door"/>'s open and lock states on the simulation host,
	/// issuing <see cref="OnServer.Interact"/> only when a state actually differs.
	/// </summary>
	public static void SetDoorState(Door door, bool open, bool locked) {
		if (!GameManager.RunSimulation || !door.IsAlive()) {
			return;
		}
		if (door.InteractOpen != null && door.IsOpen != open) {
			OnServer.Interact(door.InteractOpen, open ? 1 : 0);
		}
		if (door.InteractLock != null && door.IsLocked != locked) {
			OnServer.Interact(door.InteractLock, locked ? 1 : 0);
		}
	}

	/// <summary>
	/// Unlocks a <see cref="Door"/> by reference ID on the simulation host while a world is running.
	/// Safe to call from <c>OnDisable</c> or <c>OnDestroy</c> teardown paths.
	/// </summary>
	public static void UnlockDoorById(long doorId) {
		if (!GameManager.RunSimulation || GameManager.GameState != GameState.Running || doorId <= 0L) {
			return;
		}
		if (ThingLifetime.TryFindAlive(doorId, out Door door) && door.InteractLock != null && door.IsLocked) {
			OnServer.Interact(door.InteractLock, 0);
		}
	}
}
