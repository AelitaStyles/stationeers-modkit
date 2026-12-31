// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using Assets.Scripts;
using Assets.Scripts.Sound;
using Assets.Scripts.UI;
using Assets.Scripts.Util;
using UnityEngine;
using UnityEngine.Audio;

namespace Stationeers.ModKit;

/// <summary>
/// Resolves and caches Stationeers' <c>Master</c>, <c>SFX</c>, <c>External</c>, and <c>Occluded</c>
/// <see cref="AudioMixerGroup"/>s so custom audio sources honour volume sliders and occlusion effects.
/// Call <see cref="Reset"/> on world unload to release stale mixer references.
/// </summary>
public static class AudioMixerHelper {
	private static readonly int SfxMixerHash = Animator.StringToHash("SFX");
	private static readonly int MasterMixerHash = Animator.StringToHash("Master");
	private static readonly int ExternalMixerHash = Animator.StringToHash("External");
	private static readonly int OccludedMixerHash = Animator.StringToHash("Occluded");

	private static AudioMixer _cachedMixer;
	private static AudioMixerGroup _master;
	private static AudioMixerGroup _sfx;
	private static AudioMixerGroup _external;
	private static AudioMixerGroup _occluded;

	/// <summary>Master mixer group, or <c>null</c> if unavailable.</summary>
	public static AudioMixerGroup Master {
		get {
			EnsureResolved();
			return _master;
		}
	}

	/// <summary>Primary SFX mixer group (falling back to Master or StatusUpdates output).</summary>
	public static AudioMixerGroup Sfx {
		get {
			EnsureResolved();
			return _sfx;
		}
	}

	/// <summary>External world audio mixer group, or <c>null</c> if unavailable.</summary>
	public static AudioMixerGroup External {
		get {
			EnsureResolved();
			return _external;
		}
	}

	/// <summary>Muffled/occluded mixer group (helmet/vacuum/wall occlusion), or <c>null</c> if unavailable.</summary>
	public static AudioMixerGroup Occluded {
		get {
			EnsureResolved();
			return _occluded;
		}
	}

	/// <summary>
	/// Resolves Stationeers' audio mixer groups if not already cached for the active <see cref="AudioManager"/>.
	/// Returns <c>true</c> once <see cref="Sfx"/> is available.
	/// </summary>
	public static bool EnsureResolved() {
		if (GameManager.IsBatchMode) {
			return false;
		}

		AudioManager audioMgr = Singleton<AudioManager>.Instance;
		AudioMixer mixer = audioMgr != null ? audioMgr.masterMixer : null;
		if (_cachedMixer != null && _cachedMixer == mixer && _sfx != null) {
			return true;
		}

		_cachedMixer = mixer;
		_master = null;
		_sfx = null;
		_external = null;
		_occluded = null;

		ResolveFromAudioManager(audioMgr, mixer);
		if (_sfx == null && StatusUpdates.Instance != null && StatusUpdates.Instance.Audio != null) {
			_sfx = StatusUpdates.Instance.Audio.outputAudioMixerGroup;
		}

		return _sfx != null;
	}

	/// <summary>
	/// Returns the world-space mixer group for <paramref name="occluded"/> playback
	/// (<c>Occluded</c> when occluded, otherwise <c>External</c>, <c>SFX</c>, or <c>Master</c>).
	/// </summary>
	public static AudioMixerGroup ResolveWorldGroup(bool occluded) {
		EnsureResolved();
		if (occluded && _occluded != null) {
			return _occluded;
		}
		return _external ?? _sfx ?? _master;
	}

	/// <summary>Clears cached mixer group references on world unload or plugin shutdown.</summary>
	public static void Reset() {
		_cachedMixer = null;
		_master = null;
		_sfx = null;
		_external = null;
		_occluded = null;
	}

	private static void ResolveFromAudioManager(AudioManager audioMgr, AudioMixer mixer) {
		if (audioMgr != null && audioMgr.MixerGroups != null) {
			audioMgr.MixerGroups.TryGetValue(MasterMixerHash, out _master);
			if (!audioMgr.MixerGroups.TryGetValue(SfxMixerHash, out _sfx)) {
				_sfx = _master;
			}
			audioMgr.MixerGroups.TryGetValue(ExternalMixerHash, out _external);
			audioMgr.MixerGroups.TryGetValue(OccludedMixerHash, out _occluded);
		}

		if (_master == null && mixer != null) {
			AudioMixerGroup[] groups = mixer.FindMatchingGroups("Master");
			if (groups != null && groups.Length > 0) {
				_master = groups[0];
			}
		}

		_sfx ??= _master;
	}
}
