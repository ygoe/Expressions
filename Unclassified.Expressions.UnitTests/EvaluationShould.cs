using Unclassified.Expressions.AstNodes;
using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

/// <summary>
/// Tests the evaluation of expressions from the input string to the result value.
/// </summary>
[TestClass]
public sealed class EvaluationShould
{
	/// <summary>
	/// Checks that each binary operator calculates the expected result from number operands,
	/// including infinite results and logical results as 1 or 0.
	/// </summary>
	[TestMethod]
	[DataRow("1 + 23", 24.0)]
	[DataRow("1 + 2 * 3", 7.0)]
	[DataRow("1 + 2 * 3 - 4", 3.0)]
	[DataRow("1 + 2 * (3 - 4)", -1.0)]
	[DataRow("10 / 2 - 2", 3.0)]
	[DataRow("1 << 4", 16.0)]
	[DataRow("32 >> 2", 8.0)]
	[DataRow("17 % 5", 2.0)]
	[DataRow("-7 % 3", 2.0)]
	[DataRow("7 % -3", -2.0)]
	[DataRow("1 / 0", double.PositiveInfinity)]
	[DataRow("-1 / 0", double.NegativeInfinity)]
	[DataRow("1 / -0", double.NegativeInfinity)]
	[DataRow("1 // 0", double.PositiveInfinity)]
	[DataRow("-1 // 0", double.NegativeInfinity)]
	[DataRow("10 ** 400", double.PositiveInfinity)]
	[DataRow(@"("""" .. -(10 ** 400)) - 1", double.NegativeInfinity)]
	[DataRow("5 // 3", 1.0)]
	[DataRow("6 // 3", 2.0)]
	[DataRow("-3 // 3", -1.0)]
	[DataRow("-5 // 3", -2.0)]
	[DataRow("10 ** 3", 1000.0)]
	[DataRow("2 ** 3 ** 2", 512.0)]
	[DataRow("2 ** -1", 0.5)]
	[DataRow("(-2) ** 2", 4.0)]
	[DataRow("-(2 ** 2)", -4.0)]
	[DataRow("3 ^ 6", 5.0)]
	[DataRow("1 | 2 | 4", 7.0)]
	[DataRow("15 & 5", 5.0)]
	[DataRow("15 && 5", 1.0)]
	[DataRow("15 && 0", 0.0)]
	[DataRow("15 && \"\"", 0.0)]
	[DataRow("15 && \"a\"", 1.0)]
	[DataRow("15 || 0", 1.0)]
	[DataRow("15 || \"\"", 1.0)]
	[DataRow("15 ^^ 0", 1.0)]
	[DataRow("0 ^^ 0", 0.0)]
	[DataRow("0 ^^ 2", 1.0)]
	[DataRow("0 || 0", 0.0)]
	[DataRow("\"\" || 0", 0.0)]
	[DataRow("\"a\" || 0", 1.0)]
	[DataRow("3 ?? 4", 3.0)]
	[DataRow("null ?? 2", 2.0)]
	[DataRow("null ?? null", null)]
	public void ApplyBinaryOperatorToNumbers(string expression, object? expectedResult)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	/// <summary>
	/// Checks that each escape sequence in a string literal resolves to its character.
	/// </summary>
	[TestMethod]
	[DataRow(@"""a\x20b""", "a b")]
	[DataRow(@"""\u0041\u00e4""", "A\u00e4")]
	[DataRow(@"""a\u2030""", "a\u2030")]
	[DataRow(@"""\e""", "\e")]
	[DataRow(@"""\n""", "\n")]
	[DataRow(@"""\r""", "\r")]
	[DataRow(@"""\t""", "\t")]
	[DataRow(@"""\""""", "\"")]
	[DataRow(@"""\\""", "\\")]
	public void ResolveEscapeSequence(string expression, string expectedResult)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(expectedResult, actualResult.GetString());
	}

	/// <summary>
	/// Checks that binary operators repeat, add or logically combine string operands, where a
	/// numeric string counts as its number.
	/// </summary>
	[TestMethod]
	[DataRow(@"""abc"" * 3", "abcabcabc")]
	[DataRow(@"""2"" * ""abc""", "abcabc")]
	[DataRow(@"""ab"" * 1.6", "abab")]
	[DataRow(@"""2"" * null", null)]
	[DataRow(@"""1 "" + "" 2""", 3.0)]
	[DataRow(@"""0"" && 1", 0.0)]
	[DataRow(@"""a"" && ""b""", 1.0)]
	[DataRow(@"null && null", 0.0)]
	[DataRow(@"null || null", 0.0)]
	[DataRow(@"""a"" ^^ ""b""", 0.0)]
	[DataRow(@"null ^^ null", 0.0)]
	public void ApplyBinaryOperatorToStrings(string expression, object? expectedResult)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	/// <summary>
	/// Checks that repeating a string zero or a negative number of times yields an empty string,
	/// with the count on either side of the operator.
	/// </summary>
	[TestMethod]
	[DataRow(@"""ab"" * 0")]
	[DataRow(@"""ab"" * -1")]
	[DataRow(@"-2 * ""ab""")]
	public void RepeatStringZeroTimesForNonPositiveCount(string expression)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual("", actualResult.GetString());
	}

	/// <summary>
	/// Checks that a string can be repeated to exactly <see cref="MultiplyOpNode.MaxRepeatLength"/>
	/// characters.
	/// </summary>
	[TestMethod]
	public void RepeatStringUpToMaximumLength()
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(@"""ab"" * 524288", context);

		Assert.HasCount(MultiplyOpNode.MaxRepeatLength, actualResult.GetString()!);
	}

	/// <summary>
	/// Checks that concatenation joins numbers, strings and null as text, and binds more weakly
	/// than addition and more strongly than a shift.
	/// </summary>
	[TestMethod]
	[DataRow(@"""abc""..12", "abc12")]
	[DataRow(@"4 .. ""x"" .. 0", "4x0")]
	[DataRow(@"""1"" .. ""2""", "12")]
	[DataRow("1..2", "12")]
	[DataRow(@"""1,50"" .. """"", "1,50")]
	[DataRow(@"null .. ""a""", "a")]
	[DataRow("null .. null", "")]
	[DataRow(@"""Total: "" .. 1 + 2", "Total: 3")]
	[DataRow("1 .. 2 << 1", 24.0)]
	public void ConcatenateValues(string expression, object? expectedResult)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(ToDoubleOrString(expectedResult), actualResult);
	}

	/// <summary>
	/// Checks that each comparison operator compares two numbers and yields 1 or 0.
	/// </summary>
	[TestMethod]
	[DataRow("1 == 1", 1.0)]
	[DataRow("2 == 3", 0.0)]
	[DataRow("1 != 1", 0.0)]
	[DataRow("2 != 3", 1.0)]
	[DataRow("2 < 3", 1.0)]
	[DataRow("2 < 2", 0.0)]
	[DataRow("2 <= 3", 1.0)]
	[DataRow("2 <= 2", 1.0)]
	[DataRow("2 <= 1", 0.0)]
	[DataRow("4 > 3", 1.0)]
	[DataRow("4 > 4", 0.0)]
	[DataRow("4 >= 3", 1.0)]
	[DataRow("4 >= 4", 1.0)]
	[DataRow("4 >= 5", 0.0)]
	[DataRow("25 < -6", 0.0)]
	public void CompareNumbers(string expression, object? expectedResult)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	/// <summary>
	/// Checks that comparisons with strings compare numeric strings as numbers and other values as
	/// text, and that null equals only null and is neither less nor greater than a string.
	/// </summary>
	[TestMethod]
	[DataRow(@"1 == ""1""", 1.0)]
	[DataRow(@"1 == "" 1""", 1.0)]
	[DataRow(@"1 == ""1 """, 1.0)]
	[DataRow(@"1 == ""1a""", 0.0)]
	[DataRow(@"""a"" == ""a""", 1.0)]
	[DataRow(@"""a"" == ""b""", 0.0)]
	[DataRow(@"""a"" == null", 0.0)]
	[DataRow(@"null == ""a""", 0.0)]
	[DataRow(@"null == """"", 0.0)]
	[DataRow(@"1 != ""1a""", 1.0)]
	[DataRow(@"""a"" != ""a""", 0.0)]
	[DataRow(@"null != """"", 1.0)]
	[DataRow(@"""10"" > ""9""", 1.0)]
	[DataRow(@"1 < ""2b""", 1.0)]
	[DataRow(@"""a"" < ""bb""", 1.0)]
	[DataRow(@"null < ""bb""", 0.0)]
	[DataRow(@"1 <= ""a""", 1.0)]
	[DataRow(@"""a"" <= ""a""", 1.0)]
	[DataRow(@"""b"" <= ""aa""", 0.0)]
	[DataRow(@"null <= ""bb""", 0.0)]
	[DataRow(@"1 > ""2b""", 0.0)]
	[DataRow(@"""a"" > ""a""", 0.0)]
	[DataRow(@"""b"" > ""aa""", 1.0)]
	[DataRow(@"null > ""bb""", 0.0)]
	[DataRow(@"1 >= ""a""", 0.0)]
	[DataRow(@"""a"" >= ""a""", 1.0)]
	[DataRow(@"""b"" >= ""aa""", 1.0)]
	[DataRow(@"null >= ""bb""", 0.0)]
	[DataRow(@"""bb"" > null", 0.0)]
	[DataRow(@"null == null", 1.0)]
	[DataRow(@"null != null", 0.0)]
	[DataRow(@"1.5 == ""1,5""", 1.0)]
	public void CompareStrings(string expression, object? expectedResult)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	/// <summary>
	/// Checks that the boolean not, negation and bitwise not operators yield the expected results,
	/// also when repeated.
	/// </summary>
	[TestMethod]
	[DataRow("!2", 0.0)]
	[DataRow("!0", 1.0)]
	[DataRow("!\"\"", 1.0)]
	[DataRow("!\"a\"", 0.0)]
	[DataRow("!null", 1.0)]
	[DataRow("!!2", 1.0)]
	[DataRow("!!0", 0.0)]
	[DataRow("--2", 2.0)]
	[DataRow("~255", (double)unchecked((int)0xFFFFFF00))]
	public void ApplyUnaryOperator(string expression, object? expectedResult)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	/// <summary>
	/// Checks that bitwise operators truncate and wrap their operands to 32-bit integers like
	/// JavaScript, with infinity as 0.
	/// </summary>
	[TestMethod]
	[DataRow("2.7 | 0", 2.0)]
	[DataRow("-2.7 | 0", -2.0)]
	[DataRow("2147483648 | 0", -2147483648.0)]
	[DataRow("4294967296 | 0", 0.0)]
	[DataRow("1 << 31", -2147483648.0)]
	[DataRow("1 << 32", 1.0)]
	[DataRow("~4294967295", 0.0)]
	[DataRow("10 ** 400 | 0", 0.0)]
	public void ConvertBitwiseOperandsLikeJavaScript(string expression, double expectedResult)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(expectedResult, actualResult.Number);
	}

	/// <summary>
	/// Checks that each arithmetic and bitwise operator returns null for an undefined variable as
	/// an operand, also before a division by zero and through a nested operation.
	/// </summary>
	[TestMethod]
	[DataRow("c + 1")]
	[DataRow("1 - c")]
	[DataRow("c * 2")]
	[DataRow(@"""ab"" * c")]
	[DataRow("c / 0")]
	[DataRow("2 // c")]
	[DataRow("c % 2")]
	[DataRow("c ** 2")]
	[DataRow("c & 1")]
	[DataRow("1 | c")]
	[DataRow("c ^ 1")]
	[DataRow("c << 1")]
	[DataRow("1 >> c")]
	[DataRow("-c")]
	[DataRow("~c")]
	[DataRow("(c + 1) * 2")]
	public void ReturnNullForNullOperandOfNumberOperator(string expression)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.IsTrue(actualResult.IsNull);
	}

	/// <summary>
	/// Checks that a variable evaluates to its value from the context, and an undefined one to
	/// null.
	/// </summary>
	[TestMethod]
	[DataRow("a + 10", 11.0)]
	[DataRow("a + b", 3.0)]
	[DataRow("c", null)]
	public void ReadVariable(string expression, object? expectedValue)
	{
		var context = new EvaluationContext();
		context.Variables["a"] = 1;
		context.Variables["b"] = 2;

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(ToDoubleOrString(expectedValue), actualResult);
	}

	/// <summary>
	/// Checks that a string variable with a numeric text counts as a number for addition and
	/// subtraction, but as text for concatenation, repetition and comparisons.
	/// </summary>
	[TestMethod]
	[DataRow("text - 1", 4.0)]
	[DataRow("text + 1", 6.0)]
	[DataRow("text .. 1", "5.01")]
	[DataRow("text * 2", "5.05.0")]
	[DataRow("text == 5", 0.0)]
	[DataRow(@"text == ""5.0""", 1.0)]
	[DataRow("text < 10", 0.0)]
	public void UseStringWithoutNumberValueAsNumberOnlyWhereNeeded(
		string expression,
		object? expectedValue)
	{
		var context = new EvaluationContext();
		context.Variables["text"] = new DoubleOrString("5.0");

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(ToDoubleOrString(expectedValue), actualResult);
	}

	/// <summary>
	/// Checks that an assignment stores the value in the context and yields that value.
	/// </summary>
	[TestMethod]
	[DataRow("a = 10", "a", 10.0)]
	[DataRow("def = \"DEF\"", "def", "DEF")]
	public void AssignVariable(string expression, string variableName, object? expectedResult)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
		Assert.AreEqual(DoubleOrString.Convert(expectedResult), context.Variables[variableName]);
	}

	/// <summary>
	/// Checks that a chained assignment stores the value in each of its variables and yields it.
	/// </summary>
	[TestMethod]
	public void AssignChainedVariables()
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate("a = b = 5", context);

		Assert.AreEqual(new DoubleOrString(5.0), actualResult);
		Assert.AreEqual(new DoubleOrString(5), context.Variables["a"]);
		Assert.AreEqual(new DoubleOrString(5), context.Variables["b"]);
		Assert.IsFalse(context.Variables.ContainsKey("c"));
	}

	/// <summary>
	/// Checks that the variables that one expression assigns are available to the following
	/// expressions evaluated with the same context.
	/// </summary>
	[TestMethod]
	public void KeepVariablesAcrossExpressions()
	{
		var context = new EvaluationContext();
		context.Variables["x"] = 20;
		var tokenLists = GetTokens(
			"""
			a = 5
			b = a + x
			x = x * 2
			x = x + b
			""");

		foreach (var tokens in tokenLists)
		{
			var parser = new Parser(tokens);
			var ast = parser.ParseExpression();
			ast.Evaluate(context);
		}

		Assert.AreEqual(65.0, context.Variables["x"]);
	}

	/// <summary>
	/// Checks that a function call passes its arguments, also none, to the function of the context
	/// and yields its result.
	/// </summary>
	[TestMethod]
	[DataRow("abs(30)", 30.0)]
	[DataRow("abs(-40)", 40.0)]
	[DataRow("sum()", 0.0)]
	[DataRow("sum(1)", 1.0)]
	[DataRow("sum(1, 3)", 4.0)]
	[DataRow("sum(1, 3, \"5\")", 9.0)]
	public void CallFunction(string expression, object? expectedResult)
	{
		var context = new EvaluationContext();
		context.Functions["abs"] = (argCount, args) =>
		{
			if (argCount != 1)
				throw new ArgumentException("The abs function expects exactly 1 argument.");
			return Math.Abs(args.First().GetNumber());
		};
		context.Functions["sum"] = (argCount, args) => args.Sum(a => a.GetNumber());

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	/// <summary>
	/// Checks that the logical and, or and null-coalescing operators do not evaluate their right
	/// operand when the left one decides the result.
	/// </summary>
	[TestMethod]
	[DataRow("0 && fail()", 0.0)]
	[DataRow(@""""" && fail()", 0.0)]
	[DataRow("null && fail()", 0.0)]
	[DataRow("2 || fail()", 1.0)]
	[DataRow(@"""a"" || fail()", 1.0)]
	[DataRow("0 ?? fail()", 0.0)]
	[DataRow(@""""" ?? fail()", "")]
	public void SkipRightOperandOfDecidedOperator(string expression, object? expectedResult)
	{
		var context = CreateLazinessTestContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	/// <summary>
	/// Checks that the logical and null-coalescing operators evaluate their right operand when the
	/// left one does not decide the result.
	/// </summary>
	[TestMethod]
	[DataRow("1 && fail()")]
	[DataRow("0 || fail()")]
	[DataRow("0 ^^ fail()")]
	[DataRow("null ?? fail()")]
	public void EvaluateRightOperandOfUndecidedOperator(string expression)
	{
		var context = CreateLazinessTestContext();

		Assert.ThrowsExactly<ExpressionEvaluationException>(() => Evaluate(expression, context));
	}

	/// <summary>
	/// Checks that a function argument that the function does not read is not evaluated.
	/// </summary>
	[TestMethod]
	public void SkipUnaccessedFunctionArgument()
	{
		var context = CreateLazinessTestContext();

		DoubleOrString actualResult = Evaluate("pick(1, fail(), 5)", context);

		Assert.AreEqual(new DoubleOrString(5.0), actualResult);
	}

	/// <summary>
	/// Checks that enumerating the arguments of a function evaluates them from left to right.
	/// </summary>
	[TestMethod]
	public void EvaluateEnumeratedFunctionArgumentsInOrder()
	{
		var context = new EvaluationContext();
		context.Functions["last"] = (argCount, args) => args.Last();

		DoubleOrString actualResult = Evaluate("last(a = 1, a = 2)", context);

		Assert.AreEqual(new DoubleOrString(2.0), actualResult);
		Assert.AreEqual(new DoubleOrString(2.0), context.Variables["a"]);
	}

	/// <summary>
	/// Checks that a function argument that the function reads twice is evaluated only once.
	/// </summary>
	[TestMethod]
	public void EvaluateFunctionArgumentOnlyOnce()
	{
		var context = CreateLazinessTestContext();
		context.Variables["n"] = 0;

		DoubleOrString actualResult = Evaluate("twice(n = n + 1)", context);

		Assert.AreEqual(new DoubleOrString(2.0), actualResult);
		Assert.AreEqual(new DoubleOrString(1.0), context.Variables["n"]);
	}

	/// <summary>
	/// Checks that a reference evaluates to the value of its name without the <c>!</c> modifier
	/// from the context, and an undefined one to null.
	/// </summary>
	[TestMethod]
	[DataRow("$11", 2.0)]
	[DataRow("$12!", 3.0)]
	[DataRow("5 + #23", 9.0)]
	[DataRow("$999", null)]
	public void ReadReference(string expression, object? expectedResult)
	{
		var context = new EvaluationContext();
		context.References["$11"] = 2.0;
		context.References["$12"] = 3.0;
		context.References["#23"] = 4.0;

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	/// <summary>
	/// Converts an expected value of a data row without parsing a numeric string, unlike
	/// <see cref="DoubleOrString.Convert"/>.
	/// </summary>
	private static DoubleOrString ToDoubleOrString(object? value) =>
		value is double d ? new DoubleOrString(d) : new DoubleOrString(value as string);
}
