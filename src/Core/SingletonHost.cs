// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using UnityEngine;

namespace Stationeers.ModKit;

/// <summary>
/// Manages a lazy persistent <see cref="MonoBehaviour"/> singleton hosted on a
/// <see cref="Object.DontDestroyOnLoad"/> <see cref="GameObject"/>.
/// </summary>
public sealed class SingletonHost<T> where T : MonoBehaviour {
	private readonly string _objectName;
	private readonly HideFlags _hideFlags;
	private T _instance;

	/// <summary>
	/// Creates a host tracker that will instantiate a persistent <see cref="GameObject"/>
	/// named <paramref name="objectName"/> when first requested.
	/// </summary>
	public SingletonHost(string objectName, HideFlags hideFlags = HideFlags.None) {
		_objectName = string.IsNullOrEmpty(objectName) ? typeof(T).Name : objectName;
		_hideFlags = hideFlags;
	}

	/// <summary>
	/// Currently alive host instance, or <c>null</c> if not created or destroyed.
	/// </summary>
	public T Instance => _instance != null ? _instance : null;

	/// <summary>
	/// Returns <c>true</c> when a host instance is currently alive.
	/// </summary>
	public bool IsAlive => _instance != null;

	/// <summary>
	/// Returns the existing host instance, creating and persisting a new <see cref="GameObject"/> if needed.
	/// </summary>
	public T GetOrCreate() {
		if (_instance != null) {
			return _instance;
		}
		GameObject host = new(_objectName);
		if (_hideFlags != HideFlags.None) {
			host.hideFlags = _hideFlags;
		}
		Object.DontDestroyOnLoad(host);
		_instance = host.AddComponent<T>();
		return _instance;
	}

	/// <summary>
	/// Destroys the hosted <see cref="GameObject"/> if alive and clears the cached reference.
	/// </summary>
	public void Destroy() {
		if (_instance != null) {
			Object.Destroy(_instance.gameObject);
		}
		_instance = null;
	}

	/// <summary>
	/// Clears the cached reference when <paramref name="destroyed"/> is torn down externally.
	/// </summary>
	public void NotifyDestroyed(T destroyed) {
		if (ReferenceEquals(_instance, destroyed)) {
			_instance = null;
		}
	}
}
