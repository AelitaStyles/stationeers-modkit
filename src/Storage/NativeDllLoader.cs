// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using System.Runtime.InteropServices;

namespace Stationeers.ModKit;

/// <summary>
/// Extracts embedded Windows x64 native DLLs (raw or gzip-compressed) into a versioned cache
/// directory using atomic file moves and loads them in dependency order via <c>LoadLibraryW</c>.
/// </summary>
public static class NativeDllLoader {
	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern IntPtr LoadLibraryW(string lpLibFileName);

	/// <summary>
	/// Extracts and loads each DLL in <paramref name="dllNamesInLoadOrder"/> from
	/// <paramref name="assembly"/>'s embedded resources (prefixed by <paramref name="resourcePrefix"/>)
	/// into <paramref name="cacheDirectory"/>. Returns <c>false</c> on non-Windows-x64 platforms
	/// or if any extraction or <c>LoadLibraryW</c> call fails.
	/// </summary>
	public static bool TryLoadEmbedded(
		Assembly assembly,
		string resourcePrefix,
		string cacheDirectory,
		IReadOnlyList<string> dllNamesInLoadOrder,
		bool gzipCompressed = false,
		Action<string> logWarning = null
	) {
		if (!IsValidLoadRequest(assembly, cacheDirectory, dllNamesInLoadOrder)) {
			return false;
		}

		try {
			Directory.CreateDirectory(cacheDirectory);
			return ExtractAll(assembly, resourcePrefix ?? string.Empty, cacheDirectory, dllNamesInLoadOrder, gzipCompressed, logWarning)
				&& LoadAll(cacheDirectory, dllNamesInLoadOrder, logWarning);
		} catch (Exception ex) {
			logWarning?.Invoke($"Could not initialise native libraries in '{cacheDirectory}': {ex.Message}");
			return false;
		}
	}

	private static bool IsValidLoadRequest(Assembly assembly, string cacheDirectory, IReadOnlyList<string> dllNames) =>
		Environment.Is64BitProcess
		&& Environment.OSVersion.Platform == PlatformID.Win32NT
		&& assembly != null
		&& !string.IsNullOrWhiteSpace(cacheDirectory)
		&& dllNames != null
		&& dllNames.Count > 0;

	private static bool ExtractAll(
		Assembly assembly,
		string prefix,
		string cacheDirectory,
		IReadOnlyList<string> dllNames,
		bool gzipCompressed,
		Action<string> logWarning
	) {
		string suffix = gzipCompressed ? ".gz" : string.Empty;
		for (int i = 0; i < dllNames.Count; i++) {
			string dllName = dllNames[i];
			if (string.IsNullOrWhiteSpace(dllName)) {
				return false;
			}
			string targetPath = Path.Combine(cacheDirectory, dllName);
			if (!ExtractResourceIfNeeded(assembly, prefix + dllName + suffix, targetPath, gzipCompressed, logWarning)) {
				return false;
			}
		}
		return true;
	}

	private static bool LoadAll(string cacheDirectory, IReadOnlyList<string> dllNames, Action<string> logWarning) {
		for (int i = 0; i < dllNames.Count; i++) {
			string dllName = dllNames[i];
			if (!TryLoadLibrary(Path.Combine(cacheDirectory, dllName), dllName, logWarning)) {
				return false;
			}
		}
		return true;
	}

	private static bool TryLoadLibrary(string path, string displayName, Action<string> logWarning) {
		if (LoadLibraryW(path) != IntPtr.Zero) {
			return true;
		}
		logWarning?.Invoke($"Failed to load native {displayName} (Win32 error {Marshal.GetLastWin32Error()}).");
		return false;
	}

	private static bool ExtractResourceIfNeeded(
		Assembly assembly,
		string resourceName,
		string targetPath,
		bool gzipCompressed,
		Action<string> logWarning
	) {
		if (gzipCompressed && File.Exists(targetPath) && new FileInfo(targetPath).Length > 0) {
			return true;
		}

		using Stream stream = assembly.GetManifestResourceStream(resourceName);
		if (stream == null) {
			logWarning?.Invoke($"Missing embedded native resource: {resourceName}");
			return false;
		}

		if (!gzipCompressed && File.Exists(targetPath) && new FileInfo(targetPath).Length == stream.Length) {
			return true;
		}

		string tmp = $"{targetPath}.{Guid.NewGuid():N}.tmp";
		try {
			WriteStreamToFile(stream, tmp, gzipCompressed);
			CommitAtomicReplace(tmp, targetPath);
		} finally {
			TryDeleteQuietly(tmp);
		}
		return true;
	}

	private static void WriteStreamToFile(Stream source, string destinationPath, bool gzipCompressed) {
		using FileStream fs = new(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None);
		if (gzipCompressed) {
			using GZipStream gz = new(source, CompressionMode.Decompress);
			gz.CopyTo(fs);
		} else {
			source.CopyTo(fs);
		}
	}

	private static void CommitAtomicReplace(string tmpPath, string targetPath) {
		if (!File.Exists(targetPath)) {
			try {
				File.Move(tmpPath, targetPath);
				return;
			} catch (IOException) when (File.Exists(targetPath) && new FileInfo(targetPath).Length > 0) {
				// Another process committed the DLL concurrently.
				return;
			}
		}

		try {
			File.Replace(tmpPath, targetPath, destinationBackupFileName: null, ignoreMetadataErrors: true);
		} catch (Exception ex) when (ex is PlatformNotSupportedException or IOException or UnauthorizedAccessException) {
			TryFallbackReplace(tmpPath, targetPath);
		}
	}

	private static void TryFallbackReplace(string tmpPath, string targetPath) {
		try {
			File.Delete(targetPath);
			File.Move(tmpPath, targetPath);
		} catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) {
			// Target may already be loaded by another running instance; let LoadLibraryW validate it.
		}
	}

	private static void TryDeleteQuietly(string path) {
		try {
			if (File.Exists(path)) {
				File.Delete(path);
			}
		} catch {
			// Best-effort cleanup of temporary extraction files.
		}
	}
}
