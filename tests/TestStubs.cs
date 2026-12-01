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
}

namespace Assets.Scripts.Objects {
	/// <summary>
	/// Minimal Stationeers Thing stub for standalone unit tests.
	/// </summary>
	public class Thing : UnityEngine.Object {
		public bool BeingDestroyed { get; set; }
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
