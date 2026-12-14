// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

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
		if (message == null || (!NetworkManager.IsClient && !NetworkManager.IsServer)) {
			return;
		}
		if (NetworkManager.IsServer) {
			message.SendAll(-1);
		} else {
			message.SendToHost();
		}
	}
}
