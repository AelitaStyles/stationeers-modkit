// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.Networking;
using LaunchPadBooster.Networking;

namespace Stationeers.ModKit.Networking;

/// <summary>
/// Shared base for <see cref="INetworkMessage"/> types that synchronise a single sanitised
/// <see cref="byte"/> property keyed by a <c>Thing</c>'s <see cref="ReferenceId"/>, relaying
/// changes to other connected peers when processed on the server.
/// </summary>
public abstract class ThingByteSyncMessage : INetworkMessage {
	/// <summary>Reference ID of the target thing.</summary>
	public long ReferenceId { get; set; }

	/// <summary>Raw byte payload written to and read from the network stream.</summary>
	protected abstract byte RawValue { get; set; }

	/// <summary>Writes the target reference ID and byte payload to the network stream.</summary>
	public void Serialize(RocketBinaryWriter writer) {
		writer.WriteInt64(ReferenceId);
		writer.WriteByte(RawValue);
	}

	/// <summary>Reads the target reference ID and byte payload from the network stream.</summary>
	public void Deserialize(RocketBinaryReader reader) {
		ReferenceId = reader.ReadInt64();
		RawValue = reader.ReadByte();
	}

	/// <summary>Applies the sanitised value locally (or queues it if not yet spawned) and relays to other clients when on the server.</summary>
	public void Process(long clientId) {
		byte sanitised = ApplyAndSanitize(ReferenceId, RawValue);
		if (NetworkManager.IsServer) {
			CreateRelayMessage(ReferenceId, sanitised).SendAll(clientId);
		}
	}

	/// <summary>Sanitises <paramref name="rawValue"/>, applies it to <paramref name="referenceId"/>, and returns the sanitised byte for relay.</summary>
	protected abstract byte ApplyAndSanitize(long referenceId, byte rawValue);

	/// <summary>Creates a fresh relay message instance carrying <paramref name="sanitizedValue"/>.</summary>
	protected abstract INetworkMessage CreateRelayMessage(long referenceId, byte sanitizedValue);
}
