// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Reflection;
using HarmonyLib;

namespace Stationeers.ModKit;

/// <summary>
/// Tracks loaded <see cref="AppDomain"/> assembly counts so optional cross-mod reflection probes
/// re-run if additional assemblies load later, rather than permanently caching a negative result.
/// </summary>
public sealed class AssemblyProbe {
	private int _probedAssemblyCount = -1;

	/// <summary>
	/// Returns <c>true</c> if the loaded assembly count has changed since the previous probe,
	/// recording the current count before returning.
	/// </summary>
	public bool ShouldProbe() {
		int count = AppDomain.CurrentDomain.GetAssemblies().Length;
		if (count == _probedAssemblyCount) {
			return false;
		}
		_probedAssemblyCount = count;
		return true;
	}

	/// <summary>
	/// Invokes <paramref name="probe"/> when the loaded assembly count has changed since the last probe.
	/// </summary>
	public void ProbeIfNeeded(Action probe) {
		if (probe != null && ShouldProbe()) {
			probe();
		}
	}

	/// <summary>
	/// Resets the recorded assembly count so the next call to <see cref="ShouldProbe"/> returns <c>true</c>.
	/// </summary>
	public void Reset() {
		_probedAssemblyCount = -1;
	}
}

/// <summary>
/// Zero-dependency reflection and Harmony patching helpers for optional third-party mod integrations.
/// </summary>
public static class SoftModCompat {
	/// <summary>
	/// Resolves a type by full name across loaded assemblies via <see cref="AccessTools.TypeByName"/>,
	/// swallowing reflection errors from unrelated assemblies.
	/// </summary>
	public static bool TryFindType(string fullTypeName, out Type type) {
		type = null;
		if (string.IsNullOrWhiteSpace(fullTypeName)) {
			return false;
		}
		try {
			type = AccessTools.TypeByName(fullTypeName);
			return type != null;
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
		if (harmony == null || target == null) {
			return false;
		}
		if (prefix == null && postfix == null && transpiler == null && finalizer == null) {
			return false;
		}

		try {
			harmony.Patch(
				target,
				prefix: prefix != null ? new HarmonyMethod(prefix) : null,
				postfix: postfix != null ? new HarmonyMethod(postfix) : null,
				transpiler: transpiler != null ? new HarmonyMethod(transpiler) : null,
				finalizer: finalizer != null ? new HarmonyMethod(finalizer) : null,
				ilmanipulator: null
			);
			return true;
		} catch (Exception ex) {
			string owner = target.DeclaringType != null ? target.DeclaringType.FullName : "<global>";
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
		if (patchHolder == null) {
			return false;
		}
		return TryPatch(
			harmony,
			target,
			prefix: prefix != null ? AccessTools.Method(patchHolder, prefix) : null,
			postfix: postfix != null ? AccessTools.Method(patchHolder, postfix) : null,
			transpiler: transpiler != null ? AccessTools.Method(patchHolder, transpiler) : null,
			finalizer: finalizer != null ? AccessTools.Method(patchHolder, finalizer) : null,
			logWarning: logWarning
		);
	}
}
