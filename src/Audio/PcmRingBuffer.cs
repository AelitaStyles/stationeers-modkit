// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System;

namespace Stationeers.ModKit;

/// <summary>
/// Thread-safe circular float PCM buffer supporting a single background decoder writer and
/// either independent per-voice cursors (<see cref="Read"/>) or sample-locked multi-speaker
/// DSP mix blocks (<see cref="ReadSharedStereoBlock"/>).
/// </summary>
public sealed class PcmRingBuffer {
	private readonly object _sync = new();
	private readonly float[] _buffer;
	private readonly int _capacity;
	private readonly int _initialLeadSamples;
	private long _writePos;
	private long _sharedBlockPos = -1L;
	private int _sharedBlockId;

	/// <summary>Total float sample capacity of this ring buffer.</summary>
	public int Capacity => _capacity;

	/// <summary>Total number of float samples written so far.</summary>
	public long WritePosition {
		get {
			lock (_sync) {
				return _writePos;
			}
		}
	}

	/// <summary>Creates a ring buffer sized to hold <paramref name="capacitySamples"/> interleaved floats.</summary>
	public PcmRingBuffer(int capacitySamples, int initialLeadSamples) {
		_capacity = Math.Max(4096, capacitySamples & ~1);
		_initialLeadSamples = Math.Max(0, Math.Min(_capacity / 2, initialLeadSamples)) & ~1;
		_buffer = new float[_capacity];
	}

	/// <summary>Appends <paramref name="count"/> interleaved float samples from <paramref name="source"/>.</summary>
	public void Write(float[] source, int offset, int count) {
		if (source == null || count <= 0) {
			return;
		}
		lock (_sync) {
			int remaining = count;
			int srcIdx = offset;
			while (remaining > 0) {
				int writeIdx = (int)(_writePos % _capacity);
				int chunk = Math.Min(remaining, _capacity - writeIdx);
				Array.Copy(source, srcIdx, _buffer, writeIdx, chunk);
				_writePos += chunk;
				srcIdx += chunk;
				remaining -= chunk;
			}
		}
	}

	/// <summary>
	/// Reads <paramref name="dest"/> length samples from <paramref name="readPos"/> into <paramref name="dest"/>,
	/// snapping initial or overrun cursors near the live edge and zero-filling on underrun.
	/// </summary>
	public void Read(ref long readPos, float[] dest) {
		if (dest == null || dest.Length == 0) {
			return;
		}
		lock (_sync) {
			if (readPos < 0 || _writePos - readPos > _capacity - dest.Length) {
				readPos = Math.Max(0L, _writePos - _initialLeadSamples);
			}
			CopyInterleavedLocked(readPos, dest, dest.Length);
			readPos += Math.Min(dest.Length, Math.Max(0L, _writePos - readPos));
		}
	}

	/// <summary>
	/// Reads the current DSP mix block of stereo PCM into <paramref name="output"/> for a voice
	/// running inside Unity's <c>OnAudioFilterRead</c>. All active speakers share the exact same
	/// block cursor so multi-speaker arrays stay in sample-accurate lockstep.
	/// </summary>
	public void ReadSharedStereoBlock(ref int voiceBlockId, float[] output, int outputChannels) {
		if (output == null || output.Length == 0 || outputChannels <= 0) {
			return;
		}
		int frames = output.Length / outputChannels;
		int stereoFloats = frames * 2;
		if (stereoFloats <= 0) {
			return;
		}

		lock (_sync) {
			AdvanceSharedBlockLocked(ref voiceBlockId, stereoFloats);
			WriteStereoToOutputLocked(_sharedBlockPos, output, frames, outputChannels);
		}
	}

	private void AdvanceSharedBlockLocked(ref int voiceBlockId, int stereoFloats) {
		bool needsSnap = _sharedBlockPos < 0
			|| _writePos - _sharedBlockPos > _capacity - stereoFloats;
		if (needsSnap) {
			_sharedBlockPos = Math.Max(0L, _writePos - _initialLeadSamples) & ~1L;
			_sharedBlockId = Math.Max(1, _sharedBlockId + 1);
		} else if (voiceBlockId == _sharedBlockId) {
			long available = _writePos - _sharedBlockPos;
			if (available >= stereoFloats) {
				_sharedBlockPos += stereoFloats;
			}
			_sharedBlockId++;
		}
		voiceBlockId = _sharedBlockId;
	}

	private void CopyInterleavedLocked(long startPos, float[] dest, int length) {
		long available = _writePos - startPos;
		int toCopy = (int)Math.Min(length, Math.Max(0L, available));
		int copied = 0;
		long pos = startPos;
		while (copied < toCopy) {
			int readIdx = (int)(pos % _capacity);
			int chunk = Math.Min(toCopy - copied, _capacity - readIdx);
			Array.Copy(_buffer, readIdx, dest, copied, chunk);
			pos += chunk;
			copied += chunk;
		}
		if (copied < length) {
			Array.Clear(dest, copied, length - copied);
		}
	}

	private void WriteStereoToOutputLocked(long startPos, float[] output, int frames, int outputChannels) {
		if (outputChannels == 2) {
			CopyInterleavedLocked(startPos, output, frames * 2);
			return;
		}

		long availableFrames = Math.Max(0L, (_writePos - startPos) / 2);
		int framesToCopy = (int)Math.Min(frames, availableFrames);
		Array.Clear(output, 0, output.Length);
		for (int f = 0; f < framesToCopy; f++) {
			int idx = (int)((startPos + (f * 2L)) % _capacity);
			float left = _buffer[idx];
			float right = _buffer[(idx + 1) % _capacity];
			if (outputChannels == 1) {
				output[f] = (left + right) * 0.5f;
			} else {
				int dst = f * outputChannels;
				output[dst] = left;
				output[dst + 1] = right;
			}
		}
	}
}
