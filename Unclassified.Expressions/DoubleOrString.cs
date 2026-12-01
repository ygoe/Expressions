using System.Globalization;
using System.Text.Json.Nodes;

namespace Unclassified.Expressions;

/// <summary>
/// Stores a value as either a double number, when possible, or otherwise a nullable string.
/// </summary>
/// <remarks>
/// <para>
/// A number can be any double except NaN: finite numbers, positive and negative infinity, and
/// negative zero. NaN in <see cref="Number"/> marks a value without a number, a string or null,
/// so it cannot be a number value of its own. A NaN passed to the constructor or to
/// <see cref="Convert"/> results in the null value; an operator that calculates NaN throws
/// instead.
/// </para>
/// <para>
/// The value holds both a number and a string for a numeric string, which keeps its original
/// text next to the number.
/// </para>
/// </remarks>
public readonly struct DoubleOrString : IEquatable<DoubleOrString>
{
	/// <summary>
	/// Gets an instance representing the null value.
	/// </summary>
	public static DoubleOrString Null => new(null);

	/// <summary>
	/// Converts a value to either a double number or a string.
	/// </summary>
	/// <param name="value">The value to convert.</param>
	/// <returns>A <see cref="DoubleOrString"/> instance.</returns>
	/// <remarks>
	/// A boolean value, also in a <see cref="JsonNode"/>, becomes the number 1 or 0, like the
	/// results of the boolean operators. Its text would be a non-empty string, which counts as
	/// true even for false.
	/// </remarks>
	public static DoubleOrString Convert(object? value)
	{
		if (value == null)
		{
			return new DoubleOrString(null);
		}
		if (value is double d)
		{
			return new DoubleOrString(d);
		}
		if (value is bool b)
		{
			return new DoubleOrString(b ? 1 : 0);
		}
		if (value is JsonNode node)
		{
			switch (node.GetValueKind())
			{
				case System.Text.Json.JsonValueKind.Number:
					return new DoubleOrString((double)node);
				case System.Text.Json.JsonValueKind.True:
					return new DoubleOrString(1);
				case System.Text.Json.JsonValueKind.False:
					return new DoubleOrString(0);
			}
		}
		string? str = System.Convert.ToString(value, CultureInfo.InvariantCulture);
		if (TryParseNumber(str, out d))
		{
			return new DoubleOrString(d, str);
		}
		return new DoubleOrString(str);
	}

	/// <summary>
	/// Parses a number from a string with a point or a comma as decimal separator.
	/// </summary>
	/// <param name="str">The string to parse.</param>
	/// <param name="number">The parsed number, or 0 if the string is no number.</param>
	/// <returns>true if the string is a number; otherwise, false.</returns>
	/// <remarks>
	/// <para>
	/// White space around the number, a sign and an exponent are accepted. Thousands separators
	/// are not supported, so a string with more than one separator, like "1,000.5" or "1.000.000",
	/// is no number, and "1,000" is the number 1.
	/// </para>
	/// <para>
	/// "Infinity" in any letter case and with an optional sign is infinity, so that the text of an
	/// infinite number, which <see cref="GetString"/> writes, parses back. A number too large for a
	/// double, like "1e400", is infinity as well, like a number literal or a calculation that
	/// overflows. "NaN" is no number, because NaN marks a value without a number.
	/// </para>
	/// </remarks>
	public static bool TryParseNumber(string? str, out double number)
	{
		number = 0;
		if (string.IsNullOrWhiteSpace(str))
			return false;
		int separatorCount = 0;
		foreach (char ch in str)
		{
			if (ch is '.' or ',')
				separatorCount++;
		}
		if (separatorCount > 1)
			return false;
		if (!double.TryParse(
			str.Replace(',', '.'),
			NumberStyles.Float,
			CultureInfo.InvariantCulture,
			out double parsedNumber))
		{
			return false;
		}
		if (double.IsNaN(parsedNumber))
			return false;
		number = parsedNumber;
		return true;
	}

	/// <summary>
	/// Compares two values the way the comparison operators of an expression do.
	/// </summary>
	/// <param name="left">The first value to compare.</param>
	/// <param name="right">The second value to compare.</param>
	/// <returns>A negative number if <paramref name="left"/> is less than <paramref name="right"/>,
	///   0 if they are equal, a positive number if <paramref name="left"/> is greater, or null if
	///   one of the values is null and the other is not.</returns>
	/// <remarks>
	/// <para>
	/// Two values that both have a number value, including numeric strings, are compared as
	/// numbers. If one of them is a string without a number value, like the result of a string
	/// function, both are compared as strings, ordinally and a numeric string with its original
	/// text. So a value that an expression has made a string on purpose stays a string, while the
	/// numeric strings of literals and devices count as numbers.
	/// </para>
	/// <para>
	/// This is no equality in terms of <see cref="Equals(DoubleOrString)"/>, which also tells the
	/// kinds of values apart and has to stay transitive: 5 is equal to the numeric string "5.0",
	/// and that is equal to the string "5.0", but 5 is not equal to the string "5.0".
	/// </para>
	/// </remarks>
	public static int? CompareValues(DoubleOrString left, DoubleOrString right)
	{
		if (left.IsNumber && right.IsNumber)
			return left.Number.CompareTo(right.Number);
		if (left.IsNull || right.IsNull)
			return left.IsNull && right.IsNull ? 0 : null;
		return string.CompareOrdinal(left.GetString(), right.GetString());
	}

	/// <summary>
	/// Initialises a new instance of the <see cref="DoubleOrString"/> struct with a number value.
	/// </summary>
	/// <param name="number">The number value; NaN results in the null value.</param>
	public DoubleOrString(double number)
	{
		Number = number;
	}

	/// <summary>
	/// Initialises a new instance of the <see cref="DoubleOrString"/> struct with a string value.
	/// </summary>
	/// <param name="str">The string value.</param>
	public DoubleOrString(string? str)
	{
		Number = double.NaN;
		String = str;
	}

	/// <summary>
	/// Initialises a new instance of the <see cref="DoubleOrString"/> struct with both a number
	/// and a string value. This allows using a numeric string as number but also preserve the
	/// original string for contexts where a string is used.
	/// </summary>
	/// <param name="number">The number value.</param>
	/// <param name="str">The string value.</param>
	private DoubleOrString(double number, string? str)
	{
		Number = number;
		String = str;
	}

	/// <summary>
	/// Gets the double number that represents the value, if possible; otherwise NaN.
	/// </summary>
	public double Number { get; }

	/// <summary>
	/// Gets the string value, or the original text of a numeric string; null for a number without
	/// text and for the null value.
	/// </summary>
	/// <remarks>
	/// Use <see cref="GetString"/> to get a text for every value, including a number without text.
	/// </remarks>
	public string? String { get; }

	/// <summary>
	/// Gets a value indicating whether the value is a number.
	/// </summary>
	public bool IsNumber => !double.IsNaN(Number);

	/// <summary>
	/// Gets a value indicating whether the value is a finite number.
	/// </summary>
	public bool IsFiniteNumber => double.IsFinite(Number);

	/// <summary>
	/// Gets a value indicating whether the value is an infinite number.
	/// </summary>
	public bool IsInfiniteNumber => double.IsInfinity(Number);

	/// <summary>
	/// Gets a value indicating whether the value is null.
	/// </summary>
	public bool IsNull => !IsNumber && String == null;

	/// <summary>
	/// Gets a value indicating whether the value is null or an empty string.
	/// </summary>
	public bool IsNullOrEmpty => !IsNumber && string.IsNullOrEmpty(String);

	/// <summary>
	/// Gets the rounded integer number that represents the value, if possible; otherwise throws an
	/// <see cref="InvalidOperationException"/>.
	/// </summary>
	/// <remarks>
	/// Like <see cref="GetNumber()"/>, this parses a string value without a number value. A number
	/// outside the <see cref="int"/> range results in <see cref="int.MinValue"/> or
	/// <see cref="int.MaxValue"/>, so that a huge string repetition count stays huge. The bitwise
	/// operators use <see cref="GetInteger()"/> instead, which wraps around like in JavaScript.
	/// </remarks>
	public int Integer => TryGetNumber(out double number) ?
		(int)Math.Round(number) :
		throw new InvalidOperationException("Value is not a number.");

	/// <summary>
	/// Gets the number that represents the value, parsing a string value without a number value.
	/// </summary>
	/// <param name="number">The number, or 0 if the value is no number.</param>
	/// <returns>true if the value is a number; otherwise, false.</returns>
	/// <remarks>
	/// A string without a number value, like the result of a string function, still counts as
	/// number where only a number makes sense. Only the operators that also accept strings, like
	/// + and *, and comparisons treat it as string.
	/// </remarks>
	public bool TryGetNumber(out double number)
	{
		if (IsNumber)
		{
			number = Number;
			return true;
		}
		return TryParseNumber(String, out number);
	}

	/// <summary>
	/// Returns the number value and throws an exception if the value is not a number.
	/// </summary>
	/// <returns>The number value.</returns>
	/// <exception cref="FormatException">When the value is not a number.</exception>
	/// <remarks>
	/// Like <see cref="TryGetNumber"/>, this parses a string value without a number value.
	/// </remarks>
	public double GetNumber()
	{
		if (!TryGetNumber(out double number))
			throw new FormatException($"Value \"{String}\" cannot be interpreted as number.");
		return number;
	}

	/// <summary>
	/// Returns the number value and throws an exception if the value is not a number.
	/// </summary>
	/// <param name="lineCol">The line and column to include in the exception message.</param>
	/// <returns>The number value.</returns>
	/// <exception cref="FormatException">When the value is not a number.</exception>
	/// <remarks>
	/// Like <see cref="TryGetNumber"/>, this parses a string value without a number value.
	/// </remarks>
	public double GetNumber(LineCol lineCol)
	{
		if (!TryGetNumber(out double number))
			throw new FormatException(
				$"Value \"{String}\" cannot be interpreted as number in line {lineCol.Line}, column {lineCol.Column}.");
		return number;
	}

	/// <summary>
	/// Returns the number value converted to a 32-bit integer like in JavaScript, and throws an
	/// exception if the value is not a number.
	/// </summary>
	/// <returns>The integer number value.</returns>
	/// <exception cref="FormatException">When the value is not a number.</exception>
	/// <remarks>
	/// The bitwise operators use this conversion; see <see cref="ToInt32"/>.
	/// </remarks>
	public int GetInteger()
	{
		return ToInt32(GetNumber());
	}

	/// <summary>
	/// Returns the number value converted to a 32-bit integer like in JavaScript, and throws an
	/// exception if the value is not a number.
	/// </summary>
	/// <param name="lineCol">The line and column to include in the exception message.</param>
	/// <returns>The integer number value.</returns>
	/// <exception cref="FormatException">When the value is not a number.</exception>
	/// <remarks>
	/// The bitwise operators use this conversion; see <see cref="ToInt32"/>.
	/// </remarks>
	public int GetInteger(LineCol lineCol)
	{
		return ToInt32(GetNumber(lineCol));
	}

	/// <summary>
	/// Returns the string value, converting a number value to a string where no original text is
	/// available.
	/// </summary>
	/// <returns>The string value.</returns>
	public string? GetString()
	{
		if (!IsNumber || String != null)
			return String;
		return System.Convert.ToString(Number, CultureInfo.InvariantCulture);
	}

	/// <summary>
	/// Returns the string value like <see cref="GetString"/>, or an empty string for the null
	/// value, like <see cref="Nullable{T}.ToString"/>.
	/// </summary>
	/// <returns>The string value, or an empty string for the null value.</returns>
	public override string ToString()
	{
		return GetString() ?? "";
	}

	/// <inheritdoc/>
	public override bool Equals(object? obj)
	{
		return obj is DoubleOrString dos && Equals(dos);
	}

	/// <inheritdoc/>
	public bool Equals(DoubleOrString other)
	{
		return
			IsNumber == other.IsNumber &&
			(IsNumber && Number == other.Number ||
			!IsNumber && String == other.String);
	}

	/// <inheritdoc/>
	[ExcludeFromCodeCoverage(Justification = "Behaviour not publicly specified")]
	public override int GetHashCode() =>
		IsNumber ? Number.GetHashCode() : String?.GetHashCode() ?? 0;

	/// <summary>
	/// Converts a double number to a <see cref="DoubleOrString"/> instance.
	/// </summary>
	/// <param name="d">The number value.</param>
	public static implicit operator DoubleOrString(double d) => new(d);

	/// <summary>
	/// Converts a nullable double number to a <see cref="DoubleOrString"/> instance.
	/// </summary>
	/// <param name="d">The number value.</param>
	public static explicit operator DoubleOrString(double? d) => d != null ? new((double)d) : new(null);

	/// <summary>
	/// Converts a string to a <see cref="DoubleOrString"/> instance.
	/// </summary>
	/// <param name="str">The string value.</param>
	public static implicit operator DoubleOrString(string? str) => new(str);

	/// <summary>
	/// Determines whether two specified instances have the same value.
	/// </summary>
	/// <returns>true if <paramref name="left"/> and <paramref name="right"/> are equal; otherwise,
	///   false.</returns>
	public static bool operator ==(DoubleOrString left, DoubleOrString right)
	{
		return left.Equals(right);
	}

	/// <summary>
	/// Determines whether two specified instances have different values.
	/// </summary>
	/// <returns>true if the value of <paramref name="left"/> is different than the value of
	///   <paramref name="right"/>; otherwise, false.</returns>
	public static bool operator !=(DoubleOrString left, DoubleOrString right)
	{
		return !(left == right);
	}

	/// <summary>
	/// Converts a number to a 32-bit integer like the ToInt32 operation in JavaScript.
	/// </summary>
	/// <remarks>
	/// The fraction is cut off, and only the low 32 bits of the result are kept, so that a number
	/// outside the <see cref="int"/> range wraps around. Infinity results in 0.
	/// </remarks>
	private static int ToInt32(double number)
	{
		const double twoPow32 = 4294967296.0;
		if (!double.IsFinite(number))
			return 0;
		double low32Bits = Math.Truncate(number) % twoPow32;
		if (low32Bits < 0)
			low32Bits += twoPow32;
		return unchecked((int)(uint)low32Bits);
	}
}
