// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Reflection;
using System.Threading;
using HarmonyLib;

namespace Stationeers.ModKit;

/// <summary>
/// Tracks loaded <see cref="AppDomain"/> assemblies via <see cref="AppDomain.AssemblyLoad"/> so
/// optional cross-mod reflection probes re-run if additional assemblies load later, without
/// allocating an <see cref="Assembly"/> array on every check.
/// </summary>
public sealed class AssemblyProbe : IDisposable {
	private readonly object _gate = new();
	private int _dirty = 1;
	private bool _subscribed;
	private bool _disposed;

	/// <summary>
	/// Returns <c>true</c> if the probe has not yet run or a new assembly has loaded since the
	/// previous probe, atomically clearing the dirty flag before returning.
	/// </summary>
	public bool ShouldProbe() {
		if (Volatile.Read(ref _disposed)) {
			return false;
		}
		EnsureSubscribed();
		return !Volatile.Read(ref _disposed) && Interlocked.Exchange(ref _dirty, 0) != 0;
	}

	/// <summary>
	/// Invokes <paramref name="probe"/> when the probe is dirty.
	/// </summary>
	public void ProbeIfNeeded(Action probe) {
		if (probe != null && ShouldProbe()) {
			probe();
		}
	}

	/// <summary>
	/// Marks the probe dirty so the next call to <see cref="ShouldProbe"/> returns <c>true</c>.
	/// </summary>
	public void Reset() {
		if (!Volatile.Read(ref _disposed)) {
			Volatile.Write(ref _dirty, 1);
		}
	}

	/// <summary>
	/// Detaches the <see cref="AppDomain.AssemblyLoad"/> subscription without permanently disposing the probe,
	/// allowing a subsequent <see cref="Reset"/> to re-arm it if needed.
	/// </summary>
	internal void Unsubscribe() {
		lock (_gate) {
			if (_subscribed) {
				AppDomain.CurrentDomain.AssemblyLoad -= OnAssemblyLoad;
				Volatile.Write(ref _subscribed, false);
			}
		}
	}

	/// <summary>
	/// Unsubscribes from <see cref="AppDomain.AssemblyLoad"/> and permanently stops future probes.
	/// </summary>
	public void Dispose() {
		lock (_gate) {
			Volatile.Write(ref _disposed, true);
			if (_subscribed) {
				AppDomain.CurrentDomain.AssemblyLoad -= OnAssemblyLoad;
				Volatile.Write(ref _subscribed, false);
			}
		}
		Volatile.Write(ref _dirty, 0);
	}

	private void EnsureSubscribed() {
		if (Volatile.Read(ref _subscribed) || Volatile.Read(ref _disposed)) {
			return;
		}
		lock (_gate) {
			if (_subscribed || _disposed) {
				return;
			}
			AppDomain.CurrentDomain.AssemblyLoad += OnAssemblyLoad;
			Volatile.Write(ref _subscribed, true);
		}
	}

	private void OnAssemblyLoad(object sender, AssemblyLoadEventArgs args) {
		if (args?.LoadedAssembly == null || args.LoadedAssembly.IsDynamic) {
			return;
		}
		Volatile.Write(ref _dirty, 1);
	}
}

/// <summary>
/// Cached soft-reflection presence and <see cref="Type"/> resolver for a single optional external type.
/// Re-probes only when new assemblies load into the <see cref="AppDomain"/>, avoiding per-frame reflection.
/// </summary>
public sealed class SoftTypeProbe : IDisposable {
	private readonly object _gate = new();
	private readonly string _fullTypeName;
	private readonly AssemblyProbe _assemblyProbe = new();
	private Type _resolvedType;

	/// <summary>
	/// Creates a probe targeting <paramref name="fullTypeName"/> across loaded assemblies.
	/// </summary>
	public SoftTypeProbe(string fullTypeName) {
		_fullTypeName = fullTypeName;
	}

	/// <summary>
	/// Returns the resolved <see cref="Type"/> if loaded, or <c>null</c> if the target mod is absent.
	/// </summary>
	public Type ResolvedType {
		get {
			Type cached = Volatile.Read(ref _resolvedType);
			if (cached != null) {
				return cached;
			}
			lock (_gate) {
				if (_resolvedType == null
					&& _assemblyProbe.ShouldProbe()
					&& SoftModCompat.TryFindType(_fullTypeName, out Type found)) {
					Volatile.Write(ref _resolvedType, found);
					_assemblyProbe.Unsubscribe();
				}
				return _resolvedType;
			}
		}
	}

	/// <summary><c>true</c> when the target type is loaded in the current session.</summary>
	public bool IsPresent => ResolvedType != null;

	/// <summary>Attempts to resolve the target type without throwing.</summary>
	public bool TryGetType(out Type type) {
		type = ResolvedType;
		return type != null;
	}

