// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using Assets.Scripts;
using Assets.Scripts.Networking;
using Assets.Scripts.Objects;
using Assets.Scripts.Objects.Electrical;
using Assets.Scripts.Serialization;
using Stationeers.ModKit;
using Xunit;

namespace Stationeers.ModKit.Tests;

/// <summary>
/// Unit tests for <see cref="WorldSidecarStorage"/> and <see cref="FabricatorFirmwareTracker{TFabricator}"/>.
/// </summary>
public sealed class StorageAndFirmwareTests : IDisposable {
	private readonly string _tempRoot;

	public StorageAndFirmwareTests() {
		_tempRoot = Path.Combine(Path.GetTempPath(), $"ModKitTests_{Guid.NewGuid():N}");
		Directory.CreateDirectory(_tempRoot);
	}

	public void Dispose() {
		XmlSaveLoad.Instance = null;
		GameManager.IsBatchMode = false;
		NetworkManager.IsClient = false;
		NetworkManager.IsServer = false;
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

		// Same directory and null/blank patterns are safe no-ops.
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

	[Fact]
	public void FabricatorTracker_SanitisesDurationsAndEnforcesDeadlines() {
		Assert.Equal(0f, FabricatorFirmwareTracker<SimpleFabricatorBase>.SanitiseDuration(-5f));
		Assert.Equal(0f, FabricatorFirmwareTracker<SimpleFabricatorBase>.SanitiseDuration(float.NaN));
		Assert.Equal(0f, FabricatorFirmwareTracker<SimpleFabricatorBase>.SanitiseDuration(float.PositiveInfinity));
		Assert.Equal(3600f, FabricatorFirmwareTracker<SimpleFabricatorBase>.SanitiseDuration(999999f));
		Assert.Equal(4.5f, FabricatorFirmwareTracker<SimpleFabricatorBase>.SanitiseDuration(4.5f));

		long start = 1_000_000L;
		long deadline = FabricatorFirmwareTracker<SimpleFabricatorBase>.ComputeDeadlineTicks(start, 4f);
		Assert.True(deadline > start);
	}

	[Fact]
	public void FabricatorTracker_StartFlashHandlesActiveCoroutineExpiryAndSelfHeal() {
		GameManager.IsBatchMode = true;
		var tracker = new FabricatorFirmwareTracker<SimpleFabricatorBase>("TestFw");
		var fab = new SimpleFabricatorBase { ReferenceId = 9001L, isActiveAndEnabled = true };
		Thing.Register(9001L, fab);

		try {
			int broadcastCount = 0;
			int unlockCount = 0;
			tracker.StartFlash(fab, 5f, "FIRMWARE", verified: true, () => broadcastCount++, _ => unlockCount++);

			Assert.Equal(1, broadcastCount);
			Assert.True(tracker.IsFlashing(9001L));
			Assert.False(tracker.IsUnlocked(9001L));
			Assert.NotNull(fab.LastCoroutine);

			// Duplicate flash while active is ignored.
			tracker.StartFlash(fab, 5f, "FIRMWARE", verified: true, () => broadcastCount++, _ => unlockCount++);
			Assert.Equal(1, broadcastCount);

			// Expired tick automatically clears the flashing entry.
			long farFuture = Stopwatch.GetTimestamp() + (long)(30.0 * Stopwatch.Frequency);
			Assert.False(tracker.IsFlashingAtTick(9001L, farFuture));
			Assert.False(tracker.IsFlashing(9001L));

			// Coroutine completion unlocks once and yields a real-time wait.
			Assert.True(fab.LastCoroutine.MoveNext());
			Assert.IsType<UnityEngine.WaitForSecondsRealtime>(fab.LastCoroutine.Current);
			Assert.False(fab.LastCoroutine.MoveNext());
			Assert.True(tracker.IsUnlocked(9001L));
			Assert.Equal(1, unlockCount);
			Assert.True(fab.NeedsValidate);
			Assert.Equal(1, fab.RefreshCount);
		} finally {
			Thing.Unregister(9001L);
		}
	}

	[Fact]
	public void FabricatorTracker_CoroutineRejectionAndInactiveSelfHealCleanly() {
		GameManager.IsBatchMode = true;
		var tracker = new FabricatorFirmwareTracker<SimpleFabricatorBase>("TestFw");
		var fab = new SimpleFabricatorBase {
			ReferenceId = 9002L,
			isActiveAndEnabled = true,
			ThrowOnStartCoroutine = true
		};
		Thing.Register(9002L, fab);

		try {
			int unlocked = 0;
			tracker.StartFlash(fab, 5f, "FIRMWARE", verified: false, onUnlocked: _ => unlocked++);

			Assert.False(tracker.IsFlashing(9002L));
			Assert.True(tracker.IsUnlocked(9002L));
			Assert.Equal(1, unlocked);

			tracker.Remove(9002L);
			Assert.False(tracker.IsUnlocked(9002L));
		} finally {
			Thing.Unregister(9002L);
		}
	}

	[Fact]
	public void FabricatorTracker_DeactivatedMidFlashEvictsStaleFlashingState() {
		GameManager.IsBatchMode = true;
		var tracker = new FabricatorFirmwareTracker<SimpleFabricatorBase>("TestFw");
		var fab = new SimpleFabricatorBase { ReferenceId = 9003L, isActiveAndEnabled = true };
		Thing.Register(9003L, fab);

		try {
			tracker.StartFlash(fab, 5f, "FIRMWARE", verified: true);
			Assert.True(tracker.IsFlashing(9003L));

			fab.isActiveAndEnabled = false;
			Assert.False(tracker.IsFlashing(9003L));

			tracker.ClearSessionState();
			Assert.False(tracker.IsFlashing(9003L));
		} finally {
			Thing.Unregister(9003L);
		}
	}
}
