// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using LaunchPadBooster.Networking;

namespace Stationeers.ModKit.Networking;

/// <summary>
/// <see cref="IVersionValidator"/> implementation that accepts multiplayer peers whose Major.Minor version
/// matches the local mod version, allowing patch releases to interoperate cleanly.
/// </summary>
public sealed class MajorMinorVersionValidator : IVersionValidator {
	private static readonly char[] VersionSuffixSeparators = { '-', '+' };

	private readonly string _localVersion;
	private readonly bool _localHasMajorMinor;
	private readonly int _localMajor;
	private readonly int _localMinor;

	/// <summary>
	/// Initialises a validator comparing remote peer versions against <paramref name="localVersion"/>.
	/// </summary>
	public MajorMinorVersionValidator(string localVersion) {
		_localVersion = localVersion ?? string.Empty;
		_localHasMajorMinor = TryParseMajorMinor(_localVersion, out _localMajor, out _localMinor);
	}

	/// <summary>
	/// Returns <c>true</c> when <paramref name="remoteVersion"/> matches the local Major.Minor version,
	/// falling back to exact ordinal comparison if either version string cannot be parsed.
	/// </summary>
	public bool ValidateVersion(string remoteVersion) {
		if (_localHasMajorMinor && TryParseMajorMinor(remoteVersion, out int remoteMajor, out int remoteMinor)) {
			return _localMajor == remoteMajor && _localMinor == remoteMinor;
		}
		return string.Equals(_localVersion, remoteVersion, StringComparison.Ordinal);
	}

	/// <summary>
	/// Parses the major and minor numeric components from a semantic version string,
	/// ignoring any pre-release (<c>-</c>) or build metadata (<c>+</c>) suffix.
	/// </summary>
	public static bool TryParseMajorMinor(string versionString, out int major, out int minor) {
		major = 0;
		minor = 0;
		if (string.IsNullOrWhiteSpace(versionString)) {
			return false;
		}

		int cut = versionString.IndexOfAny(VersionSuffixSeparators);
		string core = cut >= 0 ? versionString.Substring(0, cut) : versionString;
		if (!Version.TryParse(core, out Version parsed)) {
			return false;
		}

		major = parsed.Major;
		minor = parsed.Minor;
		return true;
	}
}
