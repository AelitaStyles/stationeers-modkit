// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace UnityEngine {
	/// <summary>
	/// Minimal UnityEngine.Object stub replicating Unity's overloaded null-equality for standalone unit tests.
	/// </summary>
	public class Object {
		public bool IsDestroyed { get; set; }

		[SuppressMessage(
			"Major Code Smell",
			"S3875:The '==' operator should not be overloaded on reference types",
			Justification = "Replicates UnityEngine.Object's overloaded null-equality for destroyed objects in standalone unit tests."
		)]
		public static bool operator ==(Object a, Object b) {
			bool aNull = ReferenceEquals(a, null) || a.IsDestroyed;
			bool bNull = ReferenceEquals(b, null) || b.IsDestroyed;
			if (aNull && bNull) return true;
			if (aNull || bNull) return false;
			return ReferenceEquals(a, b);
		}

		public static bool operator !=(Object a, Object b) => !(a == b);

		public override bool Equals(object obj) => obj is Object other && this == other;

		public override int GetHashCode() => RuntimeHelpers.GetHashCode(this);
	}

	public struct Vector2 {
		public float x, y;
	}

	public struct Vector3 {
		public float x, y, z;
		public float sqrMagnitude => x * x + y * y + z * z;
		public static Vector3 operator -(Vector3 a, Vector3 b) => new() { x = a.x - b.x, y = a.y - b.y, z = a.z - b.z };
		public static float Dot(Vector3 a, Vector3 b) => a.x * b.x + a.y * b.y + a.z * b.z;
	}

	public static class Input {
		public static Vector2 mouseScrollDelta { get; set; }
	}

	public static class Mathf {
		public static float Abs(float value) => Math.Abs(value);
	}

	public class Transform : Object {
		public Vector3 position { get; set; }
		public Vector3 forward { get; set; }
	}

	public class Camera : Object {
		public static Camera main { get; set; }
		public Transform transform { get; set; } = new();
	}

	public sealed class WaitForSecondsRealtime {
		public float WaitTime { get; }
		public WaitForSecondsRealtime(float time) => WaitTime = time;
	}
}

namespace Assets.Scripts {
	/// <summary>
	/// Minimal Stationeers WorldManager stub for standalone ModLifecycle Harmony wiring tests.
	/// </summary>
	public static class WorldManager {
		public static void ClearWorld() {
			// Intentional no-op stub; Harmony lifecycle tests attach postfixes to this method.
		}

		public static void BeforeLoadDataFiles() {
			// Intentional no-op stub; Harmony lifecycle tests attach prefixes to this method.
		}

		public static void AfterLoadDataFiles() {
			// Intentional no-op stub; Harmony lifecycle tests attach postfixes to this method.
		}
	}

	public static class GameManager {
		public static bool IsBatchMode { get; set; }
		public static bool RunSimulation { get; set; }
	}

	public static class KeyManager {
		public static bool GetButton(KeyMap key) => false;
	}

	public enum KeyMap {
		QuantityModifier
	}
}

[SuppressMessage(
	"Major Code Smell",
	"S3903:Types should be defined in named namespaces",
	Justification = "Matches Stationeers' global-namespace PassiveTooltip struct in standalone unit tests."
)]
public struct PassiveTooltip {
	public string Extended { get; set; }
}

[SuppressMessage(
	"Major Code Smell",
	"S3903:Types should be defined in named namespaces",
	Justification = "Matches Stationeers' global-namespace OnServer helper in standalone unit tests."
)]
public static class OnServer {
	public static void Interact(Assets.Scripts.Objects.Interactable interactable, int state) {
		if (interactable != null) {
			interactable.State = state;
		}
	}
}

namespace Assets.Scripts.UI {
	public static class InputPrefabs {
		public static void PopulateList() {
			// Intentional no-op stub; Harmony lifecycle tests attach hooks to this method.
		}
	}

	public static class Stationpedia {
		public static void Initialize() {
			// Intentional no-op stub; Harmony lifecycle tests attach prefixes to this method.
		}
	}
}

namespace Assets.Scripts.Inventory {
	public sealed class ConstructionPanelStub {
		public bool IsVisible { get; set; }
	}

