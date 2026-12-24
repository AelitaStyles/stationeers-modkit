// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Collections.Generic;
using Assets.Scripts;
using Assets.Scripts.Atmospherics;
using Assets.Scripts.GridSystem;
using Assets.Scripts.Inventory;
using Assets.Scripts.Objects.Electrical;
using Assets.Scripts.Sound;
using Assets.Scripts.Util;
using UnityEngine;
using UnityEngine.Audio;

namespace Stationeers.ModKit;

/// <summary>
/// Evaluates Stationeers atmospheric pressure attenuation, <c>BlockSound</c> wall occlusion,
/// proximity checks, and shared 3D <see cref="AudioSource"/> / <see cref="AudioLowPassFilter"/>
/// creation for <see cref="PassiveSpeaker"/> voices.
/// </summary>
public static class SpeakerAcousticsHelper {
	/// <summary>Distance (metres) at which spatial speaker audio starts attenuating.</summary>
	public const float MinDistanceMeters = 2.5f;

	/// <summary>Maximum audible distance (metres) for spatial speaker voices.</summary>
	public const float MaxDistanceMeters = 41f;

	/// <summary>Squared proximity distance (~45 m) for streaming audio on nearby speakers.</summary>
	public const float ProximityStreamDistanceSq = 45f * 45f;

	/// <summary>Interval (seconds) between atmospheric pressure and occlusion linecasts.</summary>
	public const float AcousticsIntervalSeconds = 0.15f;

	/// <summary>Local-space offset applied to audio emitter hosts mounted on a Passive Speaker.</summary>
	public static readonly Vector3 SpeakerAudioOffset = new(0f, 0.5f, 0.3f);

	private const float AtmosFullVolumeKpa = 10f;
	private const float OccludedCutoffHz = 950f;
	private const float ClearCutoffHz = 22000f;
	private const float OccludedVolumeScale = 0.45f;

	private static AudioMixer _cachedMixer;
	private static AudioMixerGroup _cachedMasterGroup;

	/// <summary>Default unobstructed low-pass filter cutoff frequency.</summary>
	public const float DefaultCutoffHz = ClearCutoffHz;

	/// <summary>Resolves and caches the game's master audio mixer group, if available.</summary>
	public static AudioMixerGroup ResolveMixerGroup() {
		AudioManager audioMgr = Singleton<AudioManager>.Instance;
		AudioMixer mixer = audioMgr != null ? audioMgr.masterMixer : null;
		if (mixer == null) {
			return null;
		}
		if (_cachedMixer == mixer && _cachedMasterGroup != null) {
			return _cachedMasterGroup;
		}
		AudioMixerGroup[] groups = mixer.FindMatchingGroups("Master");
		_cachedMixer = mixer;
		_cachedMasterGroup = groups != null && groups.Length > 0 ? groups[0] : null;
		return _cachedMasterGroup;
	}

	/// <summary>Creates a child emitter <see cref="GameObject"/> positioned at <see cref="SpeakerAudioOffset"/> on <paramref name="speaker"/>.</summary>
	public static GameObject CreateVoiceHost(PassiveSpeaker speaker, string hostName) {
		if (speaker == null) {
			return null;
		}
		GameObject host = new(hostName);
		host.transform.SetParent(speaker.transform, worldPositionStays: false);
		host.transform.localPosition = SpeakerAudioOffset;
		host.transform.localRotation = Quaternion.identity;
		return host;
	}

	/// <summary>Adds and configures a spatial 3D <see cref="AudioSource"/> wired to the game's Master mixer group.</summary>
	public static AudioSource AddSpatialAudioSource(GameObject host, bool loop) {
		if (host == null) {
			return null;
		}
		AudioSource src = host.AddComponent<AudioSource>();
		src.playOnAwake = false;
		src.loop = loop;
		src.spatialBlend = 1f;
		src.rolloffMode = AudioRolloffMode.Logarithmic;
		src.minDistance = MinDistanceMeters;
		src.maxDistance = MaxDistanceMeters;
		src.dopplerLevel = 0f;
		src.outputAudioMixerGroup = ResolveMixerGroup();
		return src;
	}

	/// <summary>Adds an <see cref="AudioLowPassFilter"/> initialised to <see cref="DefaultCutoffHz"/>.</summary>
	public static AudioLowPassFilter AddLowPassFilter(GameObject host) {
		if (host == null) {
			return null;
		}
		AudioLowPassFilter lpf = host.AddComponent<AudioLowPassFilter>();
		lpf.cutoffFrequency = DefaultCutoffHz;
		return lpf;
	}

	/// <summary>Smoothly interpolates <paramref name="lowPass"/> towards <paramref name="targetCutoffHz"/>.</summary>
	public static void LerpLowPass(AudioLowPassFilter lowPass, float targetCutoffHz) {
		if (lowPass != null) {
			lowPass.cutoffFrequency = Mathf.Lerp(lowPass.cutoffFrequency, targetCutoffHz, 0.25f);
		}
	}

	/// <summary>Updates a looping or streaming <see cref="AudioSource"/> clip, volume, and play/stop state.</summary>
	public static void ApplyAudioLayer(AudioSource src, AudioClip clip, bool play, float volume) {
		if (src == null) {
			return;
		}
		if (!play || clip == null) {
			if (src.isPlaying) {
				src.Stop();
			}
			return;
		}
		src.volume = volume;
		if (src.clip != clip) {
			src.clip = clip;
		}
		if (!src.isPlaying) {
			src.Play();
		}
	}

	/// <summary>Returns <c>true</c> when the local listener is within <paramref name="maxDistanceSq"/> of <paramref name="consolePos"/> or any alive speaker.</summary>
	public static bool IsListenerInRange(Vector3 consolePos, IEnumerable<PassiveSpeaker> speakers, float maxDistanceSq = ProximityStreamDistanceSq) {
		if (GameManager.IsBatchMode) {
			return false;
		}
		Vector3 listenerPos = InventoryManager.ParentPosition;
		if ((consolePos - listenerPos).sqrMagnitude <= maxDistanceSq) {
			return true;
		}
		if (speakers == null) {
			return false;
		}
		foreach (PassiveSpeaker speaker in speakers) {
			if (ThingLifetime.IsAlive(speaker) && (speaker.Position - listenerPos).sqrMagnitude <= maxDistanceSq) {
				return true;
			}
		}
		return false;
	}

	/// <summary>Computes atmospheric + line-of-sight volume multiplier and low-pass cutoff for a speaker.</summary>
	public static void Evaluate(WorldGrid speakerGrid, Vector3 speakerPos, Vector3 listenerPos, out float volumeScale, out float targetCutoffHz) {
		float atmosFactor = SampleAtmosphereFactor(speakerGrid);
		bool occluded = Physics.Linecast(listenerPos, speakerPos, GameAudioSource.OcclusionLayerMask, QueryTriggerInteraction.Ignore);
		volumeScale = atmosFactor * (occluded ? OccludedVolumeScale : 1f);
		targetCutoffHz = occluded ? OccludedCutoffHz : ClearCutoffHz;
	}

	private static float SampleAtmosphereFactor(WorldGrid grid) {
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
