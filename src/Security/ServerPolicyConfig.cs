// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.IO;
using System.Net;
using Assets.Scripts;
using Assets.Scripts.Networking;
using BepInEx;
using BepInEx.Configuration;

namespace Stationeers.ModKit;

/// <summary>
/// Server policy modes governing remote media streaming and custom URL permissions.
/// </summary>
public enum StreamPolicyMode : byte {
	/// <summary>Feature completely disabled.</summary>
	Disabled = 0,

	/// <summary>Built-in presets only; players cannot add custom URLs.</summary>
	PresetsOnly = 1,

	/// <summary>Only Steam IDs / IP ranges in the whitelist XML may set custom URLs.</summary>
	Whitelist = 2,

	/// <summary>All players except those in the blacklist XML may set custom URLs.</summary>
	Blacklist = 3
}

/// <summary>
/// Reusable BepInEx configuration and server-synced custom-URL policy store with paired
/// <see cref="ClientAccessList"/> XML whitelist/blacklist files and IPv4/IPv6 client IP parsing.
/// </summary>
public sealed class ServerPolicyConfig {
	private readonly string _pluginGuid;
	private readonly string _section;
	private readonly string _modeKey;
	private readonly string _modeDescription;
	private readonly string _allowRemoteKey;
	private readonly string _allowRemoteDescription;
	private readonly string _allowedDomainsDescription;
	private readonly string _blockedDomainsDescription;
	private readonly string _accessListSuffix;

	private ConfigEntry<StreamPolicyMode> _mode;
	private ConfigEntry<bool> _allowRemoteCustomUrls;
	private ConfigEntry<string> _allowedDomains;
	private ConfigEntry<string> _blockedDomains;

	private StreamPolicyMode? _serverMode;
	private string _serverAllowedDomains;
	private string _serverBlockedDomains;

	/// <summary>XML-backed whitelist for <see cref="StreamPolicyMode.Whitelist"/>.</summary>
	public ClientAccessList Whitelist { get; } = new();

	/// <summary>XML-backed blacklist for <see cref="StreamPolicyMode.Blacklist"/>.</summary>
	public ClientAccessList Blacklist { get; } = new();

	/// <summary>Local configured policy mode.</summary>
	public StreamPolicyMode LocalMode => ConfigHelper.Read(_mode, StreamPolicyMode.Blacklist);

	/// <summary>Effective policy mode (server-authoritative on remote clients).</summary>
	public StreamPolicyMode EffectiveMode =>
		IsRemoteClient && _serverMode.HasValue ? _serverMode.Value : LocalMode;

	/// <summary><c>true</c> when the feature is enabled under the active policy.</summary>
	public bool IsFeatureEnabled => EffectiveMode != StreamPolicyMode.Disabled;

	/// <summary><c>true</c> when the local user may add custom URLs.</summary>
	public bool CanLocalUserAddCustomUrls =>
		EffectiveMode != StreamPolicyMode.Disabled && EffectiveMode != StreamPolicyMode.PresetsOnly;

	/// <summary>Client-side privacy toggle controlling whether non-preset URLs from peers are opened.</summary>
	public bool AllowRemoteCustomUrls => ConfigHelper.Read(_allowRemoteCustomUrls, true);

	/// <summary>Effective comma-separated allowed domains filter (empty allows any public domain).</summary>
	public string EffectiveAllowedDomains =>
		IsRemoteClient && _serverAllowedDomains != null ? _serverAllowedDomains : (_allowedDomains?.Value ?? string.Empty);

	/// <summary>Effective comma-separated blocked domains filter.</summary>
	public string EffectiveBlockedDomains =>
		IsRemoteClient && _serverBlockedDomains != null ? _serverBlockedDomains : (_blockedDomains?.Value ?? string.Empty);

	/// <summary>Creates a server policy config descriptor for a streaming subsystem.</summary>
	public ServerPolicyConfig(
		string pluginGuid,
		string section,
		string modeKey,
		string modeDescription,
		string allowRemoteKey,
		string allowRemoteDescription,
		string allowedDomainsDescription,
		string blockedDomainsDescription,
		string accessListSuffix
	) {
		_pluginGuid = pluginGuid;
		_section = section;
		_modeKey = modeKey;
		_modeDescription = modeDescription;
		_allowRemoteKey = allowRemoteKey;
		_allowRemoteDescription = allowRemoteDescription;
		_allowedDomainsDescription = allowedDomainsDescription;
		_blockedDomainsDescription = blockedDomainsDescription;
		_accessListSuffix = accessListSuffix;
	}

