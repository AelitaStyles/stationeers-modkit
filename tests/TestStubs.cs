// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Runtime.CompilerServices;

namespace UnityEngine {
	/// <summary>
	/// Minimal UnityEngine.Object stub replicating Unity's overloaded null-equality for standalone unit tests.
	/// </summary>
	public class Object {
		public bool IsDestroyed { get; set; }

		public static bool operator ==(Object a, Object b) {
			bool aNull = ReferenceEquals(a, null) || a.IsDestroyed;
			bool bNull = ReferenceEquals(b, null) || b.IsDestroyed;
			if (aNull && bNull) return true;
			if (aNull || bNull) return false;
			return ReferenceEquals(a, b);
		}

		public static bool operator !=(Object a, Object b) => !(a == b);

		public override bool Equals(object other) => other is Object obj && this == obj;

		public override int GetHashCode() => RuntimeHelpers.GetHashCode(this);
	}

	public struct Vector3 {
		public float x, y, z;
		public float sqrMagnitude => x * x + y * y + z * z;
		public static Vector3 operator -(Vector3 a, Vector3 b) => new() { x = a.x - b.x, y = a.y - b.y, z = a.z - b.z };
		public static float Dot(Vector3 a, Vector3 b) => a.x * b.x + a.y * b.y + a.z * b.z;
	}

	public class Transform : Object {
		public Vector3 position { get; set; }
		public Vector3 forward { get; set; }
	}

	public class Camera : Object {
		public static Camera main { get; set; }
		public Transform transform { get; set; } = new();
	}
}

namespace Assets.Scripts.Objects {
	/// <summary>
	/// Minimal Stationeers Thing stub for standalone unit tests.
	/// </summary>
	public class Thing : UnityEngine.Object {
		public bool BeingDestroyed { get; set; }
		public bool IsOccluded { get; set; }
		public UnityEngine.Transform transform { get; set; } = new();
	}
}

namespace LaunchPadBooster.Networking {
	/// <summary>
	/// Minimal LaunchPadBooster IVersionValidator stub for standalone unit tests.
	/// </summary>
	public interface IVersionValidator {
		bool ValidateVersion(string remoteVersion);
	}
}
