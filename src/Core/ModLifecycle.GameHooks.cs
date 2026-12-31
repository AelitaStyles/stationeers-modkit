// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts;
using Assets.Scripts.Objects;
using Assets.Scripts.Util;
using HarmonyLib;

namespace Stationeers.ModKit;

public sealed partial class ModLifecycle {
	private readonly List<Action<DynamicThingRecipeComparable>> _recipeListCallbacks = new();
	private readonly List<Action<Thing>> _customColorCallbacks = new();

	/// <summary>
	/// Registers a prefix callback invoked whenever <see cref="DynamicThingRecipeComparable.GenerateRecipieList"/>
	/// runs so custom recipes and retirements survive fabricator reloads.
	/// </summary>
	public void OnGenerateRecipeList(Action<DynamicThingRecipeComparable> callback) {
		if (callback == null) {
			return;
		}
		lock (_gate) {
			if (!_recipeListCallbacks.Contains(callback)) {
				_recipeListCallbacks.Add(callback);
			}
		}
	}

	/// <summary>
	/// Registers a postfix callback invoked after any of the three <see cref="Thing.SetCustomColor"/>
	/// overloads (<c>(bool)</c>, <c>(int, bool)</c>, or <c>(ColorSwatch)</c>) runs on a <see cref="Thing"/>.
	/// </summary>
	public void OnCustomColorChanged(Action<Thing> callback) {
		if (callback == null) {
			return;
		}
		lock (_gate) {
			if (!_customColorCallbacks.Contains(callback)) {
				_customColorCallbacks.Add(callback);
			}
		}
	}

	internal bool HasRecipeListCallbacks {
		get {
			lock (_gate) {
				return _recipeListCallbacks.Count > 0;
			}
		}
	}

	internal bool HasCustomColorCallbacks {
		get {
			lock (_gate) {
				return _customColorCallbacks.Count > 0;
			}
		}
	}

	internal void RunGenerateRecipeList(DynamicThingRecipeComparable comparable, Action<Exception> onError) {
		Action<DynamicThingRecipeComparable>[] snapshot;
		lock (_gate) {
			if (_recipeListCallbacks.Count == 0) {
				return;
			}
			snapshot = _recipeListCallbacks.ToArray();
		}
		for (int i = 0; i < snapshot.Length; i++) {
			try {
				snapshot[i](comparable);
			} catch (Exception ex) {
				onError?.Invoke(ex);
			}
		}
	}

	internal void RunCustomColorChanged(Thing thing, Action<Exception> onError) {
		Action<Thing>[] snapshot;
		lock (_gate) {
			if (_customColorCallbacks.Count == 0) {
				return;
			}
			snapshot = _customColorCallbacks.ToArray();
		}
		for (int i = 0; i < snapshot.Length; i++) {
			try {
				snapshot[i](thing);
			} catch (Exception ex) {
				onError?.Invoke(ex);
			}
		}
	}

	partial void PatchGameHooks(Harmony harmony, Action<Exception> onError) {
		if (HasRecipeListCallbacks) {
			ModLifecycleGameHooks.RegisterRecipeList(this, harmony, onError);
		}
		if (HasCustomColorCallbacks) {
			ModLifecycleGameHooks.RegisterCustomColor(this, harmony, onError);
		}
	}

	partial void ClearGameHooks() {
		lock (_gate) {
			_recipeListCallbacks.Clear();
			_customColorCallbacks.Clear();
		}
		ModLifecycleGameHooks.Unregister(this);
	}
}

internal static class ModLifecycleGameHooks {
	private readonly struct Binding {
		public readonly ModLifecycle Lifecycle;
		public readonly Action<Exception> OnError;

		public Binding(ModLifecycle lifecycle, Action<Exception> onError) {
			Lifecycle = lifecycle;
			OnError = onError;
		}
	}

	private static readonly object Gate = new();
	private static readonly List<Binding> RecipeBindings = new();
	private static readonly List<Binding> ColorBindings = new();
	private static Harmony _recipeHarmony;
	private static Harmony _colorHarmony;

	internal static void RegisterRecipeList(ModLifecycle lifecycle, Harmony harmony, Action<Exception> onError) {
		lock (Gate) {
			Upsert(RecipeBindings, lifecycle, onError);
			if (_recipeHarmony != null) {
				return;
			}
			MethodInfo target = AccessTools.Method(typeof(DynamicThingRecipeComparable), nameof(DynamicThingRecipeComparable.GenerateRecipieList));
			MethodInfo hook = AccessTools.Method(typeof(ModLifecycleGameHooks), nameof(GenerateRecipeListPrefix));
			if (target != null && hook != null) {
				harmony.Patch(target, prefix: new HarmonyMethod(hook));
				_recipeHarmony = harmony;
			}
		}
	}

