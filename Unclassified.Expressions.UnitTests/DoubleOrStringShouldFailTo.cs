using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class DoubleOrStringShouldFailTo
{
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
	public void ParseNonNumericString(string? str)
	{
		bool isNumber = DoubleOrString.TryParseNumber(str, out _);

		Assert.IsFalse(isNumber);
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow("")]
	[DataRow("abc")]
	public void GetNumberOfNonNumericValue(object? value)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.ThrowsExactly<FormatException>(() => dos.GetNumber());
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow("")]
	[DataRow("abc")]
	public void GetNumberOfNonNumericValueAtPosition(object? value)
	{
		var dos = DoubleOrString.Convert(value);

		var ex = Assert.ThrowsExactly<FormatException>(() => dos.GetNumber(new LineCol(3, 78)));

		AssertPosition(ex, 3, 78);
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow("")]
	[DataRow("abc")]
	public void GetIntegerOfNonNumericValue(object? value)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.ThrowsExactly<FormatException>(() => dos.GetInteger());
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow("")]
	[DataRow("abc")]
	public void GetIntegerOfNonNumericValueAtPosition(object? value)
	{
		var dos = DoubleOrString.Convert(value);

		var ex = Assert.ThrowsExactly<FormatException>(() => dos.GetInteger(new LineCol(3, 78)));

		AssertPosition(ex, 3, 78);
	}

	[TestMethod]
	[DataRow(null)]
	[DataRow("")]
	[DataRow("abc")]
	public void ReadIntegerOfNonNumericValue(object? value)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.ThrowsExactly<InvalidOperationException>(() => dos.Integer);
	}
}
