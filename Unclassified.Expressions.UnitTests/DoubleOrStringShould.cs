using System.Text.Json.Nodes;

namespace Unclassified.Expressions.UnitTests;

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

	[TestMethod]
	public void ConvertNull()
	{
		var dos = DoubleOrString.Convert(null);

		Assert.IsFalse(dos.IsNumber);
		Assert.IsNull(dos.String);
		Assert.IsTrue(dos.IsNull);
		Assert.IsTrue(dos.IsNullOrEmpty);
	}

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

	[TestMethod]
	public void ConstructNullFromNaN()
	{
		var dos = new DoubleOrString(double.NaN);

		Assert.IsTrue(dos.IsNull);
	}

	[TestMethod]
	[DataRow(12, 12.0)]
	[DataRow(-3L, -3.0)]
	public void ConvertInteger(object value, double number)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.IsTrue(dos.IsNumber);
		Assert.AreEqual(number, dos.Number);
	}

	[TestMethod]
	[DataRow(true, 1.0)]
	[DataRow(false, 0.0)]
	public void ConvertBooleanToNumber(bool value, double number)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.AreEqual(new DoubleOrString(number), dos);
	}

	[TestMethod]
	[DataRow("true", 1.0)]
	[DataRow("false", 0.0)]
	public void ConvertJsonBooleanToNumber(string json, double number)
	{
		var dos = DoubleOrString.Convert(JsonNode.Parse(json));

		Assert.AreEqual(new DoubleOrString(number), dos);
	}

	[TestMethod]
	public void ConvertJsonNumber()
	{
		var dos = DoubleOrString.Convert(JsonValue.Create(12.5));

		Assert.IsTrue(dos.IsNumber);
		Assert.AreEqual(12.5, dos.Number);
		Assert.IsNull(dos.String);
	}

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

	[TestMethod]
	public void ConvertEmptyString()
	{
		var dos = DoubleOrString.Convert("");

		Assert.IsFalse(dos.IsNumber);
		Assert.AreEqual("", dos.String);
		Assert.IsFalse(dos.IsNull);
		Assert.IsTrue(dos.IsNullOrEmpty);
	}

	[TestMethod]
	public void ConvertNumericString()
	{
		var dos = DoubleOrString.Convert(" 123.5 ");

		Assert.IsTrue(dos.IsNumber);
		Assert.AreEqual(123.5, dos.Number);
		Assert.AreEqual(" 123.5 ", dos.String);
	}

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

	[TestMethod]
	[DataRow(12.5, 12.5)]
	[DataRow("12.5", 12.5)]
	[DataRow("12,5", 12.5)]
	public void GetNumber(object? value, double number)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.AreEqual(number, dos.GetNumber());
	}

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

	[TestMethod]
	[DynamicData(nameof(CompareValuesRows))]
	public void CompareValues(DoubleOrString left, DoubleOrString right, int? expectedSign)
	{
		int? result = DoubleOrString.CompareValues(left, right);

		Assert.AreEqual(expectedSign, result != null ? Math.Sign((int)result) : null);
	}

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

	[TestMethod]
	[DynamicData(nameof(NumberKindRows))]
	public void TellFiniteFromInfiniteNumbers(DoubleOrString dos, bool isFinite, bool isInfinite)
	{
		Assert.AreEqual(isFinite, dos.IsFiniteNumber);
		Assert.AreEqual(isInfinite, dos.IsInfiniteNumber);
	}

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