	public sealed class ActiveHandStub {
		public Assets.Scripts.Objects.Slot Slot { get; set; }
	}

	public sealed class InventoryManager {
		public ActiveHandStub ActiveHand { get; set; }
		public ConstructionPanelStub ConstructionPanel { get; set; }
	}
}

namespace Assets.Scripts.Util {
	/// <summary>
	/// Placeholder enum keeping the Assets.Scripts.Util namespace non-empty for InteractionHelper.cs.
	/// </summary>
	internal enum UtilNamespaceStub {
		None
	}
}

namespace Assets.Scripts.Objects {
	/// <summary>
	/// Minimal Stationeers Prefab stub for standalone ModLifecycle Harmony wiring tests.
	/// </summary>
	public static class Prefab {
		public static event Action OnPrefabsLoaded;

		public static void Clear() {
			// Intentional no-op stub; Harmony lifecycle tests attach postfixes to this method.
		}

		public static void RaisePrefabsLoaded() => OnPrefabsLoaded?.Invoke();
	}

	/// <summary>
	/// Minimal Stationeers Thing stub for standalone unit tests.
	/// </summary>
	public class Thing : UnityEngine.Object {
		private static readonly ConcurrentDictionary<long, Thing> Registry = new();

		public long ReferenceId { get; set; }
		public bool BeingDestroyed { get; set; }
		public bool IsOccluded { get; set; }
		public UnityEngine.Transform transform { get; set; } = new();
		public List<Slot> Slots { get; set; } = new();

		public static void Register(long referenceId, Thing thing) => Registry[referenceId] = thing;

		public static void Unregister(long referenceId) => Registry.TryRemove(referenceId, out _);

		public static T Find<T>(long referenceId) where T : Thing {
			return Registry.TryGetValue(referenceId, out Thing found) ? found as T : null;
		}

		public sealed class DelayedActionInstance {
			public float Duration { get; set; }
			public string ActionMessage { get; set; }
			public bool IsDisabled { get; set; }
			public bool Failed { get; private set; }
			public List<string> StateMessages { get; } = new();

			public void AppendStateMessage(string message) => StateMessages.Add(message);

			public DelayedActionInstance Fail() {
				Failed = true;
				return this;
			}
		}
	}

	/// <summary>
	/// Minimal Stationeers DynamicThing stub for slot-tree lookup tests.
	/// </summary>
	public class DynamicThing : Thing {
		public string Tag { get; set; }
	}

	/// <summary>
	/// Minimal Stationeers Slot stub for slot-tree lookup tests.
	/// </summary>
	public sealed class Slot {
		private readonly DynamicThing _occupant;

		public Slot(DynamicThing occupant = null) {
			_occupant = occupant;
		}

		public DynamicThing Get() => _occupant;
	}

	/// <summary>
	/// Minimal Stationeers Interactable stub for InteractionHelper tests.
	/// </summary>
	public sealed class Interactable {
		public int State { get; set; }
	}

	/// <summary>
	/// Minimal Stationeers InteractableState stub for ThingStatePersistence tests.
	/// </summary>
	public sealed class InteractableState {
		public string StateName { get; set; }
		public int State { get; set; }
	}

	/// <summary>
	/// Minimal Stationeers ThingSaveData stub for ThingStatePersistence tests.
	/// </summary>
	public sealed class ThingSaveData {
		public List<InteractableState> States { get; set; }
	}
}

namespace Assets.Scripts.Objects.Electrical {
	/// <summary>
	/// Minimal Stationeers SimpleFabricatorBase stub for FabricatorFirmwareTracker tests.
	/// </summary>
	public class SimpleFabricatorBase : Assets.Scripts.Objects.Thing {
		public bool isActiveAndEnabled { get; set; } = true;
		public bool NeedsValidate { get; set; }
		public int RefreshCount { get; private set; }
		public bool ThrowOnStartCoroutine { get; set; }
		public System.Collections.IEnumerator LastCoroutine { get; private set; }

		public void RefreshDynamicThings() => RefreshCount++;

