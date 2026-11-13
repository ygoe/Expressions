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
	public void GetNumber(object? value, double number)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.AreEqual(number, dos.GetNumber());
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
