// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.Networking;
using Assets.Scripts.Objects;
using LaunchPadBooster.Networking;
using UnityEngine;

namespace Stationeers.ModKit.Networking;

/// <summary>
/// Shared base for state-sync messages targeting a <see cref="Component"/> on a <see cref="Thing"/>
/// identified by <see cref="ReferenceId"/> and carrying a bounded string <see cref="Payload"/>.
/// </summary>
public abstract class BoardPayloadMessageBase<TComponent> : INetworkMessage where TComponent : Component {
	private bool _rejected;
	private int _rejectedLength;

	/// <summary>Reference ID of the target thing.</summary>
	public long ReferenceId { get; set; }

	/// <summary>Serialised state payload string.</summary>
	public string Payload { get; set; } = string.Empty;

	/// <summary>Maximum permitted payload string length accepted during deserialisation.</summary>
	protected abstract int MaxPayloadLength { get; }

	/// <summary>Returns <c>true</c> when this feature is enabled under server policy.</summary>
	protected abstract bool IsFeatureEnabled { get; }

	/// <summary>Initialises an empty message for LaunchPadBooster deserialisation.</summary>
	protected BoardPayloadMessageBase() { }

	/// <summary>Initialises a payload sync message for <paramref name="referenceId"/>.</summary>
	protected BoardPayloadMessageBase(long referenceId, string payload) {
		ReferenceId = referenceId;
		Payload = payload ?? string.Empty;
	}

	/// <summary>Writes the target reference ID and state payload.</summary>
	public void Serialize(RocketBinaryWriter writer) {
		writer.WriteInt64(ReferenceId);
		writer.WriteString(Payload ?? string.Empty);
	}

	/// <summary>Reads the target reference ID and bounded state payload.</summary>
	public void Deserialize(RocketBinaryReader reader) {
		ReferenceId = reader.ReadInt64();
		string raw = reader.ReadString() ?? string.Empty;
		if (raw.Length > MaxPayloadLength) {
			_rejected = true;
			_rejectedLength = raw.Length;
			Payload = string.Empty;
			return;
		}
		_rejected = false;
		_rejectedLength = 0;
		Payload = raw;
	}

	/// <summary>Resolves the target component and applies the payload (enforcing server feature gating).</summary>
	public void Process(long clientId) {
		if (_rejected) {
			OnRejected(clientId, _rejectedLength);
			return;
		}
		if (!IsFeatureEnabled && NetworkManager.IsServer) {
			return;
		}
		if (ThingLifetime.TryFindAlive(ReferenceId, out Thing thing)
			&& thing.TryGetComponent(out TComponent component)) {
			ApplyToBoard(component, Payload, clientId);
		}
	}

	/// <summary>Optional hook invoked when an oversized payload is rejected during deserialisation.</summary>
	protected virtual void OnRejected(long clientId, int payloadLength) { }

	/// <summary>Applies <paramref name="payload"/> to the resolved <paramref name="component"/>.</summary>
	protected abstract void ApplyToBoard(TComponent component, string payload, long clientId);
}
