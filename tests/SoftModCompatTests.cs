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

	internal sealed class FakeApi {
		public const int ApiVersion = 2;
		private readonly int _factor = 2;
		public static int PropVersion => 3;
		public static int Add(int a, int b) => a + b;
		public static int ThrowAlways() => throw new InvalidOperationException("nope");
		public int InstanceDouble(int x) => x * _factor;
	}

	[Fact]
	public void SoftApiBridge_BindsOnceAndSupportsResetAndDispose() {
		int bindCount = 0;
		using var bridge = new SoftApiBridge<MethodInfo>(
			typeof(FakeApi).FullName,
			t => {
				bindCount++;
				return t.GetMethod(nameof(FakeApi.Add));
			}
		);

		Assert.True(bridge.IsAvailable);
		Assert.True(bridge.TryGet(out MethodInfo addMethod));
		Assert.NotNull(addMethod);
		Assert.Equal(1, bindCount);
		Assert.True(bridge.TryGet(out _));
		Assert.Equal(1, bindCount);

		bridge.Reset();
		Assert.True(bridge.TryGet(out _));
		Assert.Equal(2, bindCount);

		bridge.Dispose();
		Assert.False(bridge.TryGet(out MethodInfo afterDispose));
		Assert.Null(afterDispose);
	}

	[Fact]
	public void SoftModCompat_ReadApiVersionDelegateAndStaticInvokeWork() {
		Assert.Equal(2, SoftModCompat.ReadApiVersion(typeof(FakeApi)));
		Assert.Equal(3, SoftModCompat.ReadApiVersion(typeof(FakeApi), nameof(FakeApi.PropVersion)));
		Assert.Equal(0, SoftModCompat.ReadApiVersion(typeof(FakeApi), "MissingVersion"));

		var instance = new FakeApi();
		Func<int, int> dbl = SoftModCompat.TryCreateDelegate<Func<int, int>>(
			instance,
			typeof(FakeApi).GetMethod(nameof(FakeApi.InstanceDouble))
		);
		Assert.NotNull(dbl);
		Assert.Equal(14, dbl(7));

		object sum = SoftModCompat.TryInvokeStatic(
			typeof(FakeApi).GetMethod(nameof(FakeApi.Add)),
			new object[] { 4, 9 }
		);
		Assert.Equal(13, sum);

		string warning = null;
		object failed = SoftModCompat.TryInvokeStatic(
			typeof(FakeApi).GetMethod(nameof(FakeApi.ThrowAlways)),
			Array.Empty<object>(),
			msg => warning = msg
		);
		Assert.Null(failed);
		Assert.Contains("nope", warning);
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
	public void SoftApiBridge_ThrowingBinderIsCaughtAndLogged() {
		string warning = null;
		using var bridge = new SoftApiBridge<string>(
			typeof(SoftModCompatTests).FullName,
			_ => throw new InvalidOperationException("binder boom"),
			msg => warning = msg
		);

		Assert.False(bridge.TryGet(out string members));
		Assert.Null(members);
		Assert.Contains("binder boom", warning);
	}
}
