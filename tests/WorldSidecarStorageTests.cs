// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.IO;
using System.Text;
using Assets.Scripts.Serialization;
using Xunit;

namespace Stationeers.ModKit.Tests;

/// <summary>
/// Unit tests for <see cref="WorldSidecarStorage"/>.
/// </summary>
public sealed class WorldSidecarStorageTests : IDisposable {
	private readonly string _tempRoot;

	public WorldSidecarStorageTests() {
		_tempRoot = Path.Combine(Path.GetTempPath(), $"ModKitTests_{Guid.NewGuid():N}");
		Directory.CreateDirectory(_tempRoot);
	}

	public void Dispose() {
		XmlSaveLoad.Instance = null;
		try {
			if (Directory.Exists(_tempRoot)) {
				Directory.Delete(_tempRoot, recursive: true);
			}
		} catch {
			// Best-effort temp cleanup.
		}
	}

	[Fact]
	public void WriteAtomicUtf8_CreatesAndOverwritesWithoutBomOrTempFiles() {
		string target = Path.Combine(_tempRoot, "nested", "notes.md");

		WorldSidecarStorage.WriteAtomicUtf8(target, "Hello, Europa!");
		byte[] bytes = File.ReadAllBytes(target);
		Assert.Equal("Hello, Europa!", Encoding.UTF8.GetString(bytes));
		Assert.False(bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF);

		WorldSidecarStorage.WriteAtomicUtf8(target, "Updated content");
		Assert.Equal("Updated content", File.ReadAllText(target, Encoding.UTF8));
		Assert.Empty(Directory.GetFiles(Path.GetDirectoryName(target), "*.tmp"));
	}

	[Fact]
	public void WriteAtomicUtf8_ThrowsOnBlankPathAndWritesEmptyForNullContent() {
		Assert.Throws<ArgumentException>(() => WorldSidecarStorage.WriteAtomicUtf8("   ", "data"));

		string target = Path.Combine(_tempRoot, "empty.txt");
		WorldSidecarStorage.WriteAtomicUtf8(target, null);
		Assert.Equal(string.Empty, File.ReadAllText(target, Encoding.UTF8));
	}

	[Fact]
	public void CopyUntouchedFiles_CopiesMissingAndPreservesExisting() {
		string src = Path.Combine(_tempRoot, "world_a");
		string dst = Path.Combine(_tempRoot, "world_b");
		Directory.CreateDirectory(src);
		Directory.CreateDirectory(dst);

		File.WriteAllText(Path.Combine(src, "a.json"), "from-a");
		File.WriteAllText(Path.Combine(src, "b.json"), "from-a-b");
		File.WriteAllText(Path.Combine(src, "ignore.txt"), "skip");
		File.WriteAllText(Path.Combine(dst, "b.json"), "modified-in-b");

		WorldSidecarStorage.CopyUntouchedFiles(src, dst, "*.json");

		Assert.Equal("from-a", File.ReadAllText(Path.Combine(dst, "a.json")));
		Assert.Equal("modified-in-b", File.ReadAllText(Path.Combine(dst, "b.json")));
		Assert.False(File.Exists(Path.Combine(dst, "ignore.txt")));

		WorldSidecarStorage.CopyUntouchedFiles(src, src, "*.json");
		WorldSidecarStorage.CopyUntouchedFiles(src, dst, null);
		WorldSidecarStorage.CopyUntouchedFiles(Path.Combine(_tempRoot, "missing"), dst, "*.json");
	}

	[Fact]
	public void ResolveDirectory_CombinesWorldDirectoryWithFolderName() {
		XmlSaveLoad.Instance = null;
		Assert.Null(WorldSidecarStorage.ResolveDirectory("pc_vfs"));

		XmlSaveLoad.Instance = new XmlSaveLoad {
			CurrentWorldSave = new WorldSaveStub {
				World = new WorldDirectoryStub { DirectoryName = _tempRoot }
			}
		};
		Assert.Equal(Path.Combine(_tempRoot, "pc_vfs"), WorldSidecarStorage.ResolveDirectory("pc_vfs"));
		Assert.Null(WorldSidecarStorage.ResolveDirectory("  "));
	}
}
