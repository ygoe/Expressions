using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

/// <summary>
/// Tests the values that cannot be parsed or used as numbers.
/// </summary>
[TestClass]
public sealed class DoubleOrStringShouldFailTo
{
	/// <summary>
	/// Checks that parsing fails for null, whitespace, text, a hex literal, a thousands separator
	/// before a decimal point, NaN and an abbreviated infinity.
	/// </summary>
	[TestMethod]
	[DataRow(null)]
	[DataRow(" ")]
	[DataRow("abc")]
	[DataRow("0x10")]
	[DataRow("1,000.5")]
	[DataRow("NaN")]
	[DataRow("inf")]
	public void ParseNonNumericString(string? str)
	{
		bool isNumber = DoubleOrString.TryParseNumber(str, out _);

		Assert.IsFalse(isNumber);
	}

	/// <summary>
	/// Checks that <see cref="DoubleOrString.GetNumber()"/> throws a <see cref="FormatException"/>
	/// for null, an empty string and a non-numeric string.
	/// </summary>
	[TestMethod]
	[DataRow(null)]
	[DataRow("")]
	[DataRow("abc")]
	public void GetNumberOfNonNumericValue(object? value)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.ThrowsExactly<FormatException>(() => dos.GetNumber());
	}

	/// <summary>
	/// Checks that getting the number of a non-numeric value at a given position fails with that
	/// position in the message.
	/// </summary>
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

	/// <summary>
	/// Checks that <see cref="DoubleOrString.GetInteger()"/> throws a <see cref="FormatException"/>
	/// for null, an empty string and a non-numeric string.
	/// </summary>
	[TestMethod]
	[DataRow(null)]
	[DataRow("")]
	[DataRow("abc")]
	public void GetIntegerOfNonNumericValue(object? value)
	{
		var dos = DoubleOrString.Convert(value);

		Assert.ThrowsExactly<FormatException>(() => dos.GetInteger());
	}

	/// <summary>
	/// Checks that getting the integer of a non-numeric value at a given position fails with that
	/// position in the message.
	/// </summary>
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

	/// <summary>
	/// Checks that reading <see cref="DoubleOrString.Integer"/> throws an
	/// <see cref="InvalidOperationException"/> for null, an empty string and a non-numeric string.
	/// </summary>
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
