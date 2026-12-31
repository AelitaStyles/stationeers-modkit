// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.IO;
using Assets.Scripts.Serialization;

namespace Stationeers.ModKit;

/// <summary>
/// Helpers for storing mod sidecar files alongside the active Stationeers world save
/// (outside <c>world.xml</c>), including atomic UTF-8 writes and Save As migration.
/// </summary>
public static class WorldSidecarStorage {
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
	public static void WriteAtomicUtf8(string targetPath, string content) =>
		AtomicFileHelper.WriteAtomicUtf8(targetPath, content);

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

	private static bool IsSameDirectory(string pathA, string pathB) {
		string normA = Path.GetFullPath(pathA).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		string normB = Path.GetFullPath(pathB).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
		StringComparison comparison = Environment.OSVersion.Platform == PlatformID.Unix
			? StringComparison.Ordinal
			: StringComparison.OrdinalIgnoreCase;
		return string.Equals(normA, normB, comparison);
	}
}
