// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts.GridSystem;
using Assets.Scripts.Inventory;
using Assets.Scripts.Serialization;
using UnityEngine;
using UnityEngine.Audio;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Stationeers.ModKit;

/// <summary>
/// Configuration options for <see cref="SpatialAudioHelper.CreateLoopingSource"/>.
/// </summary>
public sealed class SpatialAudioOptions {
	/// <summary>Distance (metres) at which spatial attenuation starts.</summary>
	public float MinDistance { get; set; } = 1.5f;

	/// <summary>Maximum audible distance (metres).</summary>
	public float MaxDistance { get; set; } = 16f;

	/// <summary>Initial playback volume (<c>0..1</c>).</summary>
	public float Volume { get; set; } = 1f;

	/// <summary>Optional explicit mixer group (falls back to world external group when null).</summary>
	public AudioMixerGroup MixerGroup { get; set; }

	/// <summary>Optional local offset relative to the parent transform.</summary>
	public Vector3 LocalPosition { get; set; }

	/// <summary>Creates a standard 3D looping audio option set.</summary>
	public static SpatialAudioOptions CreateDefault(float minDistance = 1.5f, float maxDistance = 16f, float volume = 1f) => new() {
		MinDistance = minDistance,
		MaxDistance = maxDistance,
		Volume = volume,
		LocalPosition = Vector3.zero
	};
}

/// <summary>
/// Headless-safe 3D one-shot spatial audio playback (with optional atmospheric pressure attenuation,
/// wall occlusion, and Stationeers mixer routing) and spatial <see cref="AudioSource"/> configuration helpers.
/// </summary>
public static class SpatialAudioHelper {
	/// <summary>
	/// Creates a child <see cref="GameObject"/> under <paramref name="parent"/> with a configured
	/// looping 3D <see cref="AudioSource"/>. Returns <c>null</c> in headless mode.
	/// </summary>
	public static AudioSource CreateLoopingSource(
		Transform parent,
		string name,
		SpatialAudioOptions options,
		AudioClip clip = null
	) {
		if (ModRuntime.IsHeadless) {
			return null;
		}
		GameObject go = new(string.IsNullOrEmpty(name) ? "ModKit_LoopSfx" : name);
		if (parent != null) {
			go.transform.SetParent(parent, worldPositionStays: false);
			go.transform.localPosition = options.LocalPosition;
			go.transform.localRotation = Quaternion.identity;
		} else {
			go.transform.position = options.LocalPosition;
		}

		float minDist = options.MinDistance > 0f ? options.MinDistance : 1.5f;
		float maxDist = options.MaxDistance > minDist ? options.MaxDistance : minDist + 10f;
		AudioSource src = ConfigureSpatialSource(
			go.AddComponent<AudioSource>(),
			minDist,
			maxDist,
			loop: true,
			mixerGroup: options.MixerGroup ?? AudioMixerHelper.ResolveWorldGroup(occluded: false)
		);
		src.volume = options.Volume;
		src.clip = clip;
		return src;
	}
	/// <summary>
	/// Configures common 3D spatial properties on <paramref name="source"/> (logarithmic rolloff,
	/// distance bounds, zero Doppler, play-on-awake disabled, loop flag, and optional mixer group).
	/// </summary>
	public static AudioSource ConfigureSpatialSource(
		AudioSource source,
		float minDistance = 1.5f,
		float maxDistance = 16f,
		bool loop = false,
		AudioMixerGroup mixerGroup = null
	) {
		if (source == null) {
			return null;
		}
		source.playOnAwake = false;
		source.loop = loop;
		source.spatialBlend = 1f;
		source.rolloffMode = AudioRolloffMode.Logarithmic;
		source.minDistance = minDistance;
		source.maxDistance = maxDistance;
		source.dopplerLevel = 0f;
		if (mixerGroup != null) {
			source.outputAudioMixerGroup = mixerGroup;
		}
		return source;
	}

