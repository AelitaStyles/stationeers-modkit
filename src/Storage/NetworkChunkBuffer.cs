// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;
using System.Collections.Generic;
using System.Text;

namespace Stationeers.ModKit;

/// <summary>
/// Pure C# fixed-size string chunk splitter and TTL-evicting reassembler for multi-packet
/// network payloads (prevents memory leaks when clients disconnect mid-transfer).
/// </summary>
public sealed class NetworkChunkBuffer {
	/// <summary>Tracks received chunks and last-activity timestamp for one in-flight transfer.</summary>
	private sealed class BufferSlot {
		public string[] Parts;
		public long LastUpdatedUtcTicks;
	}

	/// <summary>Maximum character length permitted in a single network chunk.</summary>
	public const int ChunkSizeChars = 20000;
	private const int MaxChunks = 64;
	private const int MaxPendingTransfers = 256;
	private static readonly long DefaultMaxAgeTicks = TimeSpan.FromSeconds(30).Ticks;

	private readonly Dictionary<string, BufferSlot> _buffers = new(StringComparer.OrdinalIgnoreCase);

	/// <summary>Number of incomplete transfers currently buffered.</summary>
	public int PendingCount => _buffers.Count;

	/// <summary>Clears all buffered partial transfers.</summary>
	public void Clear() => _buffers.Clear();

	/// <summary>Splits <paramref name="text"/> into fixed-size chunks suitable for network transport.</summary>
	public static List<string> Split(string text) {
		List<string> chunks = new();
		if (string.IsNullOrEmpty(text)) {
			chunks.Add(string.Empty);
			return chunks;
		}
		for (int i = 0; i < text.Length; i += ChunkSizeChars) {
			chunks.Add(text.Substring(i, Math.Min(ChunkSizeChars, text.Length - i)));
		}
		return chunks;
	}

	/// <summary>
	/// Records chunk <paramref name="index"/> of <paramref name="count"/> for <paramref name="key"/>.
	/// Returns <c>true</c> and outputs the reassembled string once all chunks have arrived.
	/// </summary>
	public bool TryAdd(string key, int index, int count, string data, out string full) =>
		TryAdd(key, index, count, data, DateTime.UtcNow.Ticks, out full);

	/// <summary>
	/// Records a chunk using an explicit UTC tick timestamp (for deterministic testing and TTL eviction).
	/// </summary>
	public bool TryAdd(string key, int index, int count, string data, long nowUtcTicks, out string full) {
		full = string.Empty;
		if (!IsValidChunk(key, index, count, data)) {
			return false;
		}
		EvictStale(nowUtcTicks, DefaultMaxAgeTicks);
		if (count == 1) {
			_buffers.Remove(key);
			full = data ?? string.Empty;
			return true;
		}
		if (!_buffers.ContainsKey(key) && _buffers.Count >= MaxPendingTransfers) {
			return false;
		}
		BufferSlot slot = GetOrCreateSlot(key, count, nowUtcTicks);
		slot.Parts[index] = data ?? string.Empty;
		slot.LastUpdatedUtcTicks = nowUtcTicks;
		if (!IsComplete(slot.Parts)) {
			return false;
		}
		_buffers.Remove(key);
		full = Join(slot.Parts);
		return true;
	}

	private static bool IsValidChunk(string key, int index, int count, string data) =>
		!string.IsNullOrEmpty(key)
		&& IsValidBounds(index, count)
		&& (data == null || data.Length <= ChunkSizeChars);

	/// <summary>Removes incomplete chunk buffers that have not received a chunk within <paramref name="maxAgeTicks"/>.</summary>
	public void EvictStale(long nowUtcTicks, long maxAgeTicks) {
		if (_buffers.Count == 0 || maxAgeTicks <= 0L) {
			return;
		}
		List<string> expired = null;
		foreach (KeyValuePair<string, BufferSlot> pair in _buffers) {
			if (nowUtcTicks - pair.Value.LastUpdatedUtcTicks > maxAgeTicks) {
				expired ??= new List<string>();
				expired.Add(pair.Key);
			}
		}
		if (expired == null) {
			return;
		}
		for (int i = 0; i < expired.Count; i++) {
			_buffers.Remove(expired[i]);
		}
	}

	private static bool IsValidBounds(int index, int count) => index >= 0 && count > 0 && index < count && count <= MaxChunks;

	private BufferSlot GetOrCreateSlot(string key, int count, long nowUtcTicks) {
		if (!_buffers.TryGetValue(key, out BufferSlot slot) || slot.Parts.Length != count) {
			slot = new BufferSlot {
				Parts = new string[count],
				LastUpdatedUtcTicks = nowUtcTicks
			};
			_buffers[key] = slot;
		}
		return slot;
	}

	private static bool IsComplete(string[] parts) {
		for (int i = 0; i < parts.Length; i++) {
			if (parts[i] == null) {
				return false;
			}
		}
		return true;
	}

	private static string Join(string[] parts) {
		StringBuilder sb = new();
		for (int i = 0; i < parts.Length; i++) {
			sb.Append(parts[i]);
		}
		return sb.ToString();
	}
}
