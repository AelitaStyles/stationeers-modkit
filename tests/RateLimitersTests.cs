// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Xunit;

namespace Stationeers.ModKit.Tests;

public sealed class RateLimitersTests {
	[Fact]
	public void SlidingWindowRateLimiter_EnforcesBurstLimitAndSlidesWindow() {
		var limiter = new SlidingWindowRateLimiter<long>(maxEventsPerWindow: 2, windowSeconds: 1.0, pruneThreshold: 4);
		long t0 = 10_000_000L;
		long half = limiter.WindowTicks / 2;

		Assert.True(limiter.TryAcquire(1L, t0));
		Assert.True(limiter.TryAcquire(1L, t0 + half));
		Assert.False(limiter.TryAcquire(1L, t0 + half + 1));

		// First event expires once full window has elapsed.
		Assert.True(limiter.TryAcquire(1L, t0 + limiter.WindowTicks));
	}
}
