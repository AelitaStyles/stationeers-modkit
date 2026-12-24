// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.Networking;
using LaunchPadBooster.Networking;

namespace Stationeers.ModKit.Networking;

/// <summary>
/// Shared base for server-to-client stream policy messages carrying <see cref="StreamPolicyMode"/>
/// and comma-separated domain allowlist/denylist strings.
/// </summary>
public abstract class StreamPolicyMessageBase : INetworkMessage {
	/// <summary>Active server <see cref="StreamPolicyMode"/> byte.</summary>
	public byte Mode { get; set; }

	/// <summary>Comma-separated domain allowlist.</summary>
	public string AllowedDomains { get; set; } = string.Empty;

	/// <summary>Comma-separated domain denylist.</summary>
	public string BlockedDomains { get; set; } = string.Empty;

	/// <summary>Initialises an empty message for LaunchPadBooster deserialisation.</summary>
	protected StreamPolicyMessageBase() { }

	/// <summary>Initialises a server policy message.</summary>
	protected StreamPolicyMessageBase(StreamPolicyMode mode, string allowedDomains, string blockedDomains) {
		Mode = (byte)mode;
		AllowedDomains = allowedDomains ?? string.Empty;
		BlockedDomains = blockedDomains ?? string.Empty;
	}

	/// <summary>Writes policy mode and domain filters.</summary>
	public void Serialize(RocketBinaryWriter writer) {
		writer.WriteByte(Mode);
		writer.WriteString(AllowedDomains ?? string.Empty);
		writer.WriteString(BlockedDomains ?? string.Empty);
	}

	/// <summary>Reads policy mode and domain filters.</summary>
	public void Deserialize(RocketBinaryReader reader) {
		Mode = reader.ReadByte();
		AllowedDomains = reader.ReadString() ?? string.Empty;
		BlockedDomains = reader.ReadString() ?? string.Empty;
	}

	/// <summary>Applies the host's active policy on remote clients, failing closed on invalid bytes.</summary>
	public void Process(long clientId) {
		if (NetworkManager.IsServer) {
			return;
		}
		StreamPolicyMode sanitised = Mode <= (byte)StreamPolicyMode.Blacklist
			? (StreamPolicyMode)Mode
			: StreamPolicyMode.Disabled;
		ApplyServerPolicy(sanitised, AllowedDomains, BlockedDomains);
	}

	/// <summary>Stores the sanitised server policy in the subsystem's config store.</summary>
	protected abstract void ApplyServerPolicy(StreamPolicyMode mode, string allowedDomains, string blockedDomains);
}
