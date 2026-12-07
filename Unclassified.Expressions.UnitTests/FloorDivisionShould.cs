namespace Unclassified.Expressions.UnitTests;

/// <summary>
/// Tests the floor division and remainder of the <c>//</c> and <c>%</c> operators.
/// </summary>
/// <remarks>
/// The expected values are the results of Python for the same operands.
/// </remarks>
[TestClass]
public sealed class FloorDivisionShould
{
	/// <summary>
	/// Checks that the quotient rounds down and the remainder takes the sign of the divisor, for
	/// every combination of signs and for fractional operands.
	/// </summary>
	[TestMethod]
	[DataRow(7.0, 3.0, 2.0, 1.0)]
	[DataRow(-7.0, 3.0, -3.0, 2.0)]
	[DataRow(7.0, -3.0, -3.0, -2.0)]
	[DataRow(-7.0, -3.0, 2.0, -1.0)]
	[DataRow(6.0, 3.0, 2.0, 0.0)]
	[DataRow(-7.5, 2.0, -4.0, 0.5)]
	[DataRow(1.0, 0.1, 9.0, 0.09999999999999995)]
	public void DivideLikePython(double dividend, double divisor, double quotient, double remainder)
	{
		var result = FloorDivision.Divide(dividend, divisor);

		Assert.AreEqual(quotient, result.Quotient);
		Assert.AreEqual(remainder, result.Remainder);
	}
}
