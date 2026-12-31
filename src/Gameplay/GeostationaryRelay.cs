// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Reflection;
using Assets.Scripts;
using Assets.Scripts.Networks;
using Assets.Scripts.Objects.Electrical;
using Assets.Scripts.Serialization;
using HarmonyLib;
using UnityEngine;
using Weather;

namespace Stationeers.ModKit;

/// <summary>
/// Reusable per-world geostationary satellite relay injecting a permanent non-trading
/// <see cref="TraderContact"/> into <see cref="ContactManager"/> and evaluating lock signal
/// strength across powered <see cref="SatelliteDish"/> structures on a cable network.
/// </summary>
public sealed class GeostationaryRelay {
	private const float PostLoadRestoreWindowSeconds = 5f;

	private readonly long _relayReferenceId;
	private readonly uint _seedSalt;
	private readonly float _stormSignalPenalty;
	private readonly float _minWattsToContact;
	private readonly float _maxWattsToContact;
	private readonly Action<string> _logInfo;
	private readonly Action<string> _logWarning;

	private float _restoreLinkUntilTime;

	/// <summary>Display callsign shown on Comms Motherboards and configuration screens.</summary>
	public string Callsign { get; }

	/// <summary>Maximum angular error (degrees) from the satellite bearing for signal reception.</summary>
	public float LockConeDegrees { get; }

	/// <summary>Signal strength threshold (0..1) above which a dish is considered locked.</summary>
	public float LockedSignalThreshold { get; }

	/// <summary>Geostationary satellite azimuth in degrees (0..359).</summary>
	public float AzimuthDegrees { get; private set; } = 135f;

	/// <summary>Geostationary satellite elevation above the horizon in degrees (32..72).</summary>
	public float ElevationDegrees { get; private set; } = 52f;

	/// <summary>Stationeers Satellite Dish <c>Vertical</c> angle in degrees from zenith (0 = straight up, 90 = horizon).</summary>
	public float VerticalDegrees => 90f - ElevationDegrees;

	/// <summary>Unit world-space direction vector pointing toward the geostationary satellite.</summary>
	public Vector3 WorldDirection { get; private set; } = ComputeDirection(135f, 52f);

	/// <summary>Minimum dish wattage reaching the satellite required to interrogate and contact the relay.</summary>
	public float MinimumWattsToContact { get; private set; }

	/// <summary>Permanent non-trading contact registered in <see cref="TraderContact.AllStationContacts"/>.</summary>
	public TraderContact ActiveContact { get; private set; }

	/// <summary>Creates a geostationary relay instance with a unique synthetic contact ID, bearing seed salt, and contact power range.</summary>
	public GeostationaryRelay(
		string callsign,
		long relayReferenceId,
		uint seedSalt,
		float lockConeDegrees = 12f,
		float lockedSignalThreshold = 0.25f,
		float stormSignalPenalty = 0.55f,
		float minWattsToContact = 250f,
		float maxWattsToContact = 250f,
		Action<string> logInfo = null,
		Action<string> logWarning = null
	) {
		Callsign = string.IsNullOrEmpty(callsign) ? "Orbital Relay" : callsign;
		_relayReferenceId = relayReferenceId;
		_seedSalt = seedSalt;
		LockConeDegrees = lockConeDegrees;
		LockedSignalThreshold = lockedSignalThreshold;
		_stormSignalPenalty = stormSignalPenalty;
		_minWattsToContact = Math.Max(1f, minWattsToContact);
		_maxWattsToContact = Math.Max(_minWattsToContact, maxWattsToContact);
		MinimumWattsToContact = _minWattsToContact;
		_logInfo = logInfo;
		_logWarning = logWarning;
	}

