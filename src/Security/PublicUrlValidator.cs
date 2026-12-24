// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Net;
using System.Net.Sockets;

namespace Stationeers.ModKit;

/// <summary>
/// Pure URL safety validation (HTTP/HTTPS only, SSRF private/LAN/loopback/IPv4-mapped-IPv6 blocking,
/// domain allow/denylist filtering) and <c>.m3u</c>/<c>.pls</c> playlist parsing.
/// </summary>
public static class PublicUrlValidator {
	/// <summary>Maximum allowed length for a remote media URL.</summary>
	public const int MaxUrlLength = 512;

	/// <summary>
	/// Validates that <paramref name="rawUrl"/> is a public <c>http://</c> or <c>https://</c> URL
	/// matching optional comma-separated <paramref name="allowedDomains"/> and <paramref name="blockedDomains"/>.
	/// </summary>
	public static bool TryValidateUrl(
		string rawUrl,
		string allowedDomains,
		string blockedDomains,
		out string normalizedUrl,
		out string error
	) {
		normalizedUrl = null;
		error = null;

		if (string.IsNullOrWhiteSpace(rawUrl) || rawUrl.Length > MaxUrlLength) {
			error = "URL is empty or too long.";
			return false;
		}

		string trimmed = rawUrl.Trim();
		if (!Uri.TryCreate(trimmed, UriKind.Absolute, out Uri uri)
			|| (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)) {
			error = "Only http:// and https:// URLs are supported.";
			return false;
		}

		string host = uri.DnsSafeHost;
		if (IsPrivateOrLocalHost(host)) {
			error = "Local or private network URLs are blocked.";
			return false;
		}

		if (!CheckDomainFilters(host, allowedDomains, blockedDomains, out error)) {
			return false;
		}

		normalizedUrl = uri.AbsoluteUri;
		return true;
	}

	/// <summary>Returns <c>true</c> if <paramref name="url"/> points at an <c>.m3u</c> or <c>.pls</c> playlist.</summary>
	public static bool IsPlaylistUrl(string url) {
		if (string.IsNullOrWhiteSpace(url)) {
			return false;
		}
		if (!Uri.TryCreate(url, UriKind.Absolute, out Uri uri)) {
			return false;
		}
		string path = uri.AbsolutePath.ToLowerInvariant();
		return path.EndsWith(".m3u", StringComparison.Ordinal) || path.EndsWith(".pls", StringComparison.Ordinal);
	}

	/// <summary>Extracts the first <c>http://</c> or <c>https://</c> stream URL from an M3U or PLS playlist body.</summary>
	public static string ExtractFirstStreamFromPlaylist(string body) {
		if (string.IsNullOrWhiteSpace(body)) {
			return null;
		}

		string[] lines = body.Replace("\r", string.Empty).Split('\n');
		for (int i = 0; i < lines.Length; i++) {
			string line = lines[i].Trim();
			if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal)) {
				continue;
			}
			if (line.StartsWith("File", StringComparison.OrdinalIgnoreCase)) {
				int eq = line.IndexOf('=');
				if (eq > 0) {
					line = line.Substring(eq + 1).Trim();
				}
			}
			if (line.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
				|| line.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) {
				return line;
			}
		}
		return null;
	}

	/// <summary>Returns <c>true</c> when <paramref name="host"/> is localhost, <c>.local</c>, or a private/loopback/link-local IP.</summary>
	public static bool IsPrivateOrLocalHost(string host) {
		if (string.IsNullOrWhiteSpace(host)) {
			return true;
		}

		string lower = NormaliseHost(host);
		if (lower.Length == 0 || IsLocalHostname(lower)) {
			return true;
		}
		if (!IPAddress.TryParse(lower, out IPAddress ip)) {
			return false;
		}
		if (ip.IsIPv4MappedToIPv6) {
			ip = ip.MapToIPv4();
		}
		if (IPAddress.IsLoopback(ip) || IPAddress.IPv6Any.Equals(ip)) {
			return true;
		}

		byte[] bytes = ip.GetAddressBytes();
		return ip.AddressFamily == AddressFamily.InterNetwork
			? IsPrivateIpv4(bytes)
			: IsPrivateIpv6(ip.AddressFamily, bytes);
	}

	private static string NormaliseHost(string host) {
		string cleaned = host.Trim();
		if (cleaned.Length >= 2 && cleaned[0] == '[' && cleaned[cleaned.Length - 1] == ']') {
			cleaned = cleaned.Substring(1, cleaned.Length - 2);
		}
		return cleaned.TrimEnd('.').ToLowerInvariant();
	}

	private static bool IsLocalHostname(string lower) =>
		lower == "localhost"
		|| lower.EndsWith(".localhost", StringComparison.Ordinal)
		|| lower.EndsWith(".local", StringComparison.Ordinal)
		|| lower.EndsWith(".internal", StringComparison.Ordinal);

	private static bool IsPrivateIpv4(byte[] b) =>
		b.Length == 4 && (IsRfc1918Ipv4(b) || IsSpecialIpv4(b));

	private static bool IsRfc1918Ipv4(byte[] b) =>
		b[0] == 10
		|| (b[0] == 172 && b[1] >= 16 && b[1] <= 31)
		|| (b[0] == 192 && b[1] == 168);

	private static bool IsSpecialIpv4(byte[] b) =>
		b[0] == 0
		|| b[0] == 127
		|| b[0] >= 224
		|| (b[0] == 169 && b[1] == 254)
		|| (b[0] == 100 && b[1] >= 64 && b[1] <= 127);

	private static bool IsPrivateIpv6(AddressFamily family, byte[] b) =>
		family == AddressFamily.InterNetworkV6
		&& b.Length == 16
		&& ((b[0] & 0xFE) == 0xFC
			|| (b[0] == 0xFE && (b[1] & 0x80) == 0x80)
			|| b[0] == 0xFF
			|| IsDeprecatedIpv4CompatibleIpv6(b));

	private static bool IsDeprecatedIpv4CompatibleIpv6(byte[] b) {
		for (int i = 0; i < 12; i++) {
			if (b[i] != 0) {
				return false;
			}
		}
		byte[] embeddedV4 = { b[12], b[13], b[14], b[15] };
		return IsPrivateIpv4(embeddedV4);
	}

	private static bool CheckDomainFilters(string host, string allowedCsv, string blockedCsv, out string error) {
		error = null;
		string lowerHost = NormaliseHost(host);

		if (!string.IsNullOrWhiteSpace(blockedCsv) && MatchesAnyDomain(lowerHost, blockedCsv)) {
			error = "Domain is blocked by server policy.";
			return false;
		}
		if (!string.IsNullOrWhiteSpace(allowedCsv) && !MatchesAnyDomain(lowerHost, allowedCsv)) {
			error = "Domain is not on the server allowlist.";
			return false;
		}
		return true;
	}

	private static bool MatchesAnyDomain(string lowerHost, string csv) {
		string[] entries = csv.Split(',');
		for (int i = 0; i < entries.Length; i++) {
			string rule = NormaliseHost(entries[i]);
			if (rule.Length == 0) {
				continue;
			}
			if (lowerHost == rule || lowerHost.EndsWith("." + rule, StringComparison.Ordinal)) {
				return true;
			}
		}
		return false;
	}
}
