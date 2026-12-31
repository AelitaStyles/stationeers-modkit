// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.IO;
using System.Text;

namespace Stationeers.ModKit;

/// <summary>
/// Atomic file-write helpers using unique sibling temporary files and atomic replace/move fallback.
/// </summary>
public static class AtomicFileHelper {
	private static readonly UTF8Encoding Utf8NoBom = new(encoderShouldEmitUTF8Identifier: false);

	/// <summary>Writes <paramref name="content"/> as UTF-8 (without BOM) atomically to <paramref name="targetPath"/>.</summary>
	public static void WriteAtomicUtf8(string targetPath, string content) {
		WriteAtomic(targetPath, tmp => File.WriteAllText(tmp, content ?? string.Empty, Utf8NoBom));
	}

	/// <summary>Writes <paramref name="data"/> atomically to <paramref name="targetPath"/>.</summary>
	public static void WriteAtomicBytes(string targetPath, byte[] data, bool tolerateConcurrentLock = false) {
		WriteAtomic(targetPath, tmp => File.WriteAllBytes(tmp, data ?? Array.Empty<byte>()), tolerateConcurrentLock);
	}

	/// <summary>
	/// Executes <paramref name="writeTempFile"/> against a unique sibling temporary path and
	/// atomically commits the result onto <paramref name="targetPath"/>.
	/// </summary>
	public static void WriteAtomic(
		string targetPath,
		Action<string> writeTempFile,
		bool tolerateConcurrentLock = false
	) {
		if (string.IsNullOrWhiteSpace(targetPath)) {
			throw new ArgumentException("Target path must not be null or empty.", nameof(targetPath));
		}
		if (writeTempFile == null) {
			throw new ArgumentNullException(nameof(writeTempFile));
		}

		string dir = Path.GetDirectoryName(targetPath);
		if (!string.IsNullOrEmpty(dir)) {
			Directory.CreateDirectory(dir);
		}

		string tmp = $"{targetPath}.{Guid.NewGuid():N}.tmp";
		try {
			writeTempFile(tmp);
			CommitTempFile(tmp, targetPath, tolerateConcurrentLock);
		} catch {
			TryDeleteQuietly(tmp);
			throw;
		} finally {
			TryDeleteQuietly(tmp);
		}
	}

	/// <summary>Deletes a file quietly without throwing if cleanup fails.</summary>
	public static void TryDeleteQuietly(string path) {
		try {
			if (!string.IsNullOrEmpty(path) && File.Exists(path)) {
				File.Delete(path);
			}
		} catch {
			// Best-effort cleanup of temporary files.
		}
	}

	private static void CommitTempFile(string tmpPath, string targetPath, bool tolerateConcurrentLock) {
		if (!File.Exists(targetPath)) {
			try {
				File.Move(tmpPath, targetPath);
				return;
			} catch (IOException) when (File.Exists(targetPath)) {
				if (tolerateConcurrentLock && new FileInfo(targetPath).Length > 0) {
					return;
				}
			}
		}
		ReplaceFileAtomically(tmpPath, targetPath, tolerateConcurrentLock);
	}

	private static void ReplaceFileAtomically(string tmpPath, string targetPath, bool tolerateConcurrentLock) {
		try {
			File.Replace(tmpPath, targetPath, destinationBackupFileName: null, ignoreMetadataErrors: true);
		} catch (Exception ex) when (ex is PlatformNotSupportedException or FileNotFoundException or IOException or UnauthorizedAccessException) {
			TryFallbackReplace(tmpPath, targetPath, tolerateConcurrentLock);
		}
	}

	private static void TryFallbackReplace(string tmpPath, string targetPath, bool tolerateConcurrentLock) {
		try {
			if (File.Exists(targetPath)) {
				File.Delete(targetPath);
			}
			File.Move(tmpPath, targetPath);
		} catch (Exception ex) when (tolerateConcurrentLock && ex is IOException or UnauthorizedAccessException) {
			// Target may already be loaded by another running instance.
		}
	}
}
