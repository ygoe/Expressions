using static Unclassified.Expressions.UnitTests.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class ParserShouldEvaluate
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
	public void NumberOperators(string expression, object? expectedResult)
	{
		var tokens = GetFirstTokens(expression);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();

		DoubleOrString actualResult = ast.Evaluate(context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	[TestMethod]
	[DataRow(@"""a\x20b""", "a b")]
	[DataRow(@"""a\u2030""", "a\u2030")]
	[DataRow(@"""abc""+12", "abc12")]
	[DataRow(@"4 + ""x"" + 0", "4x0")]
	[DataRow(@"""abc"" + ""\t""", "abc\t")]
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
	[DataRow(@"""1 "" + "" a""", "1  a")]
	[DataRow(@"""a"" && ""b""", 1.0)]
	[DataRow(@"null && null", 0.0)]
	[DataRow(@"null || null", 0.0)]
	[DataRow(@"""a"" ^^ ""b""", 0.0)]
	[DataRow(@"null ^^ null", 0.0)]
	public void StringOperators(string expression, object? expectedResult)
	{
		var tokens = GetFirstTokens(expression);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();

		DoubleOrString actualResult = ast.Evaluate(context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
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
	public void NumberComparisons(string expression, object? expectedResult)
	{
		var tokens = GetFirstTokens(expression);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();

		DoubleOrString actualResult = ast.Evaluate(context);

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
	public void StringComparisons(string expression, object? expectedResult)
	{
		var tokens = GetFirstTokens(expression);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();

		DoubleOrString actualResult = ast.Evaluate(context);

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
	public void UnaryOperators(string expression, object? expectedResult)
	{
		var tokens = GetFirstTokens(expression);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();

		DoubleOrString actualResult = ast.Evaluate(context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	[TestMethod]
	[DataRow("a + 10", 11.0)]
	[DataRow("20 + b", 22.0)]
	[DataRow("a + b", 3.0)]
	[DataRow("c", null)]
	[DataRow("c + 1", "1")]
	[DataRow("1 + c", "1")]
	public void Variables(string expression, object? expectedValue)
	{
		var tokens = GetFirstTokens(expression);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();
		context.Variables["a"] = 1;
		context.Variables["b"] = 2;

		DoubleOrString actualResult = ast.Evaluate(context);

		DoubleOrString expectedResult =
			expectedValue is double d ?
			new DoubleOrString(d) :
			new DoubleOrString(expectedValue as string);
		Assert.AreEqual(expectedResult, actualResult);
	}

	[TestMethod]
	[DataRow("text - 1", 4.0)]
	[DataRow("text + 1", "5.01")]
	[DataRow("text * 2", "5.05.0")]
	[DataRow("text == 5", 0.0)]
	[DataRow(@"text == ""5.0""", 1.0)]
	[DataRow("text < 10", 0.0)]
	public void StringWithoutNumberValue(string expression, object? expectedValue)
	{
		var tokens = GetFirstTokens(expression);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();
		context.Variables["text"] = new DoubleOrString("5.0");

		DoubleOrString actualResult = ast.Evaluate(context);

		DoubleOrString expectedResult =
			expectedValue is double d ?
			new DoubleOrString(d) :
			new DoubleOrString(expectedValue as string);
		Assert.AreEqual(expectedResult, actualResult);
	}

	[TestMethod]
	[DataRow("+ 10", 14.0)]
	[DataRow("- 1", 3.0)]
	[DataRow("-1", 3.0)]
	[DataRow("* 2", 8.0)]
	[DataRow("* 2 + ten", 18.0)]
	[DataRow("1 + value * 2", 9.0)]
	public void ImplicitVariable(string expression, object? expectedValue)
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

		DoubleOrString expectedResult =
			expectedValue is double d ?
			new DoubleOrString(d) :
			new DoubleOrString(expectedValue as string);
		Assert.AreEqual(expectedResult, actualResult);
	}

	[TestMethod]
	[DataRow("a = 10", "a", 10.0)]
	[DataRow("def = \"DEF\"", "def", "DEF")]
	public void Assignments(string expression, string variableName, object? expectedResult)
	{
		var tokens = GetFirstTokens(expression);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();

		DoubleOrString actualResult = ast.Evaluate(context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
		Assert.AreEqual(DoubleOrString.Convert(expectedResult), context.Variables[variableName]);
	}

	[TestMethod]
	public void ChainedAssignments()
	{
		var tokens = GetFirstTokens("a = b = 5");
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();

		DoubleOrString actualResult = ast.Evaluate(context);

		Assert.AreEqual(new DoubleOrString(5.0), actualResult);
		Assert.AreEqual(new DoubleOrString(5), context.Variables["a"]);
		Assert.AreEqual(new DoubleOrString(5), context.Variables["b"]);
		Assert.IsFalse(context.Variables.ContainsKey("c"));
	}

	[TestMethod]
	[DataRow("abs(30)", 30.0)]
	[DataRow("abs(-40)", 40.0)]
	[DataRow("sum()", 0.0)]
	[DataRow("sum(1)", 1.0)]
	[DataRow("sum(1, 3)", 4.0)]
	[DataRow("sum(1, 3, \"5\")", 9.0)]
	public void FunctionCalls(string expression, object? expectedResult)
	{
		var tokens = GetFirstTokens(expression);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();
		context.Functions["abs"] = (argCount, args) =>
		{
			if (argCount != 1)
				throw new ArgumentException("The abs function expects exactly 1 argument.");
			return Math.Abs(ConvertToDouble(args.First()));
		};
		context.Functions["sum"] = (argCount, args) =>
		{
			return args.Select(a => (double?)ConvertToDouble(a)).Sum() ?? 0;
		};

		DoubleOrString actualResult = ast.Evaluate(context);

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

		DoubleOrString actualResult = EvaluateExpression(expression, context);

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

		Assert.Throws<ExpressionEvaluationException>(() => EvaluateExpression(expression, context));
	}

	[TestMethod]
	public void SkipFunctionArgumentNotAccessed()
	{
		var context = CreateLazinessTestContext();

		DoubleOrString actualResult = EvaluateExpression("pick(1, fail(), 5)", context);

		Assert.AreEqual(new DoubleOrString(5.0), actualResult);
	}

	[TestMethod]
	public void FailWithInnermostFunctionOnAccessedFailingArgument()
	{
		var context = CreateLazinessTestContext();

		var ex = Assert.Throws<ExpressionEvaluationException>(
			() => EvaluateExpression("pick(0, fail(), 5)", context));

		Assert.IsInstanceOfType<InvalidOperationException>(ex.InnerException);
		StringAssert.Contains(ex.Message, "\"fail\"");
	}

	[TestMethod]
	public void EvaluateFunctionArgumentOnlyOnce()
	{
		var context = CreateLazinessTestContext();
		context.Variables["n"] = 0;

		DoubleOrString actualResult = EvaluateExpression("twice(n = n + 1)", context);

		Assert.AreEqual(new DoubleOrString(2.0), actualResult);
		Assert.AreEqual(new DoubleOrString(1.0), context.Variables["n"]);
	}

	[TestMethod]
	[DataRow("$11", 2.0)]
	[DataRow("$12!", 3.0)]
	[DataRow("5 + #23", 9.0)]
	[DataRow("$999", null)]
	public void References(string expression, object? expectedResult)
	{
		var tokens = GetFirstTokens(expression);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();
		context.References["$11"] = 2.0;
		context.References["$12"] = 3.0;
		context.References["#23"] = 4.0;

		DoubleOrString actualResult = ast.Evaluate(context);

		Assert.AreEqual(DoubleOrString.Convert(expectedResult), actualResult);
	}

	[TestMethod]
	public void MultipleAssignments()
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
	/// Creates a context with functions that show which arguments are evaluated: <c>fail()</c>
	/// throws, <c>pick(i, …)</c> returns argument i + 1 by index, and <c>twice(x)</c> returns the
	/// sum of reading its argument twice.
	/// </summary>
	private static EvaluationContext CreateLazinessTestContext()
	{
		var context = new EvaluationContext();
		context.Functions["fail"] = (argCount, args) =>
			throw new InvalidOperationException("Evaluated.");
		context.Functions["pick"] = (argCount, args) =>
		{
			var argsList = (IReadOnlyList<DoubleOrString>)args;
			return argsList[(int)argsList[0].Number + 1];
		};
		context.Functions["twice"] = (argCount, args) =>
		{
			var argsList = (IReadOnlyList<DoubleOrString>)args;
			return argsList[0].Number + argsList[0].Number;
		};
		return context;
	}

	private static DoubleOrString EvaluateExpression(string expression, EvaluationContext context)
	{
		var tokens = GetFirstTokens(expression);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		return ast.Evaluate(context);
	}
}