	/// <summary>Binds config entries and loads the subsystem's whitelist and blacklist XML files.</summary>
	public void Bind(ConfigFile config, Action<string> onWarning = null) {
		if (config == null) {
			return;
		}

		_mode = config.Bind(_section, _modeKey, StreamPolicyMode.Blacklist, _modeDescription);
		_allowRemoteCustomUrls = config.Bind(_section, _allowRemoteKey, true, _allowRemoteDescription);
		_allowedDomains = config.Bind(_section, "AllowedDomains", string.Empty, _allowedDomainsDescription);
		_blockedDomains = config.Bind(_section, "BlockedDomains", string.Empty, _blockedDomainsDescription);
		LoadAccessListPair(config, _pluginGuid, _accessListSuffix, Whitelist, Blacklist, onWarning);
	}

	/// <summary>Applies the server's active policy on a remote client.</summary>
	public void ApplyServerPolicy(StreamPolicyMode mode, string allowedDomains, string blockedDomains) {
		_serverMode = mode;
		_serverAllowedDomains = allowedDomains ?? string.Empty;
		_serverBlockedDomains = blockedDomains ?? string.Empty;
	}

	/// <summary>Clears remote server overrides on world teardown.</summary>
	public void ClearSessionOverrides() {
		_serverMode = null;
		_serverAllowedDomains = null;
		_serverBlockedDomains = null;
	}

	/// <summary>Evaluates whether <paramref name="connectionId"/> is permitted to set custom URLs on the server.</summary>
	public bool IsConnectionAllowedCustomUrls(long connectionId) {
		StreamPolicyMode mode = LocalMode;
		if (mode == StreamPolicyMode.Disabled || mode == StreamPolicyMode.PresetsOnly) {
			return false;
		}
		if (connectionId <= 0) {
			return true;
		}

		Client client = Client.Find(connectionId);
		if (client == null) {
			return false;
		}
		if (client.IsHost) {
			return true;
		}

		IPAddress ip = TryParseClientIp(client);
		return mode switch {
			StreamPolicyMode.Whitelist => Whitelist.Matches(client.ClientId, ip),
			StreamPolicyMode.Blacklist => !Blacklist.Matches(client.ClientId, ip),
			_ => false
		};
	}

	/// <summary>Clears cached config entry references and loaded access lists on plugin shutdown.</summary>
	public void Reset() {
		ClearSessionOverrides();
		Whitelist.Clear();
		Blacklist.Clear();
		_mode = null;
		_allowRemoteCustomUrls = null;
		_allowedDomains = null;
		_blockedDomains = null;
	}

	/// <summary>Ensures and loads a paired whitelist/blacklist XML set beside <paramref name="config"/>.</summary>
	public static void LoadAccessListPair(
		ConfigFile config,
		string pluginGuid,
		string suffix,
		ClientAccessList whitelist,
		ClientAccessList blacklist,
		Action<string> onWarning = null
	) {
		string configDir = !string.IsNullOrWhiteSpace(config?.ConfigFilePath)
			? Path.GetDirectoryName(config.ConfigFilePath)
			: Paths.ConfigPath;
		if (string.IsNullOrWhiteSpace(configDir)) {
			configDir = Paths.ConfigPath;
		}

		string whitePath = Path.Combine(configDir, $"{pluginGuid}-{suffix}-whitelist.xml");
		string blackPath = Path.Combine(configDir, $"{pluginGuid}-{suffix}-blacklist.xml");
		ClientAccessList.EnsureFileExists(whitePath, onWarning);
		ClientAccessList.EnsureFileExists(blackPath, onWarning);
		whitelist.Load(whitePath, onWarning);
		blacklist.Load(blackPath, onWarning);
	}

	/// <summary>Parses a Stationeers <see cref="Client"/> address string (IPv4 or IPv6, with optional port) into an <see cref="IPAddress"/>.</summary>
	public static IPAddress TryParseClientIp(Client client) {
		if (client == null || string.IsNullOrWhiteSpace(client.address)) {
			return null;
		}

		string raw = client.address.Trim();
		if (raw.StartsWith("[", StringComparison.Ordinal)) {
			int closeBracket = raw.IndexOf(']');
			if (closeBracket > 1) {
				raw = raw.Substring(1, closeBracket - 1);
			}
		} else {
			int colon = raw.LastIndexOf(':');
			if (colon > 0 && raw.IndexOf(':') == colon) {
				raw = raw.Substring(0, colon);
			}
		}
		return IPAddress.TryParse(raw, out IPAddress parsed) ? parsed : null;
	}

	private static bool IsRemoteClient => NetworkManager.IsClient && !NetworkManager.IsServer;
}
