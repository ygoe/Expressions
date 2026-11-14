namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class DoubleOrStringShould
{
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
	[DataRow("")]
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
	public void ConstructWithDouble()
	{
		var dos = new DoubleOrString(12.5);

		Assert.IsTrue(dos.IsNumber);
		Assert.AreEqual(12.5, dos.Number);
		Assert.IsNull(dos.String);
	}

	[TestMethod]
	[DataRow("")]
	[DataRow("abc")]
	[DataRow("12ab")]
	[DataRow("0x123")]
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
	public void ParseNumber(string str, double expected)
	{
		bool isNumber = DoubleOrString.TryParseNumber(str, out double number);

		Assert.IsTrue(isNumber);
		Assert.AreEqual(expected, number);
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow(" ")]
	[DataRow("abc")]
	[DataRow("0x10")]
	[DataRow("1,000.5")]
	[DataRow("1.000,5")]
	[DataRow("1.000.000")]
	[DataRow("1,,5")]
	[DataRow("Infinity")]
	[DataRow("NaN")]
	[DataRow("1e400")]
	public void RejectNoNumber(string? str)
	{
		bool isNumber = DoubleOrString.TryParseNumber(str, out _);

		Assert.IsFalse(isNumber);
	}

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
	[DataRow(12.7, 13)]
	[DataRow("12.7", 13)]
	public void GetInteger(object? value, int number)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.AreEqual(number, dos.GetInteger());
		Assert.AreEqual(number, dos.Integer);
	}

	[TestMethod]
	[DataRow(12.0, "12")]
	[DataRow("12", "12")]
	[DataRow(" 12 ", " 12 ")]
	[DataRow("abc", "abc")]
	public void GetString(object? value, string str)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.AreEqual(str, dos.GetString());
	}

	[TestMethod]
	[DataRow(3, 3, true)]
	[DataRow(3, 4, false)]
	[DataRow("abc", "abc", true)]
	[DataRow("abc", "xy", false)]
	[DataRow("abc", 4, false)]
	public void BeEqual(object? a, object? b, bool equals)
	{
		var da = DoubleOrString.Convert(a);
		var db = DoubleOrString.Convert(b);

		Assert.AreEqual(equals, da.Equals(db));
		Assert.AreEqual(equals, da.Equals((object?)db));
		Assert.AreEqual(false, da.Equals(this));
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

	[TestMethod]
	[DataRow(null)]
	[DataRow("")]
	[DataRow("abc")]
	public void FailToGetNumber(object? value)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.Throws<FormatException>(() => dos.GetNumber());

		LineCol lineCol = new(3, 78);
		try
		{
			dos.GetNumber(lineCol);
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains($" in line {lineCol.Line}, column {lineCol.Column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow("")]
	[DataRow("abc")]
	public void FailToGetInteger(object? value)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.Throws<FormatException>(() => dos.GetInteger());
		Assert.Throws<InvalidOperationException>(() => dos.Integer);

		LineCol lineCol = new(3, 78);
		try
		{
			dos.GetInteger(lineCol);
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains($" in line {lineCol.Line}, column {lineCol.Column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}
}
