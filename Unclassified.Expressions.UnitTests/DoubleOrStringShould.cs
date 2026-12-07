using System.Text.Json.Nodes;

namespace Unclassified.Expressions.UnitTests;

/// <summary>
/// Tests the conversion, parsing, formatting, comparison and equality of values.
/// </summary>
[TestClass]
public sealed class DoubleOrStringShould
{
	public static IEnumerable<object?[]> CompareValuesRows =>
	[
		[new DoubleOrString(5), DoubleOrString.Convert("5.0"), 0],
		[new DoubleOrString(2), DoubleOrString.Convert("10"), -1],
		[DoubleOrString.Convert("5.0"), new DoubleOrString("5.0"), 0],
		[new DoubleOrString(5), new DoubleOrString("5.0"), -1],
		[new DoubleOrString(10), new DoubleOrString("9"), -1],
		[new DoubleOrString("B"), new DoubleOrString("a"), -1],
		[new DoubleOrString("b"), new DoubleOrString("a"), 1],
		[DoubleOrString.Null, DoubleOrString.Null, 0],
		[DoubleOrString.Null, new DoubleOrString(""), null],
		[new DoubleOrString(5), DoubleOrString.Null, null],
	];

	public static IEnumerable<object[]> NumberKindRows =>
	[
		[new DoubleOrString(12.5), true, false],
		[new DoubleOrString(-0.0), true, false],
		[DoubleOrString.Convert("5"), true, false],
		[new DoubleOrString(double.PositiveInfinity), false, true],
		[new DoubleOrString(double.NegativeInfinity), false, true],
		[DoubleOrString.Convert("Infinity"), false, true],
		[new DoubleOrString("Infinity"), false, false],
		[new DoubleOrString("abc"), false, false],
		[DoubleOrString.Null, false, false],
	];

	public static IEnumerable<object[]> EqualityRows =>
	[
		[new DoubleOrString(3), DoubleOrString.Convert("3"), true],
		[new DoubleOrString(3), new DoubleOrString(4), false],
		[new DoubleOrString("abc"), new DoubleOrString("abc"), true],
		[new DoubleOrString("abc"), new DoubleOrString("xy"), false],
		[new DoubleOrString("abc"), new DoubleOrString(4), false],
		[new DoubleOrString("5"), DoubleOrString.Convert("5"), false],
		[DoubleOrString.Convert("5"), new DoubleOrString("5"), false],
		[DoubleOrString.Null, DoubleOrString.Null, true],
		[DoubleOrString.Null, new DoubleOrString(""), false],
	];

	/// <summary>
	/// Checks that converting null yields the null value, which has neither a number nor a string.
	/// </summary>
	[TestMethod]
	public void ConvertNull()
	{
		var dos = DoubleOrString.Convert(null);

		Assert.IsFalse(dos.IsNumber);
		Assert.IsNull(dos.String);
		Assert.IsTrue(dos.IsNull);
		Assert.IsTrue(dos.IsNullOrEmpty);
	}

	/// <summary>
	/// Checks that converting a double yields that number without a string.
	/// </summary>
	[TestMethod]
	public void ConvertDouble()
	{
		var dos = DoubleOrString.Convert(12.5);

		Assert.IsTrue(dos.IsNumber);
		Assert.AreEqual(12.5, dos.Number);
		Assert.IsNull(dos.String);
		Assert.IsFalse(dos.IsNull);
		Assert.IsFalse(dos.IsNullOrEmpty);
	}

	/// <summary>
	/// Checks that a value constructed from NaN is the null value.
	/// </summary>
	[TestMethod]
	public void ConstructNullFromNaN()
	{
		var dos = new DoubleOrString(double.NaN);

		Assert.IsTrue(dos.IsNull);
	}

