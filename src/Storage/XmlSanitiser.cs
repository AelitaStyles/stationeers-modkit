// Copyright (c) 2026 Aelita Styles
// SPDX-License-Identifier: MIT

using System.Text;

namespace Stationeers.ModKit;

/// <summary>
/// Sanitises user-entered text before XML serialisation so lone UTF-16 surrogates or XML 1.0
/// illegal control characters cannot cause <c>XmlSerializer</c> to throw and truncate <c>world.xml</c>.
/// </summary>
public static class XmlSanitiser {
	/// <summary>
	/// Strips characters illegal in XML 1.0 (control characters other than tab, LF, CR;
	/// <c>U+FFFE</c>/<c>U+FFFF</c>; and unpaired UTF-16 surrogates) and optionally truncates to
	/// at most <paramref name="maxLength"/> UTF-16 code units without splitting surrogate pairs.
	/// </summary>
	public static string Sanitise(string input, int maxLength = -1) {
		if (string.IsNullOrEmpty(input) || maxLength == 0) {
			return string.Empty;
		}

		int capacity = maxLength > 0 && maxLength < input.Length ? maxLength : input.Length;
		StringBuilder sb = new(capacity);
		for (int i = 0; i < input.Length; i++) {
			if (!TryAppendChar(sb, input, ref i, maxLength)) {
				break;
			}
		}
		return sb.ToString();
	}

	/// <summary>
	/// Sanitises a single-line display label by collapsing line breaks to spaces, trimming
	/// surrounding whitespace, stripping XML-illegal characters, and capping length safely.
	/// </summary>
	public static string SanitiseLabel(string input, int maxLength) {
		if (string.IsNullOrWhiteSpace(input) || maxLength == 0) {
			return string.Empty;
		}
		string flattened = input.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ').Trim();
		return Sanitise(flattened, maxLength).TrimEnd();
	}

	private static bool TryAppendChar(StringBuilder sb, string input, ref int index, int maxLength) {
		char c = input[index];
		if (char.IsHighSurrogate(c)) {
			return TryAppendSurrogatePair(sb, input, ref index, maxLength);
		}
		if (char.IsLowSurrogate(c) || !IsValidXmlChar(c)) {
			return true;
		}
		if (maxLength > 0 && sb.Length >= maxLength) {
			return false;
		}
		sb.Append(c);
		return true;
	}

	private static bool TryAppendSurrogatePair(StringBuilder sb, string input, ref int index, int maxLength) {
		if (index + 1 >= input.Length || !char.IsLowSurrogate(input[index + 1])) {
			return true;
		}
		if (maxLength > 0 && sb.Length + 2 > maxLength) {
			return false;
		}
		sb.Append(input[index]);
		sb.Append(input[index + 1]);
		index++;
		return true;
	}

	private static bool IsValidXmlChar(char c) {
		if (c >= 0x20 && c <= 0xD7FF) {
			return true;
		}
		if (c >= 0xE000 && c <= 0xFFFD) {
			return true;
		}
		return c is '\t' or '\n' or '\r';
	}
}
