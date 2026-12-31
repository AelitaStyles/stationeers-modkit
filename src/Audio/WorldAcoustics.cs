// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Atmospherics;
using Assets.Scripts.GridSystem;
using Assets.Scripts.Sound;
using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Evaluates Stationeers atmospheric pressure attenuation and <c>BlockSound</c> wall occlusion
/// between a world sound source and a listener.
/// </summary>
public static class WorldAcoustics {
	private const float AtmosFullVolumeKpa = 10f;
	private const float OccludedCutoffHz = 950f;
	private const float ClearCutoffHz = 22000f;
	private const float OccludedVolumeScale = 0.45f;

	/// <summary>Default unobstructed low-pass filter cutoff frequency.</summary>
	public const float DefaultCutoffHz = ClearCutoffHz;

	/// <summary>
	/// Computes the atmospheric and line-of-sight volume multiplier and target low-pass cutoff
	/// between <paramref name="sourcePos"/> and <paramref name="listenerPos"/>.
	/// </summary>
	public static void Evaluate(
		WorldGrid sourceGrid,
		Vector3 sourcePos,
		Vector3 listenerPos,
		out float volumeScale,
		out float targetCutoffHz
	) {
		float atmosFactor = SampleAtmosphereFactor(sourceGrid);
		bool occluded = Physics.Linecast(listenerPos, sourcePos, GameAudioSource.OcclusionLayerMask, QueryTriggerInteraction.Ignore);
		volumeScale = atmosFactor * (occluded ? OccludedVolumeScale : 1f);
		targetCutoffHz = occluded ? OccludedCutoffHz : ClearCutoffHz;
	}

	/// <summary>
	/// Samples the normalised atmospheric pressure transmission factor (<c>0..1</c>) at <paramref name="grid"/>.
	/// </summary>
	public static float SampleAtmosphereFactor(WorldGrid grid) {
		GridController world = GridController.World;
		if (world == null || world.AtmosphericsController == null) {
			return 0f;
		}
		Atmosphere atmos = world.AtmosphericsController.SampleGlobalAtmosphere(grid);
		if (atmos == null) {
			return 0f;
		}
		return Mathf.Clamp01(atmos.PressureGassesAndLiquids.ToFloat() / AtmosFullVolumeKpa);
	}
}