	/// <summary>
	/// Wires this relay into <paramref name="lifecycle"/> (session reset on world clear and automatic
	/// detachment/unpatching on shutdown) and ensures the shared satellite Harmony hooks are installed.
	/// </summary>
	public void RegisterLifecycle(Harmony harmony, ModLifecycle lifecycle) {
		if (harmony == null) {
			throw new ArgumentNullException(nameof(harmony));
		}
		if (lifecycle == null) {
			throw new ArgumentNullException(nameof(lifecycle));
		}
		lifecycle.OnClearWorld(ClearSessionState);
		lifecycle.TrackDisposable(GeostationaryRelayHost.Attach(this, harmony));
	}

	/// <summary>Initialises the deterministic sky bearing and contact wattage for the active world and injects the Comms contact.</summary>
	public void EnsureInitializedForWorld() {
		int seed = ResolveWorldSeed();
		ComputeBearingFromSeed(seed, _seedSalt, out float az, out float el);
		AzimuthDegrees = az;
		ElevationDegrees = el;
		WorldDirection = ComputeDirection(az, el);
		MinimumWattsToContact = ComputeMinimumWattsFromSeed(seed, _seedSalt, _minWattsToContact, _maxWattsToContact);
		EnsureCommsContact();
	}

	/// <summary>Pure deterministic bearing derivation from a world seed and salt (elevation 32..72 deg, azimuth 0..359 deg).</summary>
	public static void ComputeBearingFromSeed(int seed, uint seedSalt, out float azimuthDeg, out float elevationDeg) {
		uint h = AvalancheHash(seed, seedSalt);
		azimuthDeg = h % 360u;
		elevationDeg = 32f + ((h >> 10) % 41u);
	}

	/// <summary>
	/// Pure deterministic contact wattage derivation from a world seed and salt,
	/// rounded to clean 5 W steps within [<paramref name="minWatts"/>, <paramref name="maxWatts"/>].
	/// </summary>
	public static float ComputeMinimumWattsFromSeed(int seed, uint seedSalt, float minWatts, float maxWatts) {
		float lo = Math.Max(1f, minWatts);
		float hi = Math.Max(lo, maxWatts);
		float span = hi - lo;
		if (span < 0.001f) {
			return lo;
		}

		uint h = AvalancheHash(seed, seedSalt ^ 0xA5A5A5A5u);
		if (span >= 5f) {
			int stepCount = (int)Math.Floor(span / 5f);
			int chosenStep = (int)(h % (uint)(stepCount + 1));
			return lo + (chosenStep * 5f);
		}

		float fraction = (h & 0xFFFFu) / 65535f;
		return (float)Math.Round(lo + (span * fraction), MidpointRounding.AwayFromZero);
	}

	private static uint AvalancheHash(int seed, uint salt) {
		uint h = (uint)seed ^ salt;
		h = (h ^ (h >> 16)) * 0x85EBCA6Bu;
		h = (h ^ (h >> 13)) * 0xC2B2AE35u;
		return h ^ (h >> 16);
	}

	/// <summary>Evaluates the strongest satellite lock signal (0..1) from any powered <see cref="SatelliteDish"/> on <paramref name="network"/>.</summary>
	public float EvaluateNetworkSignal(CableNetwork network, out SatelliteDish bestDish, out float bestAngleErrorDeg) {
		bestDish = null;
		bestAngleErrorDeg = 180f;
		if (network?.DataDeviceList == null) {
			return 0f;
		}

		float bestSignal = 0f;
		for (int i = 0; i < network.DataDeviceList.Count; i++) {
			if (!TryGetPoweredDish(network.DataDeviceList[i], out SatelliteDish dish)) {
				continue;
			}

			float angleErr = MeasureAngleError(dish);
			if (angleErr < bestAngleErrorDeg) {
				bestAngleErrorDeg = angleErr;
				bestDish = dish;
			}

			bestSignal = Mathf.Max(bestSignal, EvaluateConeSignal(angleErr));
		}

		if (bestSignal > 0f && WeatherManager.IsWeatherEventRunning) {
			bestSignal *= _stormSignalPenalty;
		}
		return Mathf.Clamp01(bestSignal);
	}

