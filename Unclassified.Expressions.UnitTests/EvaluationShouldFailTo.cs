using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

/// <summary>
/// Tests the expressions whose evaluation fails with an exception.
/// </summary>
[TestClass]
public sealed class EvaluationShouldFailTo
{
	/// <summary>
	/// Checks that an unknown or incomplete escape sequence in a string literal fails at the
	/// position of its backslash.
	/// </summary>
	[TestMethod]
	[DataRow(@"""ab\c""", 1, 4)]
	[DataRow(@"""\x""", 1, 2)]
	[DataRow(@"""\x4""", 1, 2)]
	[DataRow(@"""ab\xZZ""", 1, 4)]
	[DataRow(@"""\u004""", 1, 2)]
	[DataRow(@"1 + ""\u00G1""", 1, 6)]
	public void EvaluateInvalidEscapeSequence(string input, int line, int column)
	{
		var context = new EvaluationContext();

		var ex = Assert.ThrowsExactly<FormatException>(() => Evaluate(input, context));

		Assert.Contains("Invalid escape sequence", ex.Message);
		AssertPosition(ex, line, column);
	}

	/// <summary>
	/// Checks that a string literal with an invalid escape sequence fails again when the same node
	/// is evaluated a second time.
	/// </summary>
	[TestMethod]
	public void EvaluateInvalidEscapeSequenceOnEveryEvaluation()
	{
		var ast = Parse(@"""ab\c""");
		var context = new EvaluationContext();
		Assert.ThrowsExactly<FormatException>(() => ast.Evaluate(context));

		var ex = Assert.ThrowsExactly<FormatException>(() => ast.Evaluate(context));

		Assert.Contains("Invalid escape sequence", ex.Message);
	}

