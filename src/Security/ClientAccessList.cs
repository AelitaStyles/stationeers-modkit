// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Xml.Serialization;

namespace Stationeers.ModKit;

/// <summary>
/// XML-backed allow/deny list matching Steam 64-bit IDs, exact IP addresses, and IPv4/IPv6 CIDR blocks.
/// </summary>
public sealed class ClientAccessList {
	private static readonly XmlSerializer Serializer = new(typeof(ClientAccessListXml));
	private readonly HashSet<ulong> _steamIds = new();
	private readonly List<string> _ipRules = new();

	/// <summary>Current Steam ID entries.</summary>
	public IReadOnlyCollection<ulong> SteamIds => _steamIds;

	/// <summary>Current IP / CIDR string entries.</summary>
	public IReadOnlyList<string> IpRules => _ipRules;

	/// <summary>Returns <c>true</c> when <paramref name="steamId"/> or <paramref name="ip"/> matches any entry.</summary>
	public bool Matches(ulong steamId, IPAddress ip) {
		if (steamId != 0 && _steamIds.Contains(steamId)) {
			return true;
		}
		if (ip == null) {
			return false;
		}

		IPAddress normalised = NormaliseIp(ip);
		for (int i = 0; i < _ipRules.Count; i++) {
			if (MatchesIpRule(_ipRules[i], normalised)) {
				return true;
			}
		}
		return false;
	}

	/// <summary>Adds a Steam ID or IP/CIDR rule; returns <c>true</c> if valid and newly added.</summary>
	public bool AddEntry(string raw) {
		if (string.IsNullOrWhiteSpace(raw)) {
			return false;
		}
		string trimmed = raw.Trim();
		if (ulong.TryParse(trimmed, NumberStyles.Integer, CultureInfo.InvariantCulture, out ulong steamId) && steamId > 0) {
			return _steamIds.Add(steamId);
		}
		if (TryParseIpRule(trimmed, out _, out _) && !_ipRules.Contains(trimmed)) {
			_ipRules.Add(trimmed);
			return true;
		}
		return false;
	}

	/// <summary>Clears all entries in memory.</summary>
	public void Clear() {
		_steamIds.Clear();
		_ipRules.Clear();
	}

	/// <summary>Loads entries from an XML file if present; reports parse errors via <paramref name="onWarning"/>.</summary>
	public void Load(string filePath, Action<string> onWarning = null) {
		Clear();
		if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath)) {
			return;
		}
		try {
			using FileStream fs = File.OpenRead(filePath);
			if (Serializer.Deserialize(fs) is ClientAccessListXml doc) {
				ApplyXmlDoc(doc);
			}
		} catch (Exception ex) {
			onWarning?.Invoke($"Failed to load access list '{filePath}': {ex.Message}");
		}
	}

	/// <summary>Creates an empty template XML file on disk if missing so server admins can edit it.</summary>
	public static void EnsureFileExists(string filePath, Action<string> onWarning = null) {
		if (string.IsNullOrWhiteSpace(filePath) || File.Exists(filePath)) {
			return;
		}
		try {
			string dir = Path.GetDirectoryName(filePath);
			if (!string.IsNullOrEmpty(dir)) {
				Directory.CreateDirectory(dir);
			}
			using FileStream fs = File.Create(filePath);
			Serializer.Serialize(fs, new ClientAccessListXml());
		} catch (Exception ex) {
			onWarning?.Invoke($"Failed to create access list '{filePath}': {ex.Message}");
		}
	}

	private void ApplyXmlDoc(ClientAccessListXml doc) {
		if (doc.SteamIds != null) {
			for (int i = 0; i < doc.SteamIds.Count; i++) {
				if (doc.SteamIds[i] > 0) {
					_steamIds.Add(doc.SteamIds[i]);
				}
			}
		}
		if (doc.IpRanges != null) {
			for (int i = 0; i < doc.IpRanges.Count; i++) {
				AddEntry(doc.IpRanges[i]);
			}
		}
	}

	private static bool TryParseIpRule(string rule, out IPAddress network, out int prefixLength) {
		int slash = rule.IndexOf('/');
		if (slash >= 0) {
			return TryParseCidrRule(rule, slash, out network, out prefixLength);
		}
		if (!IPAddress.TryParse(rule, out IPAddress exact)) {
			network = null;
			prefixLength = -1;
			return false;
		}
		network = NormaliseIp(exact);
		prefixLength = network.AddressFamily == AddressFamily.InterNetwork ? 32 : 128;
		return true;
	}

	private static bool TryParseCidrRule(string rule, int slash, out IPAddress network, out int prefixLength) {
		network = null;
		prefixLength = -1;
		string addrPart = rule.Substring(0, slash);
		string prefixPart = rule.Substring(slash + 1);
		if (!IPAddress.TryParse(addrPart, out IPAddress rawNet)
			|| !int.TryParse(prefixPart, NumberStyles.Integer, CultureInfo.InvariantCulture, out int bits)) {
			return false;
		}

		int rawMaxBits = rawNet.AddressFamily == AddressFamily.InterNetwork ? 32 : 128;
		if (bits < 0 || bits > rawMaxBits) {
			return false;
		}

		if (rawNet.IsIPv4MappedToIPv6 && bits >= 96) {
			network = rawNet.MapToIPv4();
			prefixLength = bits - 96;
			return true;
		}

		network = rawNet;
		prefixLength = bits;
		return true;
	}

	private static IPAddress NormaliseIp(IPAddress ip) =>
		ip != null && ip.IsIPv4MappedToIPv6 ? ip.MapToIPv4() : ip;

	private static bool MatchesIpRule(string rule, IPAddress candidate) {
		if (!TryParseIpRule(rule, out IPAddress network, out int prefixLength)
			|| network.AddressFamily != candidate.AddressFamily) {
			return false;
		}
		return MatchesPrefixBytes(network.GetAddressBytes(), candidate.GetAddressBytes(), prefixLength);
	}

	private static bool MatchesPrefixBytes(byte[] netBytes, byte[] candBytes, int prefixLength) {
		if (prefixLength < 0 || prefixLength > netBytes.Length * 8) {
			return false;
		}
		int fullBytes = prefixLength / 8;
		int remBits = prefixLength % 8;
		for (int i = 0; i < fullBytes; i++) {
			if (netBytes[i] != candBytes[i]) {
				return false;
			}
		}
		if (remBits == 0) {
			return true;
		}
		int mask = 0xFF << (8 - remBits);
		return (netBytes[fullBytes] & mask) == (candBytes[fullBytes] & mask);
	}
}

/// <summary>XML serialisation envelope for <see cref="ClientAccessList"/>.</summary>
[XmlRoot("ClientAccessList")]
public sealed class ClientAccessListXml {
	/// <summary>Steam 64-bit IDs.</summary>
	[XmlArray("SteamIds")]
	[XmlArrayItem("Id")]
	public List<ulong> SteamIds { get; set; } = new();

	/// <summary>IPv4/IPv6 addresses or CIDR blocks.</summary>
	[XmlArray("IpRanges")]
	[XmlArrayItem("Range")]
	public List<string> IpRanges { get; set; } = new();
}