	/// <summary>Computes normalised lock signal (0..1) from angular error in degrees.</summary>
	public float EvaluateConeSignal(float angleErrorDeg) {
		if (angleErrorDeg >= LockConeDegrees) {
			return 0f;
		}
		float normalized = 1f - (angleErrorDeg / LockConeDegrees);
		return Mathf.Clamp01(normalized * normalized * (3f - 2f * normalized));
	}

	/// <summary>Clears the active contact reference on <c>WorldManager.ClearWorld</c>.</summary>
	public void ClearSessionState() {
		_restoreLinkUntilTime = 0f;
		if (ActiveContact != null) {
			TraderContact.AllStationContacts.Remove(ActiveContact);
			Referencable.Deregister(ActiveContact);
			ActiveContact = null;
		}
	}

	/// <summary>
	/// Restores the synthetic relay's <c>Contacted</c> state during the brief post-load window when
	/// a powered <see cref="SatelliteDish"/> is already parked on the relay bearing from a previous save.
	/// </summary>
	public void TryRestoreLinkFromDish(SatelliteDish dish) {
		if (ActiveContact == null || ActiveContact.Contacted || Time.unscaledTime > _restoreLinkUntilTime) {
			return;
		}
		if (!TryGetPoweredDish(dish, out _) || dish.RotatableBehaviour.IsMoving) {
			return;
		}
		if (MeasureAngleError(dish) >= LockConeDegrees) {
			return;
		}
		ActiveContact.Contacted = true;
		ActiveContact.NormalizedSecondsConnected = ActiveContact.SecondsRequiredToContact;
		ActiveContact.NetworkUpdateFlags = 0;
	}

	/// <summary>Temporarily detaches the synthetic relay contact before world save or MP join serialisation.</summary>
	public bool TemporarilyDetachForSerialization() =>
		SyntheticCommsContactHelper.DetachMatching(c => c == ActiveContact || c.ReferenceId == _relayReferenceId).Count > 0;

	/// <summary>Restores the synthetic relay contact after world save or MP join serialisation completes.</summary>
	public void RestoreAfterSerialization(bool wasAttached) {
		if (wasAttached && ActiveContact != null) {
			SyntheticCommsContactHelper.RestoreDetached(new[] { ActiveContact });
		}
	}

	private static bool TryGetPoweredDish(object device, out SatelliteDish dish) {
		if (device is SatelliteDish candidate && ThingLifetime.IsAlive(candidate) && candidate.Powered && candidate.OnOff) {
			dish = candidate;
			return true;
		}
		dish = null;
		return false;
	}

	private float MeasureAngleError(SatelliteDish dish) {
		Vector3 aim = dish.DishForward.sqrMagnitude > 0.001f ? dish.DishForward.normalized : Vector3.up;
		return Vector3.Angle(aim, WorldDirection);
	}

	private void EnsureCommsContact() {
		if (ActiveContact != null) {
			ActiveContact.Angle = WorldDirection;
			ActiveContact.MinimumWattsToContact = MinimumWattsToContact;
			ActiveContact.EndLifetime = float.MaxValue;
			ActiveContact.NetworkUpdateFlags = 0;
			if (!TraderContact.AllStationContacts.Contains(ActiveContact)) {
				TraderContact.AllStationContacts.Add(ActiveContact);
				TraderContact.OnInitializedCall();
			}
			return;
		}

		try {
			ContactSlot relaySlot = SyntheticCommsContactHelper.CloneContactSlot();
			if (relaySlot == null) {
				return;
			}
			TraderContact contact = new(relaySlot, _relayReferenceId) {
				ContactName = Callsign,
				Angle = WorldDirection,
				Lifetime = 999999f,
				InitialLifeTime = 999999f,
				EndLifetime = float.MaxValue,
				WattsToResolve = 50f,
				MinimumWattsToResolve = 1f,
				MinimumWattsToContact = MinimumWattsToContact,
				SecondsRequiredToContact = 5f,
				NetworkUpdateFlags = 0
			};
			TraderContact.NewContacts.Remove(contact);
			if (!TraderContact.AllStationContacts.Contains(contact)) {
				TraderContact.AllStationContacts.Add(contact);
			}
			TraderContact.OnInitializedCall();
			ActiveContact = contact;
			_restoreLinkUntilTime = Time.unscaledTime + PostLoadRestoreWindowSeconds;
			_logInfo?.Invoke($"Registered {Callsign} contact at Az {AzimuthDegrees:0.#} deg, El {ElevationDegrees:0.#} deg ({MinimumWattsToContact:0} W).");
		} catch (Exception ex) {
			_logWarning?.Invoke($"Failed to register geostationary relay contact '{Callsign}': {ex.Message}");
		}
	}