	/// <summary>Clears cached resolution state and marks the probe dirty for re-check.</summary>
	public void Reset() {
		lock (_gate) {
			_assemblyProbe.Reset();
			Volatile.Write(ref _resolvedType, null);
		}
	}

	/// <summary>Unsubscribes from <see cref="AppDomain.AssemblyLoad"/> and clears cached state.</summary>
	public void Dispose() {
		lock (_gate) {
			_assemblyProbe.Dispose();
			Volatile.Write(ref _resolvedType, null);
		}
	}
}

/// <summary>
/// Zero-dependency reflection and Harmony patching helpers for optional third-party mod integrations.
/// </summary>
public static class SoftModCompat {
	/// <summary>
	/// Resolves a type by full name across loaded non-dynamic assemblies without emitting
	/// HarmonyX missing-type warnings or touching unfinished dynamic <c>AssemblyBuilder</c>s.
	/// </summary>
	public static bool TryFindType(string fullTypeName, out Type type) {
		type = null;
		if (string.IsNullOrWhiteSpace(fullTypeName)) {
			return false;
		}

		try {
			type = Type.GetType(fullTypeName, throwOnError: false);
			if (type != null) {
				return true;
			}

			Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
			for (int i = 0; i < assemblies.Length; i++) {
				Assembly assembly = assemblies[i];
				if (assembly == null || assembly.IsDynamic) {
					continue;
				}
				try {
					type = assembly.GetType(fullTypeName, throwOnError: false);
					if (type != null) {
						return true;
					}
				} catch {
					// Ignore reflection errors from unrelated assemblies.
				}
			}

			return false;
		} catch {
			type = null;
			return false;
		}
	}

	/// <summary>
	/// Safely applies a Harmony patch to <paramref name="target"/> using explicit patch method handles,
	/// forwarding any error message to <paramref name="logWarning"/> instead of throwing.
	/// </summary>
	public static bool TryPatch(
		Harmony harmony,
		MethodBase target,
		MethodInfo prefix = null,
		MethodInfo postfix = null,
		MethodInfo transpiler = null,
		MethodInfo finalizer = null,
		Action<string> logWarning = null
	) {
		if (harmony == null || target == null || !HasAnyPatch(prefix, postfix, transpiler, finalizer)) {
			return false;
		}

		try {
			harmony.Patch(
				target,
				prefix: ToHarmonyMethod(prefix),
				postfix: ToHarmonyMethod(postfix),
				transpiler: ToHarmonyMethod(transpiler),
				finalizer: ToHarmonyMethod(finalizer),
				ilmanipulator: null
			);
			return true;
		} catch (Exception ex) {
			string owner = target.DeclaringType?.FullName ?? "<global>";
			logWarning?.Invoke($"Failed to patch {owner}.{target.Name}: {ex.Message}");
			return false;
		}
	}

	/// <summary>
	/// Safely applies a Harmony patch to <paramref name="target"/> using named patch methods on <paramref name="patchHolder"/>,
	/// forwarding any error message to <paramref name="logWarning"/> instead of throwing.
	/// </summary>
	public static bool TryPatch(
		Harmony harmony,
		Type patchHolder,
		MethodBase target,
		string prefix = null,
		string postfix = null,
		string transpiler = null,
		string finalizer = null,
		Action<string> logWarning = null
	) {
		if (harmony == null || patchHolder == null || target == null) {
			return false;
		}

		if (!TryResolvePatchMethod(patchHolder, prefix, "prefix", logWarning, out MethodInfo prefixMethod)
			|| !TryResolvePatchMethod(patchHolder, postfix, "postfix", logWarning, out MethodInfo postfixMethod)
			|| !TryResolvePatchMethod(patchHolder, transpiler, "transpiler", logWarning, out MethodInfo transpilerMethod)
			|| !TryResolvePatchMethod(patchHolder, finalizer, "finalizer", logWarning, out MethodInfo finalizerMethod)) {
			return false;
		}

		return TryPatch(
			harmony,
			target,
			prefix: prefixMethod,
			postfix: postfixMethod,
			transpiler: transpilerMethod,
			finalizer: finalizerMethod,
			logWarning: logWarning
		);
	}

	private static bool HasAnyPatch(
		MethodInfo prefix,
		MethodInfo postfix,
		MethodInfo transpiler,
		MethodInfo finalizer
	) => prefix != null || postfix != null || transpiler != null || finalizer != null;

	private static HarmonyMethod ToHarmonyMethod(MethodInfo method) =>
		method != null ? new HarmonyMethod(method) : null;

	private static bool TryResolvePatchMethod(
		Type patchHolder,
		string methodName,
		string role,
		Action<string> logWarning,
		out MethodInfo method
	) {
		method = null;
		if (string.IsNullOrEmpty(methodName)) {
			return true;
		}
		method = AccessTools.Method(patchHolder, methodName);
		if (method == null) {
			logWarning?.Invoke($"Could not find {role} method '{methodName}' on {patchHolder.FullName}.");
			return false;
		}
		return true;
	}
}
