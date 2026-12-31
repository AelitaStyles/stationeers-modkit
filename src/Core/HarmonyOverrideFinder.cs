// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace Stationeers.ModKit;

/// <summary>
/// Discovers concrete subclass method overrides in an assembly for polymorphic Harmony patching.
/// </summary>
public static class HarmonyOverrideFinder {
	/// <summary>
	/// Yields every concrete, non-abstract implementation of <paramref name="methodName"/> matching
	/// <paramref name="parameterTypes"/> declared on <typeparamref name="TBase"/> or any assignable
	/// subclass in <typeparamref name="TBase"/>'s assembly.
	/// </summary>
	public static IEnumerable<MethodBase> FindConcreteOverrides<TBase>(string methodName, Type[] parameterTypes) {
		const BindingFlags flags = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public;
		Type baseType = typeof(TBase);
		Type[] types = AccessTools.GetTypesFromAssembly(baseType.Assembly);
		for (int i = 0; i < types.Length; i++) {
			Type type = types[i];
			if (type == null || type.IsGenericTypeDefinition || !baseType.IsAssignableFrom(type)) {
				continue;
			}
			MethodInfo method = type.GetMethod(methodName, flags, null, parameterTypes, null);
			if (method != null && !method.IsAbstract && method.GetMethodBody() != null) {
				yield return method;
			}
		}
	}
}
