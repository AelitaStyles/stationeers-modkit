// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Networking;
using LaunchPadBooster.Networking;

namespace Stationeers.ModKit.Networking;

/// <summary>
/// Convenience dispatch helpers for <see cref="INetworkMessage"/> types registered with
/// <see cref="LaunchPadBooster"/>.
/// </summary>
public static class NetworkMessageExtensions {
	/// <summary>
	/// Sends <paramref name="message"/> to all clients when running on the server, or to the
	/// host when running as a client. Does nothing in singleplayer.
	/// </summary>
	public static void SendToPeers(this INetworkMessage message) {
		message.SendToPeersExcept(-1);
	}

	/// <summary>
	/// Sends <paramref name="message"/> to all clients except <paramref name="exceptClientId"/>
	/// when running on the server, or to the host when running as a client. Does nothing in singleplayer.
	/// </summary>
	public static void SendToPeersExcept(this INetworkMessage message, long exceptClientId) {
		if (message == null || (!NetworkManager.IsClient && !NetworkManager.IsServer)) {
			return;
		}
		if (NetworkManager.IsServer) {
			message.SendAll(exceptClientId);
		} else {
			message.SendToHost();
		}
	}

	/// <summary>
	/// Sends <paramref name="message"/> from the server to all connected clients (optionally excluding
	/// <paramref name="exceptClientId"/>). Does nothing on multiplayer clients or in singleplayer.
	/// </summary>
	public static void BroadcastToClients(this INetworkMessage message, long exceptClientId = -1) {
		if (message != null && NetworkManager.IsServer) {
			message.SendAll(exceptClientId);
		}
	}

	/// <summary>
	/// Resolves <paramref name="clientId"/> and sends <paramref name="message"/> directly to that client
	/// when running on the server. Returns <c>false</c> if the client is not found.
	/// </summary>
	public static bool SendToClientId(this INetworkMessage message, long clientId) {
		if (message == null || !NetworkManager.IsServer) {
			return false;
		}
		Client target = Client.Find(clientId);
		if (target == null) {
			return false;
		}
		message.SendToClient(target);
		return true;
	}
}
