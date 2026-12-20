// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Reflection;
using HarmonyLib;
using Xunit;

namespace Stationeers.ModKit.Tests;

public sealed class SoftModCompatTests {
	private static class DummyPatches {
		public static void ValidTarget() {
			// Intentional no-op reflection target for Harmony patch tests.
		}

		public static void ValidPrefix() {
			// Intentional no-op Harmony prefix stub for patch registration tests.
		}

		public static void ValidPostfix() {
			// Intentional no-op Harmony postfix stub for patch registration tests.
		}
	}

	[Fact]
	public void AssemblyProbe_ShouldProbeResetAndDispose() {
		using var probe = new AssemblyProbe();
		Assert.True(probe.ShouldProbe());
		Assert.False(probe.ShouldProbe());

		probe.Reset();
		Assert.True(probe.ShouldProbe());
		Assert.False(probe.ShouldProbe());

		int runs = 0;
		probe.ProbeIfNeeded(() => runs++);
		Assert.Equal(0, runs);

		probe.Reset();
		probe.ProbeIfNeeded(() => runs++);
		Assert.Equal(1, runs);
	}

	[Fact]
	public void SoftTypeProbe_ResolvesExistingAndMissingTypes() {
		using var existing = new SoftTypeProbe(typeof(ModLifecycle).FullName);
		Assert.True(existing.IsPresent);
		Assert.True(existing.TryGetType(out Type resolved));
		Assert.Equal(typeof(ModLifecycle), resolved);

		using var missing = new SoftTypeProbe("NonExistent.Namespace.MissingType");
		Assert.False(missing.IsPresent);
		Assert.False(missing.TryGetType(out Type notFound));
		Assert.Null(notFound);
	}

	[Fact]
	public void TryPatch_NamedMethodMissing_LogsWarningAndDoesNotPartiallyPatch() {
		var harmony = new Harmony();
		MethodInfo target = typeof(DummyPatches).GetMethod(nameof(DummyPatches.ValidTarget));
		string warning = null;

		bool ok = SoftModCompat.TryPatch(
			harmony,
			typeof(DummyPatches),
			target,
			prefix: "MissingPrefixName",
			postfix: nameof(DummyPatches.ValidPostfix),
			logWarning: msg => warning = msg
		);

		Assert.False(ok);
		Assert.Empty(harmony.Patches);
		Assert.Contains("MissingPrefixName", warning);
	}

	[Fact]
	public void TryPatch_NamedMethodsValid_AppliesPatch() {
		var harmony = new Harmony();
		MethodInfo target = typeof(DummyPatches).GetMethod(nameof(DummyPatches.ValidTarget));

		bool ok = SoftModCompat.TryPatch(
			harmony,
			typeof(DummyPatches),
			target,
			prefix: nameof(DummyPatches.ValidPrefix),
			postfix: nameof(DummyPatches.ValidPostfix)
		);

		Assert.True(ok);
		Assert.Single(harmony.Patches);
		Assert.Equal(nameof(DummyPatches.ValidPrefix), harmony.Patches[0].Prefix.Name);
		Assert.Equal(nameof(DummyPatches.ValidPostfix), harmony.Patches[0].Postfix.Name);
	}

	[Fact]
	public void TryPatch_WhenHarmonyThrows_LogsWarningAndReturnsFalse() {
		var harmony = new Harmony { ThrowOnPatch = new InvalidOperationException("boom") };
		MethodInfo target = typeof(DummyPatches).GetMethod(nameof(DummyPatches.ValidTarget));
		string warning = null;

		bool ok = SoftModCompat.TryPatch(
			harmony,
			typeof(DummyPatches),
			target,
			prefix: nameof(DummyPatches.ValidPrefix),
			logWarning: msg => warning = msg
		);

		Assert.False(ok);
		Assert.Contains("boom", warning);
	}

	[Fact]
	public void TryPatch_NamedMethodsWithNullTarget_ReturnsFalseWithoutWarning() {
		var harmony = new Harmony();
		string warning = null;

		bool ok = SoftModCompat.TryPatch(
			harmony,
			typeof(DummyPatches),
			target: null,
			prefix: "MissingPrefixName",
			logWarning: msg => warning = msg
		);

		Assert.False(ok);
		Assert.Null(warning);
		Assert.Empty(harmony.Patches);
	}
}
