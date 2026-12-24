// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.IO;
using System.Text;
using Assets.Scripts.Serialization;

namespace Stationeers.ModKit;

/// <summary>
/// Helpers for storing mod sidecar files alongside the active Stationeers world save
/// (outside <c>world.xml</c>), including atomic UTF-8 writes and Save As migration.
/// </summary>
public static class WorldSidecarStorage {
	private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

	/// <summary>
	/// Resolves <c>&lt;WorldDir&gt;/&lt;folderName&gt;</c> for the active world save,
	/// returning <c>null</c> when no world save directory is currently loaded.
	/// </summary>
	public static string ResolveDirectory(string folderName) {
		if (string.IsNullOrWhiteSpace(folderName)) {
			return null;
		}
		XmlSaveLoad saveLoad = XmlSaveLoad.Instance;
		string worldDir = saveLoad != null ? saveLoad.CurrentWorldSave?.World?.DirectoryName : null;
		return string.IsNullOrEmpty(worldDir) ? null : Path.Combine(worldDir, folderName);
	}

	/// <summary>
	/// Writes <paramref name="content"/> as UTF-8 (without BOM) atomically via a unique sibling
	/// temporary file followed by atomic replacement.
	/// </summary>
	public static void WriteAtomicUtf8(string targetPath, string content) {
		if (string.IsNullOrWhiteSpace(targetPath)) {
			throw new ArgumentException("Target path must not be null or empty.", nameof(targetPath));
		}
		string dir = Path.GetDirectoryName(targetPath);
		if (!string.IsNullOrEmpty(dir)) {
			Directory.CreateDirectory(dir);
		}

		string tmp = $"{targetPath}.{Guid.NewGuid():N}.tmp";
		try {
			File.WriteAllText(tmp, content ?? string.Empty, Utf8NoBom);
			CommitTempFile(tmp, targetPath);
		} catch {
			TryDeleteQuietly(tmp);
			throw;
		}
	}

	/// <summary>Moves or atomically replaces <paramref name="targetPath"/> with <paramref name="tmpPath"/>.</summary>
	private static void CommitTempFile(string tmpPath, string targetPath) {
		if (!File.Exists(targetPath)) {
			try {
				File.Move(tmpPath, targetPath);
				return;
			} catch (IOException) when (File.Exists(targetPath)) {
				// Target appeared concurrently between File.Exists and File.Move; fall through to atomic replace.
			}
		}
		ReplaceFileAtomically(tmpPath, targetPath);
	}

	/// <summary>Atomically swaps <paramref name="tmpPath"/> over <paramref name="targetPath"/> with delete-and-move fallback.</summary>
	private static void ReplaceFileAtomically(string tmpPath, string targetPath) {
		try {
			File.Replace(tmpPath, targetPath, destinationBackupFileName: null, ignoreMetadataErrors: true);
		} catch (Exception ex) when (ex is PlatformNotSupportedException or FileNotFoundException or IOException) {
			if (File.Exists(targetPath)) {
				File.Delete(targetPath);
			}
			File.Move(tmpPath, targetPath);
		}
	}

	/// <summary>Deletes a leftover temporary file without throwing if cleanup fails.</summary>
	private static void TryDeleteQuietly(string path) {
		try {
			if (File.Exists(path)) {
				File.Delete(path);
			}
		} catch {
			// Best-effort cleanup after failed write.
		}
	}

	/// <summary>
	/// Copies any files matching <paramref name="searchPattern"/> from <paramref name="sourceDir"/>
	/// into <paramref name="destDir"/> when absent in <paramref name="destDir"/> (preserving
	/// untouched sidecar files during Save As).
	/// </summary>
	public static void CopyUntouchedFiles(string sourceDir, string destDir, string searchPattern) {
		if (string.IsNullOrEmpty(sourceDir)
			|| string.IsNullOrEmpty(destDir)
			|| string.IsNullOrWhiteSpace(searchPattern)
			|| IsSameDirectory(sourceDir, destDir)
			|| !Directory.Exists(sourceDir)) {
			return;
		}
		Directory.CreateDirectory(destDir);
		string[] files = Directory.GetFiles(sourceDir, searchPattern);
		for (int i = 0; i < files.Length; i++) {
			string dest = Path.Combine(destDir, Path.GetFileName(files[i]));
			if (!File.Exists(dest)) {
				File.Copy(files[i], dest, overwrite: false);
			}
		}
	}

	/// <summary>Returns <c>true</c> when two directory paths resolve to the same canonical path.</summary>
	private static bool IsSameDirectory(string pathA, string pathB) {
		string normA = Path.GetFullPath(pathA).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		string normB = Path.GetFullPath(pathB).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		StringComparison comparison = Environment.OSVersion.Platform == PlatformID.Unix
			? StringComparison.Ordinal
			: StringComparison.OrdinalIgnoreCase;
		return string.Equals(normA, normB, comparison);
	}
}
