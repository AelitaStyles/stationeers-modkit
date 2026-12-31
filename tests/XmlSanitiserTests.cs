// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.IO;
using System.Xml.Serialization;
using Stationeers.ModKit;
using Xunit;

namespace Stationeers.ModKit.Tests;

public sealed class XmlSanitiserTests {
	[Fact]
	public void Sanitise_StripsIllegalControlCharactersAndKeepsValidWhitespace() {
		string dirty = "Alpha\0\u0007\u001F\tBeta\nGamma\uFFFE\uFFFF";
		string clean = XmlSanitiser.Sanitise(dirty);

		Assert.Equal("Alpha\tBeta\nGamma", clean);
		AssertXmlRoundTrip(clean);
	}

	[Fact]
	public void Sanitise_StripsLoneSurrogatesAndPreservesValidPairs() {
		string emoji = "\uD83D\uDE80";
		string dirty = $"A\uD800B{emoji}C\uDC00D";
		string clean = XmlSanitiser.Sanitise(dirty);

		Assert.Equal($"AB{emoji}CD", clean);
		AssertXmlRoundTrip(clean);
	}

	[Fact]
	public void Sanitise_NeverSplitsSurrogatePairAtMaxLengthBoundary() {
		string emoji = "\uD83D\uDE80";
		string input = "ABC" + emoji + "Z";

		string cut4 = XmlSanitiser.Sanitise(input, maxLength: 4);
		Assert.Equal("ABC", cut4);
		AssertXmlRoundTrip(cut4);

		string cut5 = XmlSanitiser.Sanitise(input, maxLength: 5);
		Assert.Equal("ABC" + emoji, cut5);
		AssertXmlRoundTrip(cut5);
	}

	[Fact]
	public void SanitiseLabel_FlattensLineBreaksTrimsAndCapsLength() {
		string dirty = "  Claim\r\n\tAlpha\u0001  ";
		Assert.Equal("Claim  Alpha", XmlSanitiser.SanitiseLabel(dirty, 32));
		Assert.Equal("Claim", XmlSanitiser.SanitiseLabel(dirty, 6));
		Assert.Equal(string.Empty, XmlSanitiser.SanitiseLabel("   \t\r\n ", 32));
	}

	private static void AssertXmlRoundTrip(string value) {
		XmlSerializer serializer = new(typeof(string));
		using StringWriter writer = new();
		serializer.Serialize(writer, value);
		using StringReader reader = new(writer.ToString());
		Assert.Equal(value, (string)serializer.Deserialize(reader));
	}
}