	/// <summary>
	/// Checks that converting an int or a long yields a number of the same value.
	/// </summary>
	[TestMethod]
	[DataRow(12, 12.0)]
	[DataRow(-3L, -3.0)]
	public void ConvertInteger(object value, double number)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.IsTrue(dos.IsNumber);
		Assert.AreEqual(number, dos.Number);
	}

	/// <summary>
	/// Checks that converting true or false yields the number 1 or 0.
	/// </summary>
	[TestMethod]
	[DataRow(true, 1.0)]
	[DataRow(false, 0.0)]
	public void ConvertBooleanToNumber(bool value, double number)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.AreEqual(new DoubleOrString(number), dos);
	}

	/// <summary>
	/// Checks that converting a JSON true or false yields the number 1 or 0.
	/// </summary>
	[TestMethod]
	[DataRow("true", 1.0)]
	[DataRow("false", 0.0)]
	public void ConvertJsonBooleanToNumber(string json, double number)
	{
		var dos = DoubleOrString.Convert(JsonNode.Parse(json));

		Assert.AreEqual(new DoubleOrString(number), dos);
	}

	/// <summary>
	/// Checks that converting a JSON number yields that number without a string.
	/// </summary>
	[TestMethod]
	public void ConvertJsonNumber()
	{
		var dos = DoubleOrString.Convert(JsonValue.Create(12.5));

		Assert.IsTrue(dos.IsNumber);
		Assert.AreEqual(12.5, dos.Number);
		Assert.IsNull(dos.String);
	}

	/// <summary>
	/// Checks that converting a non-numeric string, also one that starts with digits or is a hex
	/// literal, yields that string without a number.
	/// </summary>
	[TestMethod]
	[DataRow("abc")]
	[DataRow("12ab")]
	[DataRow("0x123")]
	public void ConvertString(string str)
	{
		var dos = DoubleOrString.Convert(str);

		Assert.IsFalse(dos.IsNumber);
		Assert.AreEqual(str, dos.String);
		Assert.IsFalse(dos.IsNull);
	}

	/// <summary>
	/// Checks that converting an empty string yields an empty string that is neither a number nor
	/// null.
	/// </summary>
	[TestMethod]
	public void ConvertEmptyString()
	{
		var dos = DoubleOrString.Convert("");

		Assert.IsFalse(dos.IsNumber);
		Assert.AreEqual("", dos.String);
		Assert.IsFalse(dos.IsNull);
		Assert.IsTrue(dos.IsNullOrEmpty);
	}

	/// <summary>
	/// Checks that converting a numeric string with surrounding spaces yields its number and keeps
	/// the original text.
	/// </summary>
	[TestMethod]
	public void ConvertNumericString()
	{
		var dos = DoubleOrString.Convert(" 123.5 ");

		Assert.IsTrue(dos.IsNumber);
		Assert.AreEqual(123.5, dos.Number);
		Assert.AreEqual(" 123.5 ", dos.String);
	}

	/// <summary>
	/// Checks that a value constructed from a string, also a numeric one or null, holds that string
	/// without a number.
	/// </summary>
	[TestMethod]
	[DataRow("abc")]
	[DataRow("12")]
	[DataRow("12.5")]
	[DataRow(null)]
	public void ConstructWithString(string? str)
	{
		var dos = new DoubleOrString(str);

		Assert.IsFalse(dos.IsNumber);
		Assert.AreEqual(str, dos.String);
	}

	/// <summary>
	/// Checks that the number of a value is its own number or the one parsed from its string, also
	/// with a decimal comma.
	/// </summary>
	[TestMethod]
	[DataRow(12.5, 12.5)]
	[DataRow("12.5", 12.5)]
	[DataRow("12,5", 12.5)]
	public void GetNumber(object? value, double number)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.AreEqual(number, dos.GetNumber());
	}

	/// <summary>
	/// Checks that a value constructed from a numeric string is not a number itself, but parses as
	/// one wherever a number or an integer is requested.
	/// </summary>
	[TestMethod]
	public void GetNumberOfStringWithoutNumberValue()
	{
		var dos = new DoubleOrString("12.7");

		Assert.IsTrue(dos.TryGetNumber(out double number));
		Assert.AreEqual(12.7, number);
		Assert.AreEqual(12.7, dos.GetNumber());
		Assert.AreEqual(13, dos.Integer);
		Assert.IsFalse(dos.IsNumber);
	}

	/// <summary>
	/// Checks that a numeric string parses with a decimal point or comma, spaces, a sign, an
	/// exponent or as infinity, and that a number too large for a double parses as infinity.
	/// </summary>
	[TestMethod]
	[DataRow("1.5", 1.5)]
	[DataRow("1,5", 1.5)]
	[DataRow(" -2,5e3 ", -2500.0)]
	[DataRow("+5", 5.0)]
	[DataRow("1,000", 1.0)]
	[DataRow("Infinity", double.PositiveInfinity)]
	[DataRow(" -infinity ", double.NegativeInfinity)]
	[DataRow("1e400", double.PositiveInfinity)]
	public void ParseNumber(string str, double expected)
	{
		bool isNumber = DoubleOrString.TryParseNumber(str, out double number);

		Assert.IsTrue(isNumber);
		Assert.AreEqual(expected, number);
	}

	/// <summary>
	/// Checks that two values compare as numbers if both are numbers and otherwise ordinally as
	/// strings, and that null is comparable only with null.
	/// </summary>
	[TestMethod]
	[DynamicData(nameof(CompareValuesRows))]
	public void CompareValues(DoubleOrString left, DoubleOrString right, int? expectedSign)
	{
		int? result = DoubleOrString.CompareValues(left, right);

		Assert.AreEqual(expectedSign, result != null ? Math.Sign((int)result) : null);
	}

	/// <summary>
	/// Checks that a value converts to a 32-bit integer by truncating and wrapping around like in
	/// JavaScript, with infinity as 0, also when a position is given.
	/// </summary>
	[TestMethod]
	[DataRow(12.0, 12)]
	[DataRow("12", 12)]
	[DataRow(12.7, 12)]
	[DataRow("12.7", 12)]
	[DataRow(-12.7, -12)]
	[DataRow(2147483647.0, 2147483647)]
	[DataRow(2147483648.0, -2147483648)]
	[DataRow(4294967296.0, 0)]
	[DataRow(-4294967297.0, -1)]
	[DataRow(1e20, 1661992960)]
	[DataRow(double.PositiveInfinity, 0)]
	[DataRow(double.NegativeInfinity, 0)]
	public void GetIntegerLikeJavaScript(object? value, int number)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.AreEqual(number, dos.GetInteger());
		Assert.AreEqual(number, dos.GetInteger(new LineCol(1, 1)));
	}

	/// <summary>
	/// Checks that <see cref="DoubleOrString.Integer"/> rounds half to even and clamps to the range
	/// of <see cref="int"/>.
	/// </summary>
	[TestMethod]
	[DataRow(12.0, 12)]
	[DataRow("12.7", 13)]
	[DataRow(-12.7, -13)]
	[DataRow(2.5, 2)]
	[DataRow(3.5, 4)]
	[DataRow(4294967296.0, int.MaxValue)]
	[DataRow(-4294967296.0, int.MinValue)]
	public void GetRoundedInteger(object? value, int number)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.AreEqual(number, dos.Integer);
	}

	/// <summary>
	/// Checks that the string of a value is its original text, its formatted number, or null for
	/// the null value.
	/// </summary>
	[TestMethod]
	[DataRow(12.0, "12")]
	[DataRow("12", "12")]
	[DataRow(" 12 ", " 12 ")]
	[DataRow("abc", "abc")]
	[DataRow(null, null)]
	public void GetString(object? value, string? str)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.AreEqual(str, dos.GetString());
	}

	/// <summary>
	/// Checks that <see cref="DoubleOrString.ToString"/> returns the original text or the formatted
	/// number, and an empty string for the null value.
	/// </summary>
	[TestMethod]
	[DataRow(12.5, "12.5")]
	[DataRow(" 12 ", " 12 ")]
	[DataRow("abc", "abc")]
	[DataRow("", "")]
	[DataRow(null, "")]
	public void FormatAsString(object? value, string expected)
	{
		var dos = DoubleOrString.Convert(value);

		string str = dos.ToString();

		Assert.AreEqual(expected, str);
	}

	/// <summary>
	/// Checks whether a value is a finite or an infinite number, where a string constructed without
	/// conversion is neither.
	/// </summary>
	[TestMethod]
	[DynamicData(nameof(NumberKindRows))]
	public void TellFiniteFromInfiniteNumbers(DoubleOrString dos, bool isFinite, bool isInfinite)
	{
		Assert.AreEqual(isFinite, dos.IsFiniteNumber);
		Assert.AreEqual(isInfinite, dos.IsInfiniteNumber);
	}

	/// <summary>
	/// Checks whether two values are equal through both Equals methods and the equality operators,
	/// where a string constructed without conversion differs from a converted numeric string.
	/// </summary>
	[TestMethod]
	[DynamicData(nameof(EqualityRows))]
	public void BeEqual(DoubleOrString da, DoubleOrString db, bool equals)
	{
		Assert.AreEqual(equals, da.Equals(db));
		Assert.AreEqual(equals, da.Equals((object?)db));
		Assert.IsFalse(da.Equals(this));
		Assert.AreEqual(equals, da == db);
		Assert.AreEqual(!equals, da != db);
	}

	/// <summary>
	/// Checks that equal values, also a number and a numeric string of that number, have the same
	/// hash code.
	/// </summary>
	[TestMethod]
	[DataRow(5.0, "5.0")]
	[DataRow("abc", "abc")]
	public void HaveEqualHashCodesWhenEqual(object? a, object? b)
	{
		var da = DoubleOrString.Convert(a);
		var db = DoubleOrString.Convert(b);

		Assert.AreEqual(da, db);
		Assert.AreEqual(da.GetHashCode(), db.GetHashCode());
	}
}