		public void StartCoroutine(System.Collections.IEnumerator routine) {
			if (ThrowOnStartCoroutine) {
				throw new InvalidOperationException("Simulated inactive GameObject coroutine rejection.");
			}
			LastCoroutine = routine;
		}
	}
}

namespace Assets.Scripts.Serialization {
	public sealed class WorldDirectoryStub {
		public string DirectoryName { get; set; }
	}

	public sealed class WorldSaveStub {
		public WorldDirectoryStub World { get; set; }
	}

	public sealed class XmlSaveLoad {
		public static XmlSaveLoad Instance { get; set; }
		public WorldSaveStub CurrentWorldSave { get; set; }
	}
}

namespace Assets.Scripts.Networking {
	public static class NetworkManager {
		public static bool IsClient { get; set; }
		public static bool IsServer { get; set; }
	}

	public static class NetworkClient {
		public static void Interact(Assets.Scripts.Objects.Interactable interactable, int state) {
			if (interactable != null) {
				interactable.State = state;
			}
		}
	}

	/// <summary>
	/// Minimal RocketBinaryWriter stub backed by a MemoryStream for BinaryIoHelper tests.
	/// </summary>
	public sealed class RocketBinaryWriter : IDisposable {
		private readonly MemoryStream _stream = new();
		private readonly BinaryWriter _writer;

		public RocketBinaryWriter() {
			_writer = new BinaryWriter(_stream);
		}

		public void WriteInt32(int value) => _writer.Write(value);
		public void WriteInt64(long value) => _writer.Write(value);
		public void WriteByte(byte value) => _writer.Write(value);
		public void WriteString(string value) => _writer.Write(value ?? string.Empty);
		public byte[] ToArray() => _stream.ToArray();
		public void Dispose() => _writer.Dispose();
	}

	/// <summary>
	/// Minimal RocketBinaryReader stub backed by a MemoryStream for BinaryIoHelper tests.
	/// </summary>
	public sealed class RocketBinaryReader : IDisposable {
		private readonly BinaryReader _reader;

		public RocketBinaryReader(byte[] data) {
			_reader = new BinaryReader(new MemoryStream(data));
		}

		public int ReadInt32() => _reader.ReadInt32();
		public long ReadInt64() => _reader.ReadInt64();
		public byte ReadByte() => _reader.ReadByte();
		public string ReadString() => _reader.ReadString();
		public void Dispose() => _reader.Dispose();
	}
}

namespace HarmonyLib {
	/// <summary>
	/// Minimal HarmonyMethod stub for standalone unit tests.
	/// </summary>
	public sealed class HarmonyMethod {
		public MethodInfo method { get; }

		public HarmonyMethod(MethodInfo method) {
			this.method = method;
		}

		public HarmonyMethod(Type type, string methodName) {
			method = AccessTools.Method(type, methodName);
		}
	}

	/// <summary>
	/// Minimal AccessTools stub for standalone unit tests.
	/// </summary>
	public static class AccessTools {
		public static MethodInfo Method(Type type, string name) {
			if (type == null || string.IsNullOrEmpty(name)) return null;
			return type.GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
		}
	}

	/// <summary>
	/// Minimal Harmony recorder stub verifying Patch/Unpatch invocations in standalone unit tests.
	/// </summary>
	public sealed class Harmony {
		public List<(MethodBase Target, MethodInfo Prefix, MethodInfo Postfix, MethodInfo Transpiler, MethodInfo Finalizer)> Patches { get; } = new();
		public List<(MethodBase Target, MethodInfo Patch)> Unpatches { get; } = new();
		public Exception ThrowOnPatch { get; set; }

		public void Patch(
			MethodBase original,
			HarmonyMethod prefix = null,
			HarmonyMethod postfix = null,
			HarmonyMethod transpiler = null,
			HarmonyMethod finalizer = null,
			HarmonyMethod ilmanipulator = null
		) {
			if (ThrowOnPatch != null) {
				throw ThrowOnPatch;
			}
			Patches.Add((original, prefix?.method, postfix?.method, transpiler?.method, finalizer?.method));
		}

		public void Unpatch(MethodBase original, MethodInfo patch) {
			Unpatches.Add((original, patch));
		}
	}
}