	private static int ResolveWorldSeed() {
		string name = WorldManager.CurrentWorldName;
		unchecked {
			int hash = 23;
			if (!string.IsNullOrEmpty(name)) {
				for (int i = 0; i < name.Length; i++) {
					hash = (hash * 31) + name[i];
				}
			} else {
				hash = 424242;
			}
			return (hash * 31) + WorldManager.Seed;
		}
	}

	private static Vector3 ComputeDirection(float azimuthDeg, float elevationDeg) {
		float azRad = azimuthDeg * Mathf.Deg2Rad;
		float elRad = elevationDeg * Mathf.Deg2Rad;
		float cosEl = Mathf.Cos(elRad);
		return new Vector3(
			Mathf.Sin(azRad) * cosEl,
			Mathf.Sin(elRad),
			Mathf.Cos(azRad) * cosEl
		).normalized;
	}
}

/// <summary>
/// Reference-counted Harmony host driving active <see cref="GeostationaryRelay"/> instances and
/// unpatching cleanly when the last relay registration is disposed.
/// </summary>
internal static class GeostationaryRelayHost {
	private static readonly object Gate = new();
	private static readonly List<GeostationaryRelay> Relays = new();
	private static readonly List<(MethodInfo Target, MethodInfo Patch)> AppliedPatches = new();
	private static Harmony _patchedHarmony;

	// Per-assembly thread-local stack avoids HarmonyX __state collisions when multiple
	// source-importing mods define Stationeers.ModKit.GeostationaryRelayHost with the same FullName.
	[ThreadStatic]
	private static Stack<(GeostationaryRelay Relay, bool WasAttached)[]> _detachedStack;

	public static IDisposable Attach(GeostationaryRelay relay, Harmony harmony) {
		lock (Gate) {
			if (!Relays.Contains(relay)) {
				Relays.Add(relay);
			}
			EnsurePatched(harmony);
		}
		return new RelayRegistration(relay);
	}

	private static void EnsurePatched(Harmony harmony) {
		if (_patchedHarmony != null || harmony == null) {
			return;
		}
		Patch(harmony, typeof(ContactManager), nameof(ContactManager.StartCheckContactLifeTime), postfix: nameof(OnStartCheckContactLifeTime));
		Patch(harmony, typeof(SatelliteDish), nameof(SatelliteDish.OnPowerTick), prefix: nameof(OnDishPowerTick));
		Patch(harmony, typeof(XmlSaveLoad), nameof(XmlSaveLoad.GetWorldData), prefix: nameof(DetachAllPrefix), finalizer: nameof(RestoreAllFinalizer));
		Patch(harmony, typeof(TraderContact), nameof(TraderContact.SerializeOnJoin), prefix: nameof(DetachAllPrefix), finalizer: nameof(RestoreAllFinalizer));
		Patch(harmony, typeof(MediumSatelliteDish), nameof(MediumSatelliteDish.WriteTraderData), prefix: nameof(OnWriteTraderDataPrefix));
		Patch(harmony, typeof(MediumSatelliteDish), nameof(MediumSatelliteDish.WriteTraderBuyData), prefix: nameof(OnWriteTraderTradeDataPrefix));
		Patch(harmony, typeof(MediumSatelliteDish), nameof(MediumSatelliteDish.WriteTraderSellData), prefix: nameof(OnWriteTraderTradeDataPrefix));
		if (AppliedPatches.Count > 0) {
			_patchedHarmony = harmony;
		}
	}

