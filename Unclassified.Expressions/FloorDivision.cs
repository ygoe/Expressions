namespace Unclassified.Expressions;

/// <summary>
/// Implements the floor division and the remainder that belongs to it, like in Python.
/// </summary>
/// <remarks>
/// The <c>//</c> and <c>%</c> operators both use <see cref="Divide"/>, so that
/// <c>a == (a // b) * b + a % b</c> holds and the remainder has the sign of the divisor.
/// <para>
/// Like in CPython, the quotient is derived from the exact remainder of the C# <c>%</c> operator
/// instead of computed as <c>Math.Floor(a / b)</c>: the rounded quotient <c>1 / 0.1</c> is
/// exactly 10, although the double 0.1 fits only 9 times into 1.
/// </para>
/// </remarks>
internal static class FloorDivision
{
	/// <summary>
	/// Divides two numbers into the floored quotient and the remainder with the sign of the
	/// divisor.
	/// </summary>
	/// <param name="dividend">The number to divide.</param>
	/// <param name="divisor">The number to divide by, other than 0.</param>
	/// <returns>The quotient rounded towards negative infinity, and the remainder.</returns>
	public static (double Quotient, double Remainder) Divide(double dividend, double divisor)
	{
		double remainder = dividend % divisor;
		double quotient = (dividend - remainder) / divisor;
		if (remainder != 0)
		{
			if (divisor < 0 != remainder < 0)
			{
				remainder += divisor;
				quotient -= 1;
			}
		}
		else
		{
			remainder = Math.CopySign(0, divisor);
		}

		if (quotient == 0)
			return (Math.CopySign(0, dividend / divisor), remainder);
		double flooredQuotient = Math.Floor(quotient);
		// The quotient is an integer apart from rounding, which can leave it just below one
		if (quotient - flooredQuotient > 0.5)
			flooredQuotient += 1;
		return (flooredQuotient, remainder);
	}
}