	/// <summary>Plays a single 3D audio clip at <paramref name="position"/> with optional pitch jitter and mixer routing.</summary>
	public static void PlayOneShot(
		AudioClip clip,
		Vector3 position,
		float volume,
		float minDistance = 1.5f,
		float maxDistance = 16f,
		float pitchMin = 1f,
		float pitchMax = 1f,
		string objectName = "ModKit_Sfx",
		AudioMixerGroup mixerGroup = null
	) {
		if (ModRuntime.IsHeadless || clip == null || volume <= 0.01f) {
			return;
		}

		GameObject go = new(objectName);
		go.transform.position = position;

		AudioSource src = ConfigureSpatialSource(
			go.AddComponent<AudioSource>(),
			minDistance,
			maxDistance,
			loop: false,
			mixerGroup: mixerGroup ?? AudioMixerHelper.ResolveWorldGroup(occluded: false)
		);
		src.clip = clip;
		src.volume = volume;
		src.pitch = pitchMax > pitchMin ? Random.Range(pitchMin, pitchMax) : pitchMin;
		src.Play();

		float duration = src.pitch > 0.01f ? clip.length / src.pitch : clip.length;
		Object.Destroy(go, duration + 0.15f);
	}

	/// <summary>Picks a random non-null clip from <paramref name="clips"/> and plays it in 3D space.</summary>
	public static void PlayRandom(
		AudioClip[] clips,
		Vector3 position,
		float volume,
		float minDistance = 1.5f,
		float maxDistance = 16f,
		float pitchMin = 1f,
		float pitchMax = 1f,
		string objectName = "ModKit_Sfx",
		AudioMixerGroup mixerGroup = null
	) {
		AudioClip clip = PickRandomClip(clips);
		if (clip != null) {
			PlayOneShot(clip, position, volume, minDistance, maxDistance, pitchMin, pitchMax, objectName, mixerGroup);
		}
	}

	/// <summary>
	/// Plays a 3D world-space one-shot clip at <paramref name="position"/> with world-audio readiness gating,
	/// distance culling, Stationeers atmospheric attenuation, wall occlusion, and <c>External</c>/<c>Occluded</c>
	/// mixer routing. Returns <c>true</c> when playback started.
	/// </summary>
	public static bool PlayWorldOneShot(
		AudioClip clip,
		Vector3 position,
		float baseVolume,
		float minDistance = 1.5f,
		float maxDistance = 16f,
		float pitchMin = 1f,
		float pitchMax = 1f,
		string objectName = "ModKit_Sfx"
	) {
		if (ModRuntime.IsHeadless
			|| clip == null
			|| baseVolume <= 0.01f
			|| !XmlSaveLoad.IsReadyToPlayWorldAudio) {
			return false;
		}

		Vector3 listenerPos = InventoryManager.ParentPosition;
		if ((position - listenerPos).sqrMagnitude > maxDistance * maxDistance) {
			return false;
		}

		WorldAcoustics.Evaluate(
			new WorldGrid(position),
			position,
			listenerPos,
			out float atmosScale,
			out float cutoffHz
		);
		float volume = baseVolume * atmosScale;
		if (volume <= 0.01f) {
			return false;
		}

		bool occluded = cutoffHz < WorldAcoustics.DefaultCutoffHz;
		AudioMixerGroup mixerGroup = AudioMixerHelper.ResolveWorldGroup(occluded);
		PlayOneShot(clip, position, volume, minDistance, maxDistance, pitchMin, pitchMax, objectName, mixerGroup);
		return true;
	}

	private static AudioClip PickRandomClip(AudioClip[] clips) {
		if (clips == null || clips.Length == 0) {
			return null;
		}

		int start = Random.Range(0, clips.Length);
		for (int i = 0; i < clips.Length; i++) {
			AudioClip clip = clips[(start + i) % clips.Length];
			if (clip != null) {
				return clip;
			}
		}
		return null;
	}
}