	/// <summary>
	/// Checks that each arithmetic and bitwise operator fails at an operand that is a non-numeric
	/// or empty string.
	/// </summary>
	[TestMethod]
	[DataRow(@"1 / ""a""", 1, 5)]
	[DataRow(@"-""a""", 1, 2)]
	[DataRow(@"~""a""", 1, 2)]
	[DataRow(@"""abc"" + 12", 1, 1)]
	[DataRow(@"1 + ""a""", 1, 5)]
	[DataRow(@"""a"" - 1", 1, 1)]
	[DataRow(@""""" - 1", 1, 1)]
	[DataRow(@"1 % ""a""", 1, 5)]
	[DataRow(@"""a"" // 1", 1, 1)]
	[DataRow(@"1 ** ""a""", 1, 6)]
	[DataRow(@"""a"" & 1", 1, 1)]
	[DataRow(@"1 | ""a""", 1, 5)]
	[DataRow(@"""a"" ^ 1", 1, 1)]
	[DataRow(@"1 << ""a""", 1, 6)]
	[DataRow(@"""a"" >> 1", 1, 1)]
	public void UseNonNumericStringAsNumber(string input, int line, int column)
	{
		var context = new EvaluationContext();

		var ex = Assert.ThrowsExactly<FormatException>(() => Evaluate(input, context));

		Assert.Contains("cannot be interpreted as number", ex.Message);
		AssertPosition(ex, line, column);
	}

	/// <summary>
	/// Checks that an arithmetic operation that calculates NaN fails at its operator.
	/// </summary>
	[TestMethod]
	[DataRow("10 ** 400 + -(10 ** 400)", 1, 11)]
	[DataRow("10 ** 400 - 10 ** 400", 1, 11)]
	[DataRow("0 * 10 ** 400", 1, 3)]
	[DataRow("10 ** 400 / 10 ** 400", 1, 11)]
	[DataRow("10 ** 400 // 3", 1, 11)]
	[DataRow("10 ** 400 % 3", 1, 11)]
	[DataRow("(-1) ** 0.5", 1, 6)]
	public void CalculateResultWithoutNumber(string input, int line, int column)
	{
		var context = new EvaluationContext();

		var ex = Assert.ThrowsExactly<FormatException>(() => Evaluate(input, context));

		Assert.Contains("Result is not a number", ex.Message);
		AssertPosition(ex, line, column);
	}

	/// <summary>
	/// Checks that dividing zero by zero, and the remainder of a division by zero, fail as a
	/// division by zero at the divisor.
	/// </summary>
	[TestMethod]
	[DataRow("0 / 0", 1, 5)]
	[DataRow("0 // 0", 1, 6)]
	[DataRow("1 % 0", 1, 5)]
	[DataRow(@"5 % ""0""", 1, 5)]
	[DataRow("0 / (2 - 2)", 1, 8)]
	public void DivideWithoutNumberResult(string input, int line, int column)
	{
		var context = new EvaluationContext();

		var ex = Assert.ThrowsExactly<FormatException>(() => Evaluate(input, context));

		Assert.Contains("Division by zero", ex.Message);
		AssertPosition(ex, line, column);
	}

	/// <summary>
	/// Checks that multiplying two non-numeric strings fails at the left operand.
	/// </summary>
	[TestMethod]
	[DataRow(@"""a"" * ""b""", 1, 1)]
	public void MultiplyTwoStrings(string input, int line, int column)
	{
		var context = new EvaluationContext();

		var ex = Assert.ThrowsExactly<FormatException>(() => Evaluate(input, context));

		Assert.Contains("does not accept two string operands", ex.Message);
		AssertPosition(ex, line, column);
	}

	/// <summary>
	/// Checks that repeating a string beyond the maximum length fails at the operator, with the
	/// count on either side.
	/// </summary>
	[TestMethod]
	[DataRow(@"""ab"" * 524289", 1, 6)]
	[DataRow(@"2000000000 * ""a""", 1, 12)]
	public void RepeatStringBeyondMaximumLength(string input, int line, int column)
	{
		var context = new EvaluationContext();

		var ex = Assert.ThrowsExactly<FormatException>(() => Evaluate(input, context));

		Assert.Contains("exceeds the maximum string length", ex.Message);
		AssertPosition(ex, line, column);
	}

	/// <summary>
	/// Checks that calling a function that the context does not define fails at the function name.
	/// </summary>
	[TestMethod]
	[DataRow("f()", 1, 1)]
	[DataRow("1 + f(2)", 1, 5)]
	public void CallUndefinedFunction(string input, int line, int column)
	{
		var context = new EvaluationContext();

		var ex = Assert.ThrowsExactly<ExpressionEvaluationException>(
			() => Evaluate(input, context));

		Assert.Contains("Unknown function name \"f\"", ex.Message);
		AssertPosition(ex, line, column);
	}

	/// <summary>
	/// Checks that an exception from a function becomes the inner exception of an
	/// <see cref="ExpressionEvaluationException"/> at the position of the call.
	/// </summary>
	[TestMethod]
	public void CallFailingFunction()
	{
		var context = CreateLazinessTestContext();

		var ex = Assert.ThrowsExactly<ExpressionEvaluationException>(
			() => Evaluate("1 + fail()", context));

		Assert.IsInstanceOfType<InvalidOperationException>(ex.InnerException);
		Assert.Contains("Function \"fail\" failed with \"Evaluated.\"", ex.Message);
		AssertPosition(ex, 1, 5);
	}

	/// <summary>
	/// Checks that a <see cref="FormatException"/> from an argument that the function reads becomes
	/// the inner exception of an <see cref="ExpressionEvaluationException"/> at the call.
	/// </summary>
	[TestMethod]
	public void CallFunctionWithInvalidArgument()
	{
		var context = new EvaluationContext();
		context.Functions["f"] = (argCount, args) => args.First();

		var ex = Assert.ThrowsExactly<ExpressionEvaluationException>(
			() => Evaluate(@"f(1 / ""a"")", context));

		Assert.IsInstanceOfType<FormatException>(ex.InnerException);
		Assert.Contains("Function \"f\" failed", ex.Message);
		AssertPosition(ex, 1, 1);
	}

	/// <summary>
	/// Checks that a failing function call in an argument keeps its own
	/// <see cref="ExpressionEvaluationException"/> and position, without being wrapped again.
	/// </summary>
	[TestMethod]
	public void CallFunctionWithFailingArgument()
	{
		var context = CreateLazinessTestContext();

		var ex = Assert.ThrowsExactly<ExpressionEvaluationException>(
			() => Evaluate("pick(0, fail(), 5)", context));

		Assert.IsInstanceOfType<InvalidOperationException>(ex.InnerException);
		Assert.Contains("\"fail\"", ex.Message);
		AssertPosition(ex, 1, 9);
	}
}