	private static void Patch(Harmony harmony, Type targetType, string methodName, string prefix = null, string postfix = null, string finalizer = null) {
		MethodInfo target = AccessTools.Method(targetType, methodName);
		if (target == null) {
			return;
		}
		MethodInfo pre = prefix != null ? AccessTools.Method(typeof(GeostationaryRelayHost), prefix) : null;
		MethodInfo post = postfix != null ? AccessTools.Method(typeof(GeostationaryRelayHost), postfix) : null;
		MethodInfo fin = finalizer != null ? AccessTools.Method(typeof(GeostationaryRelayHost), finalizer) : null;
		harmony.Patch(
			target,
			prefix: pre != null ? new HarmonyMethod(pre) : null,
			postfix: post != null ? new HarmonyMethod(post) : null,
			finalizer: fin != null ? new HarmonyMethod(fin) : null
		);
		if (pre != null) AppliedPatches.Add((target, pre));
		if (post != null) AppliedPatches.Add((target, post));
		if (fin != null) AppliedPatches.Add((target, fin));
	}

	private static GeostationaryRelay[] SnapshotRelays() {
		lock (Gate) {
			return Relays.Count == 0 ? Array.Empty<GeostationaryRelay>() : Relays.ToArray();
		}
	}

	private static void OnStartCheckContactLifeTime() {
		GeostationaryRelay[] relays = SnapshotRelays();
		for (int i = 0; i < relays.Length; i++) {
			relays[i].EnsureInitializedForWorld();
		}
	}

	private static void OnDishPowerTick(SatelliteDish __instance) {
		SyntheticCommsContactHelper.SyncDishForward(__instance);
		GeostationaryRelay[] relays = SnapshotRelays();
		for (int i = 0; i < relays.Length; i++) {
			relays[i].TryRestoreLinkFromDish(__instance);
		}
	}

	private static void DetachAllPrefix() {
		GeostationaryRelay[] relays = SnapshotRelays();
		(GeostationaryRelay, bool)[] state = new (GeostationaryRelay, bool)[relays.Length];
		for (int i = 0; i < relays.Length; i++) {
			state[i] = (relays[i], relays[i].TemporarilyDetachForSerialization());
		}
		_detachedStack ??= new Stack<(GeostationaryRelay, bool)[]>();
		_detachedStack.Push(state);
	}

	private static void RestoreAllFinalizer() {
		if (_detachedStack == null || _detachedStack.Count == 0) {
			return;
		}
		(GeostationaryRelay Relay, bool WasAttached)[] state = _detachedStack.Pop();
		for (int i = 0; i < state.Length; i++) {
			state[i].Relay.RestoreAfterSerialization(state[i].WasAttached);
		}
	}

	private static bool OnWriteTraderDataPrefix(MediumSatelliteDish __instance, StackAddress memory) =>
		SyntheticCommsContactHelper.HandleWriteTraderDataPrefix(__instance, memory);

	private static bool OnWriteTraderTradeDataPrefix(MediumSatelliteDish __instance) =>
		SyntheticCommsContactHelper.HasTraderDataInstance(__instance);

	private sealed class RelayRegistration : IDisposable {
		private GeostationaryRelay _relay;

		public RelayRegistration(GeostationaryRelay relay) => _relay = relay;

		public void Dispose() {
			GeostationaryRelay relay = _relay;
			_relay = null;
			if (relay == null) {
				return;
			}
			lock (Gate) {
				Relays.Remove(relay);
				if (Relays.Count == 0) {
					UnpatchAll();
				}
			}
		}

		private static void UnpatchAll() {
			if (_patchedHarmony == null) {
				return;
			}
			for (int i = 0; i < AppliedPatches.Count; i++) {
				try {
					_patchedHarmony.Unpatch(AppliedPatches[i].Target, AppliedPatches[i].Patch);
				} catch {
					// Ignore if already unpatched by Harmony.UnpatchSelf().
				}
			}
			AppliedPatches.Clear();
			_patchedHarmony = null;
		}
	}
}
