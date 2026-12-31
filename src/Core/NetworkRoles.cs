// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.Networking;

namespace Stationeers.ModKit;

/// <summary>
/// Canonical multiplayer role checks for host, dedicated server, and remote client guards.
/// </summary>
public static class NetworkRoles {
	/// <summary><c>true</c> when running as a remote multiplayer client connected to another host.</summary>
	public static bool IsRemoteClient => NetworkManager.IsClient && !NetworkManager.IsServer;

	/// <summary><c>true</c> when running authoritatively (single-player, listen-server host, or dedicated server).</summary>
	public static bool IsAuthoritative => NetworkManager.IsServer || !NetworkManager.IsClient;
}
