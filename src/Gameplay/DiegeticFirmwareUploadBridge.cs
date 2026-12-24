// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Reflection;
using Assets.Scripts.Objects.Electrical;

namespace Stationeers.ModKit;

/// <summary>
/// Soft-dependency reflection bridge to <c>DelightfulDiegetics.Api.DiegeticFabricatorApi</c>
/// for triggering clean Verified or glitchy Unverified firmware-upload monitor overlays.
/// </summary>
public static class DiegeticFirmwareUploadBridge {
	private static readonly SoftTypeProbe ApiProbe = new("DelightfulDiegetics.Api.DiegeticFabricatorApi");
	private static readonly Type[] UploadParamTypes = {
		typeof(SimpleFabricatorBase),
		typeof(float),
		typeof(string),
		typeof(bool),
		typeof(Action)
	};
	private static Type _cachedApiType;
	private static MethodInfo _cachedUploadMethod;

	/// <summary>Triggers the diegetic firmware upload overlay if Delightful Diegetics is loaded.</summary>
	public static bool TryTrigger(
		SimpleFabricatorBase fabricator,
		float durationSeconds,
		string title,
		bool verified,
		Action onCompleted,
		Action<string> logWarning = null
	) {
		MethodInfo method = ResolveUploadMethod();
		if (method == null) {
			return false;
		}

		try {
			return method.Invoke(null, new object[] { fabricator, durationSeconds, title, verified, onCompleted }) is bool ok && ok;
		} catch (Exception ex) {
			logWarning?.Invoke($"DiegeticFabricatorApi firmware upload hook failed: {ex.Message}");
			return false;
		}
	}

	/// <summary>Disposes the assembly probe on plugin shutdown.</summary>
	public static void Shutdown() {
		_cachedApiType = null;
		_cachedUploadMethod = null;
		ApiProbe.Dispose();
	}

	private static MethodInfo ResolveUploadMethod() {
		Type apiType = ApiProbe.ResolvedType;
		if (apiType == null) {
			return null;
		}
		if (apiType != _cachedApiType) {
			_cachedApiType = apiType;
			_cachedUploadMethod = apiType.GetMethod(
				"TryStartFirmwareUpload",
				BindingFlags.Public | BindingFlags.Static,
				null,
				UploadParamTypes,
				null
			);
		}
		return _cachedUploadMethod;
	}
}
