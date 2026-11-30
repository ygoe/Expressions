using Unclassified.Expressions.AstNodes;
using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class EvaluationShould
{
	[TestMethod]
	[DataRow("1 + 23", 24.0)]
	[DataRow("1 + 2 * 3", 7.0)]
	[DataRow("1 + 2 * 3 - 4", 3.0)]
	[DataRow("1 + 2 * (3 - 4)", -1.0)]
	[DataRow("10 / 2 - 2", 3.0)]
	[DataRow("1 << 4", 16.0)]
	[DataRow("32 >> 2", 8.0)]
	[DataRow("17 % 5", 2.0)]
	[DataRow("3 // 3", 1.0)]
	[DataRow("4 // 3", 1.0)]
	[DataRow("5 // 3", 1.0)]
	[DataRow("6 // 3", 2.0)]
	[DataRow("-3 // 3", -1.0)]
	[DataRow("-4 // 3", -2.0)]
	[DataRow("-5 // 3", -2.0)]
	[DataRow("10 ** 3", 1000.0)]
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

	[TestMethod]
	[DataRow(@"""a\x20b""", "a b")]
	[DataRow(@"""Aä""", "Aä")]
	[DataRow(@"""a‰""", "a‰")]
	[DataRow(@"""\e""", "\e")]
	[DataRow(@"""\n""", "\n")]
	[DataRow(@"""\r""", "\r")]
	[DataRow(@"""\t""", "\t")]
	[DataRow(@"""\""""", "\"")]
	[DataRow(@"""\\""", "\\")]
	[DataRow(@"""abc"" * 3", "abcabcabc")]
	[DataRow(@"""2"" * ""abc""", "abcabc")]
	[DataRow(@"""2"" * null", null)]
	[DataRow(@"""1 "" + "" 2""", 3.0)]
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

	[TestMethod]
	public void RepeatStringUpToMaximumLength()
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(@"""ab"" * 524288", context);

		Assert.HasCount(MultiplyOpNode.MaxRepeatLength, actualResult.GetString()!);
	}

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
	[DataRow(@"1 != ""1""", 0.0)]
	[DataRow(@"1 != "" 1""", 0.0)]
	[DataRow(@"1 != ""1 """, 0.0)]
	[DataRow(@"1 != ""1a""", 1.0)]
	[DataRow(@"""a"" != ""a""", 0.0)]
	[DataRow(@"""a"" != ""b""", 1.0)]
	[DataRow(@"""a"" != null", 1.0)]
	[DataRow(@"null != ""a""", 1.0)]
	[DataRow(@"null != """"", 1.0)]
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

	[TestMethod]
	[DataRow("!1", 0.0)]
	[DataRow("!2", 0.0)]
	[DataRow("!0", 1.0)]
	[DataRow("!\"\"", 1.0)]
	[DataRow("!\"a\"", 0.0)]
	[DataRow("!null", 1.0)]
	[DataRow("!!2", 1.0)]
	[DataRow("!!0", 0.0)]
	[DataRow("-2", -2.0)]
	[DataRow("--2", 2.0)]
	[DataRow("~255", (double)unchecked((int)0xFFFFFF00))]
	public void ApplyUnaryOperator(string expression, object? expectedResult)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	[TestMethod]
	[DataRow("2.7 | 0", 2.0)]
	[DataRow("-2.7 | 0", -2.0)]
	[DataRow("2147483648 | 0", -2147483648.0)]
	[DataRow("4294967296 | 0", 0.0)]
	[DataRow("1 << 31", -2147483648.0)]
	[DataRow("1 << 32", 1.0)]
	[DataRow("~4294967295", 0.0)]
	[DataRow("1 / 0 | 0", 0.0)]
	public void ConvertBitwiseOperandsLikeJavaScript(string expression, double expectedResult)
	{
		var context = new EvaluationContext();

		DoubleOrString actualResult = Evaluate(expression, context);

		Assert.AreEqual(expectedResult, actualResult.Number);
	}

	[TestMethod]
	[DataRow("a + 10", 11.0)]
	[DataRow("20 + b", 22.0)]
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

	[TestMethod]
	[DataRow("+ 10", 14.0)]
	[DataRow("- 1", 3.0)]
	[DataRow("-1", 3.0)]
	[DataRow("* 2", 8.0)]
	[DataRow("* 2 + ten", 18.0)]
	[DataRow("1 + value * 2", 9.0)]
	public void EvaluateTokensWithInsertedImplicitVariable(string expression, object? expectedValue)
	{
		var tokens = GetFirstTokens(expression);

		// The following part is not strictly a part of the expression parser but rather an
		// application example. It allows writing very simple expressions that only modify a
		// value with few operators sequentially without the actual variable to access the
		// source value. That variable access is inserted at the beginning implicitly.
		// Using this scheme has a few side effects, so it is not recommended for general use.

		// Insert implicit "value" variable if the expression starts with an operator.
		// To allow starting the expression with a unary operator, use the "value"
		// variable explicitly or start the expression with "(".
		if (!tokens.Any(t => t.Type == TokenType.Identifier && t.Value == "value"))
		{
			if (tokens.FirstOrDefault().Type == TokenType.Operator)
			{
				tokens.Insert(0, new Token(TokenType.Identifier, "value", default));
			}
			else if (tokens.FirstOrDefault().Type == TokenType.Number &&
				tokens.FirstOrDefault().Value.StartsWith('-'))
			{
				tokens.Insert(0, new Token(TokenType.Identifier, "value", default));
				tokens.Insert(1, new Token(TokenType.Operator, "-", default));
				tokens[2] = new Token(
					TokenType.Number,
					tokens[2].Value[1..].TrimStart(),
					new LineCol(tokens[2].LineCol.Line, tokens[2].LineCol.Column + 1));
			}
		}

		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();
		context.Variables["value"] = 4;
		context.Variables["ten"] = 10;

		DoubleOrString actualResult = ast.Evaluate(context);

		Assert.AreEqual(ToDoubleOrString(expectedValue), actualResult);
	}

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

	[TestMethod]
	public void SkipUnaccessedFunctionArgument()
	{
		var context = CreateLazinessTestContext();

		DoubleOrString actualResult = Evaluate("pick(1, fail(), 5)", context);

		Assert.AreEqual(new DoubleOrString(5.0), actualResult);
	}

	[TestMethod]
	public void EvaluateFunctionArgumentOnlyOnce()
	{
		var context = CreateLazinessTestContext();
		context.Variables["n"] = 0;

		DoubleOrString actualResult = Evaluate("twice(n = n + 1)", context);

		Assert.AreEqual(new DoubleOrString(2.0), actualResult);
		Assert.AreEqual(new DoubleOrString(1.0), context.Variables["n"]);
	}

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