	internal static void RegisterCustomColor(ModLifecycle lifecycle, Harmony harmony, Action<Exception> onError) {
		lock (Gate) {
			Upsert(ColorBindings, lifecycle, onError);
			if (_colorHarmony != null) {
				return;
			}
			MethodInfo hook = AccessTools.Method(typeof(ModLifecycleGameHooks), nameof(SetCustomColorPostfix));
			if (hook == null) {
				return;
			}
			PatchOverload(harmony, new[] { typeof(bool) }, hook);
			PatchOverload(harmony, new[] { typeof(int), typeof(bool) }, hook);
			PatchOverload(harmony, new[] { typeof(ColorSwatch) }, hook);
			_colorHarmony = harmony;
		}
	}

	internal static void Unregister(ModLifecycle lifecycle) {
		lock (Gate) {
			Remove(RecipeBindings, lifecycle);
			if (RecipeBindings.Count == 0 && _recipeHarmony != null) {
				TryUnpatch(_recipeHarmony, typeof(DynamicThingRecipeComparable), nameof(DynamicThingRecipeComparable.GenerateRecipieList), null, nameof(GenerateRecipeListPrefix));
				_recipeHarmony = null;
			}

			Remove(ColorBindings, lifecycle);
			if (ColorBindings.Count == 0 && _colorHarmony != null) {
				TryUnpatch(_colorHarmony, typeof(Thing), nameof(Thing.SetCustomColor), new[] { typeof(bool) }, nameof(SetCustomColorPostfix));
				TryUnpatch(_colorHarmony, typeof(Thing), nameof(Thing.SetCustomColor), new[] { typeof(int), typeof(bool) }, nameof(SetCustomColorPostfix));
				TryUnpatch(_colorHarmony, typeof(Thing), nameof(Thing.SetCustomColor), new[] { typeof(ColorSwatch) }, nameof(SetCustomColorPostfix));
				_colorHarmony = null;
			}
		}
	}

	private static void PatchOverload(Harmony harmony, Type[] parameters, MethodInfo postfix) {
		MethodInfo target = AccessTools.Method(typeof(Thing), nameof(Thing.SetCustomColor), parameters);
		if (target != null) {
			harmony.Patch(target, postfix: new HarmonyMethod(postfix));
		}
	}

	private static void TryUnpatch(Harmony harmony, Type targetType, string methodName, Type[] parameters, string hookName) {
		try {
			MethodInfo target = AccessTools.Method(targetType, methodName, parameters);
			MethodInfo hook = AccessTools.Method(typeof(ModLifecycleGameHooks), hookName);
			if (target != null && hook != null) {
				harmony.Unpatch(target, hook);
			}
		} catch {
			// Ignore if caller already called Harmony.UnpatchSelf().
		}
	}

	private static void Upsert(List<Binding> list, ModLifecycle lifecycle, Action<Exception> onError) {
		for (int i = 0; i < list.Count; i++) {
			if (ReferenceEquals(list[i].Lifecycle, lifecycle)) {
				list[i] = new Binding(lifecycle, onError);
				return;
			}
		}
		list.Add(new Binding(lifecycle, onError));
	}

	private static void Remove(List<Binding> list, ModLifecycle lifecycle) {
		for (int i = list.Count - 1; i >= 0; i--) {
			if (ReferenceEquals(list[i].Lifecycle, lifecycle)) {
				list.RemoveAt(i);
			}
		}
	}

	private static void GenerateRecipeListPrefix(DynamicThingRecipeComparable __instance) {
		Binding[] snapshot;
		lock (Gate) {
			if (RecipeBindings.Count == 0) return;
			snapshot = RecipeBindings.ToArray();
		}
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunGenerateRecipeList(__instance, snapshot[i].OnError);
		}
	}

	private static void SetCustomColorPostfix(Thing __instance) {
		if (__instance == null) {
			return;
		}
		Binding[] snapshot;
		lock (Gate) {
			if (ColorBindings.Count == 0) return;
			snapshot = ColorBindings.ToArray();
		}
		for (int i = 0; i < snapshot.Length; i++) {
			snapshot[i].Lifecycle.RunCustomColorChanged(__instance, snapshot[i].OnError);
		}
	}
}
