// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Stationeers.ModKit.Networking;
using Xunit;

namespace Stationeers.ModKit.Tests;

public sealed class MajorMinorVersionValidatorTests {
	[Theory]
	[InlineData("1.2.3", "1.2.3")]
	[InlineData("0.1.0", "0.1.0")]
	[InlineData("2.0", "2.0")]
	public void ValidateVersion_ExactMatch_ReturnsTrue(string local, string remote) {
		var validator = new MajorMinorVersionValidator(local);
		Assert.True(validator.ValidateVersion(remote));
	}

	[Theory]
	[InlineData("1.2.0", "1.2.1")]
	[InlineData("1.2.9", "1.2.0")]
	[InlineData("1.2.3.4", "1.2.99.0")]
	[InlineData("1.2", "1.2.5")]
	public void ValidateVersion_PatchMismatch_ReturnsTrue(string local, string remote) {
		var validator = new MajorMinorVersionValidator(local);
		Assert.True(validator.ValidateVersion(remote));
	}

	[Theory]
	[InlineData("1.2.0", "1.3.0")]
	[InlineData("1.2.3", "1.1.3")]
	[InlineData("0.4.0", "0.5.0")]
	public void ValidateVersion_MinorMismatch_ReturnsFalse(string local, string remote) {
		var validator = new MajorMinorVersionValidator(local);
		Assert.False(validator.ValidateVersion(remote));
	}

	[Theory]
	[InlineData("1.2.0", "2.2.0")]
	[InlineData("2.0.0", "1.0.0")]
	[InlineData("0.1.0", "1.1.0")]
	public void ValidateVersion_MajorMismatch_ReturnsFalse(string local, string remote) {
		var validator = new MajorMinorVersionValidator(local);
		Assert.False(validator.ValidateVersion(remote));
	}

	[Theory]
	[InlineData("1.2.0", "1.2.3-beta")]
	[InlineData("1.2.3-beta", "1.2.0")]
	[InlineData("1.2.0", "1.2.0+abc")]
	[InlineData("1.2.0+abc", "1.2.4-rc.1+deadbeef")]
	[InlineData("1.2.3-alpha.1+build.7", "1.2.9-beta")]
	public void ValidateVersion_PreReleaseAndBuildMetadata_MatchesOnMajorMinor(string local, string remote) {
		var validator = new MajorMinorVersionValidator(local);
		Assert.True(validator.ValidateVersion(remote));
	}

	[Theory]
	[InlineData("1.2.0", "1.3.0-beta")]
	[InlineData("1.2.3-beta", "2.2.3-beta")]
	[InlineData("1.2.0+abc", "1.4.0+abc")]
	public void ValidateVersion_PreReleaseAndBuildMetadata_RejectsMajorOrMinorMismatch(string local, string remote) {
		var validator = new MajorMinorVersionValidator(local);
		Assert.False(validator.ValidateVersion(remote));
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData("not-a-version")]
	[InlineData("1")]
	[InlineData("-beta")]
	public void ValidateVersion_MalformedRemoteAgainstValidLocal_ReturnsFalse(string remote) {
		var validator = new MajorMinorVersionValidator("1.2.0");
		Assert.False(validator.ValidateVersion(remote));
	}

	[Fact]
	public void ValidateVersion_UnparseableVersions_FallsBackToOrdinalEquality() {
		var validator = new MajorMinorVersionValidator("dev-snapshot");

		Assert.True(validator.ValidateVersion("dev-snapshot"));
		Assert.False(validator.ValidateVersion("DEV-SNAPSHOT"));
		Assert.False(validator.ValidateVersion("other-snapshot"));
		Assert.False(validator.ValidateVersion("1.0.0"));
	}

	[Fact]
	public void ValidateVersion_NullLocal_TreatedAsEmptyString() {
		var validator = new MajorMinorVersionValidator(null);

		Assert.True(validator.ValidateVersion(string.Empty));
		Assert.False(validator.ValidateVersion(null));
		Assert.False(validator.ValidateVersion("1.0.0"));
	}

	[Theory]
	[InlineData("1.2", 1, 2)]
	[InlineData("1.2.3", 1, 2)]
	[InlineData("10.25.3.4", 10, 25)]
	[InlineData("1.2.3-beta", 1, 2)]
	[InlineData("1.2.0+abc", 1, 2)]
	[InlineData("3.4.5-rc.2+sha.9f8e7d", 3, 4)]
	public void TryParseMajorMinor_ValidVersions_ReturnsTrueWithExpectedComponents(string input, int expectedMajor, int expectedMinor) {
		bool ok = MajorMinorVersionValidator.TryParseMajorMinor(input, out int major, out int minor);

		Assert.True(ok);
		Assert.Equal(expectedMajor, major);
		Assert.Equal(expectedMinor, minor);
	}

	[Theory]
	[InlineData(null)]
	[InlineData("")]
	[InlineData("   ")]
	[InlineData("1")]
	[InlineData("abc")]
	[InlineData("v1.2.3")]
	[InlineData("-beta")]
	[InlineData("+abc")]
	[InlineData("1.x.0")]
	public void TryParseMajorMinor_InvalidVersions_ReturnsFalseAndZeroesOutputs(string input) {
		bool ok = MajorMinorVersionValidator.TryParseMajorMinor(input, out int major, out int minor);

		Assert.False(ok);
		Assert.Equal(0, major);
		Assert.Equal(0, minor);
	}
}
