// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Stationeers.ModKit;

/// <summary>
/// Headless-safe 3D one-shot spatial audio playback (routed through Stationeers' Master mixer
/// group) and Unity asset disposal helpers.
/// </summary>
public static class SpatialAudioHelper {

	/// <summary>Plays a single 3D audio clip at <paramref name="position"/> with optional pitch jitter.</summary>
	public static void PlayOneShot(
		AudioClip clip,
		Vector3 position,
		float volume,
		float minDistance = 1.5f,
		float maxDistance = 16f,
		float pitchMin = 1f,
		float pitchMax = 1f,
		string objectName = "ModKit_Sfx"
	) {
		if (GameManager.IsBatchMode || clip == null || volume <= 0.01f) {
			return;
		}

		GameObject go = new(objectName);
		go.transform.position = position;

		AudioSource src = go.AddComponent<AudioSource>();
		src.clip = clip;
		src.spatialBlend = 1f;
		src.minDistance = minDistance;
		src.maxDistance = maxDistance;
		src.volume = volume;
		src.outputAudioMixerGroup = SpeakerAcousticsHelper.ResolveMixerGroup();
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
		string objectName = "ModKit_Sfx"
	) {
		if (GameManager.IsBatchMode || clips == null || clips.Length == 0 || volume <= 0.01f) {
			return;
		}

		int start = Random.Range(0, clips.Length);
		for (int i = 0; i < clips.Length; i++) {
			AudioClip clip = clips[(start + i) % clips.Length];
			if (clip != null) {
				PlayOneShot(clip, position, volume, minDistance, maxDistance, pitchMin, pitchMax, objectName);
				return;
			}
		}
	}

	/// <summary>Destroys a Unity <see cref="Object"/> asset if non-null and clears the reference.</summary>
	public static void DestroyAsset<T>(ref T asset) where T : Object {
		if (asset != null) {
			Object.Destroy(asset);
			asset = null;
		}
	}
}
