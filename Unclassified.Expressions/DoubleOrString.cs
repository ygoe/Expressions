using System.Globalization;
using System.Text.Json.Nodes;

namespace Unclassified.Expressions;

/// <summary>
/// Stores a value as either a double number, when possible, or otherwise a nullable string.
/// </summary>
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
		if (value is JsonNode node && node.GetValueKind() == System.Text.Json.JsonValueKind.Number)
		{
			return new DoubleOrString((double)node);
		}
		string? str = System.Convert.ToString(value, CultureInfo.InvariantCulture);
		if (double.TryParse(str, CultureInfo.InvariantCulture, out d))
		{
			return new DoubleOrString(d, str);
		}
		return new DoubleOrString(str);
	}

	/// <summary>
	/// Initialises a new instance of the <see cref="DoubleOrString"/> struct with a number value.
	/// </summary>
	/// <param name="number">The number value.</param>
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
	/// Gets the string that represents the value if it's not a number, or null.
	/// </summary>
	public string? String { get; }

	/// <summary>
	/// Gets a value indicating whether the value is a number.
	/// </summary>
	public bool IsNumber => !double.IsNaN(Number);

	/// <summary>
	/// Gets a value indicating whether the value is null.
	/// </summary>
	public bool IsNull => !IsNumber && String == null;

	/// <summary>
	/// Gets a value indicating whether the value is null or an empty string.
	/// </summary>
	public bool IsNullOrEmpty => !IsNumber && string.IsNullOrEmpty(String);

	/// <summary>
	/// Gets the rounded integer number that represents the value, if possible; otherwise .
	/// </summary>
	public int Integer => IsNumber ? (int)Math.Round(Number) : throw new InvalidOperationException("Value is not a number.");

	/// <summary>
	/// Returns the number value and throws an exception if the value is not a number.
	/// </summary>
	/// <returns>The number value.</returns>
	/// <exception cref="FormatException">When the value is not a number.</exception>
	public double GetNumber()
	{
		if (!IsNumber)
			throw new FormatException($"Value \"{String}\" cannot be interpreted as number.");
		return Number;
	}

	/// <summary>
	/// Returns the number value and throws an exception if the value is not a number.
	/// </summary>
	/// <param name="lineCol">The line and column to include in the exception message.</param>
	/// <returns>The number value.</returns>
	/// <exception cref="FormatException">When the value is not a number.</exception>
	public double GetNumber(LineCol lineCol)
	{
		if (!IsNumber)
			throw new FormatException($"Value \"{String}\" cannot be interpreted as number in line {lineCol.Line}, column {lineCol.Column}.");
		return Number;
	}

	/// <summary>
	/// Returns the number value, rounded as integer, and throws an exception if the value is not a number.
	/// </summary>
	/// <returns>The integer number value.</returns>
	/// <exception cref="FormatException">When the value is not a number.</exception>
	public int GetInteger()
	{
		return (int)Math.Round(GetNumber());
	}

	/// <summary>
	/// Returns the number value, rounded as integer, and throws an exception if the value is not a number.
	/// </summary>
	/// <param name="lineCol">The line and column to include in the exception message.</param>
	/// <returns>The integer number value.</returns>
	/// <exception cref="FormatException">When the value is not a number.</exception>
	public int GetInteger(LineCol lineCol)
	{
		return (int)Math.Round(GetNumber(lineCol));
	}

	/// <summary>
	/// Returns the string value, converting a number value to a string.
	/// </summary>
	/// <returns>The string value.</returns>
	public string? GetString()
	{
		if (!IsNumber || String != null)
			return String;
		return System.Convert.ToString(Number, CultureInfo.InvariantCulture);
	}

	/// <inheritdoc/>
	public override string? ToString()
	{
		return String ?? Number.ToString(CultureInfo.InvariantCulture);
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
	public override int GetHashCode() => HashCode.Combine(Number, String);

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
}
