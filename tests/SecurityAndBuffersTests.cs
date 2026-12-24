// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Net;
using Xunit;

namespace Stationeers.ModKit.Tests;

public sealed class SecurityAndBuffersTests {
	[Theory]
	[InlineData("http://[::]/stream")]
	[InlineData("http://[::1]/stream")]
	[InlineData("http://localhost./stream")]
	[InlineData("http://sub.localhost/stream")]
	[InlineData("http://224.0.0.1/stream")]
	[InlineData("http://[ff02::1]/stream")]
	[InlineData("http://127.0.0.1/stream")]
	[InlineData("http://10.0.0.1/stream")]
	[InlineData("http://[::ffff:192.168.1.5]/stream")]
	[InlineData("http://[fec0::1]/stream")]
	[InlineData("http://[::127.0.0.1]/stream")]
	[InlineData("http://[::10.0.0.1]/stream")]
	public void PublicUrlValidator_BlocksSsrfAndLocalBypasses(string url) {
		Assert.False(PublicUrlValidator.TryValidateUrl(url, null, null, out _, out _));
	}

	[Fact]
	public void PublicUrlValidator_BlocksTrailingDotAgainstDenylist() {
		Assert.False(PublicUrlValidator.TryValidateUrl("https://evil.example.com./audio.mp3", null, "example.com", out _, out _));
		Assert.True(PublicUrlValidator.TryValidateUrl("https://radio.example.org/stream", "example.org", null, out _, out _));
	}

	[Fact]
	public void ClientAccessList_MatchesIpv4MappedIpv6Addresses() {
		var list = new ClientAccessList();
		Assert.True(list.AddEntry("192.168.1.5"));
		Assert.True(list.AddEntry("10.20.0.0/16"));
		Assert.True(list.AddEntry("::ffff:172.16.4.0/120"));

		IPAddress mappedExact = IPAddress.Parse("::ffff:192.168.1.5");
		IPAddress mappedCidr = IPAddress.Parse("::ffff:10.20.42.9");
		IPAddress mappedV6Cidr = IPAddress.Parse("172.16.4.99");
		IPAddress mappedOther = IPAddress.Parse("::ffff:172.16.5.1");

		Assert.True(list.Matches(0, mappedExact));
		Assert.True(list.Matches(0, mappedCidr));
		Assert.True(list.Matches(0, mappedV6Cidr));
		Assert.False(list.Matches(0, mappedOther));
	}

	[Fact]
	public void AssemblyProbe_DoesNotReprobeAfterDispose() {
		var probe = new AssemblyProbe();
		Assert.True(probe.ShouldProbe());
		probe.Dispose();
		probe.Reset();
		Assert.False(probe.ShouldProbe());
	}

	[Fact]
	public void MainThreadFlushQueue_HandlesReentrantClearAndFlushSafely() {
		var queue = new MainThreadFlushQueue<int>();
		queue.Enqueue(1);
		queue.Enqueue(2);
		queue.Enqueue(3);

		var seen = new List<int>();
		int count = queue.FlushAll(key => {
			seen.Add(key);
			if (seen.Count == 1) {
				queue.Clear();
			}
		});

		Assert.Equal(3, count);
		Assert.Equal(3, seen.Count);
	}

	[Fact]
	public void MainThreadFlushQueue_ReentrantClearResetsThrottleState() {
		var queue = new MainThreadFlushQueue<int>(minIntervalSeconds: 10f);
		queue.Enqueue(1);

		int first = queue.Flush(100f, _ => queue.Clear());
		Assert.Equal(1, first);

		queue.Enqueue(2);
		int second = queue.Flush(101f, _ => { });
		Assert.Equal(1, second);
	}

	[Fact]
	public void NetworkChunkBuffer_SingleChunkFastPathAndPendingCap() {
		var buffer = new NetworkChunkBuffer();
		Assert.True(buffer.TryAdd("single", 0, 1, "hello", 1000L, out string full));
		Assert.Equal("hello", full);
		Assert.Equal(0, buffer.PendingCount);

		for (int i = 0; i < 300; i++) {
			buffer.TryAdd($"k{i}", 0, 2, "part", 1000L, out _);
		}
		Assert.Equal(256, buffer.PendingCount);
	}
}
