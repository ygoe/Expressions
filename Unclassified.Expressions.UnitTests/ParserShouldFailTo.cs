using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class ParserShouldFailTo
{
	[TestMethod]
	[DataRow(@"1 ""a""", 1, 3)]
	[DataRow("()", 1, 2)]
	public void ParseUnexpectedToken(string input, int line, int column)
	{
		var parser = new Parser(GetFirstTokens(input));

		var ex = Assert.ThrowsExactly<FormatException>(() => parser.ParseExpression());

		Assert.Contains("Unexpected token type", ex.Message);
		AssertPosition(ex, line, column);
	}

	[TestMethod]
	[DataRow("1 ! 2", 1, 3)]
	[DataRow("(1 ~ 2)", 1, 4)]
	public void ParseUnaryOperatorAsBinaryOperator(string input, int line, int column)
	{
		var parser = new Parser(GetFirstTokens(input));

		var ex = Assert.ThrowsExactly<FormatException>(() => parser.ParseExpression());

		Assert.Contains("Unexpected token type Operator", ex.Message);
		AssertPosition(ex, line, column);
	}

	[TestMethod]
	[DataRow("* 2", 1, 1)]
	[DataRow("1 + / 2", 1, 5)]
	public void ParseBinaryOperatorAsUnaryOperator(string input, int line, int column)
	{
		var parser = new Parser(GetFirstTokens(input));

		var ex = Assert.ThrowsExactly<FormatException>(() => parser.ParseExpression());

		Assert.Contains("Unexpected token type Operator", ex.Message);
		AssertPosition(ex, line, column);
	}

	[TestMethod]
	[DataRow("f(a b)", 1, 5)]
	[DataRow(@"f(""a"" ""b"")", 1, 7)]
	public void ParseFunctionArgumentsWithoutComma(string input, int line, int column)
	{
		var parser = new Parser(GetFirstTokens(input));

		var ex = Assert.ThrowsExactly<FormatException>(() => parser.ParseExpression());

		Assert.Contains("instead of ParenthesisClose", ex.Message);
		AssertPosition(ex, line, column);
	}

	[TestMethod]
	[DataRow("f(,1)", 1, 3)]
	[DataRow("f(1,)", 1, 5)]
	[DataRow("f(1,,2)", 1, 5)]
	public void ParseFunctionCallWithEmptyArgument(string input, int line, int column)
	{
		var parser = new Parser(GetFirstTokens(input));

		var ex = Assert.ThrowsExactly<FormatException>(() => parser.ParseExpression());

		Assert.Contains("Unexpected token type", ex.Message);
		AssertPosition(ex, line, column);
	}

	[TestMethod]
	public void ParseIncompleteExpression()
	{
		var parser = new Parser(GetFirstTokens("1 +"));

		var ex = Assert.ThrowsExactly<FormatException>(() => parser.ParseExpression());

		Assert.Contains("Unexpected end", ex.Message);
	}

	[TestMethod]
	[DataRow("-2 ** 2", 1, 4)]
	[DataRow("- x ** 2", 1, 5)]
	[DataRow("!x ** 2", 1, 4)]
	[DataRow("~x ** 2", 1, 4)]
	[DataRow("--x ** 2", 1, 5)]
	[DataRow("a * -b ** 2", 1, 8)]
	[DataRow("2 ** -1 ** 2", 1, 9)]
	public void ParseUnaryOperationAsBaseOfPower(string input, int line, int column)
	{
		var parser = new Parser(GetFirstTokens(input));

		var ex = Assert.ThrowsExactly<FormatException>(() => parser.ParseExpression());

		Assert.Contains("requires parentheses around a unary operation", ex.Message);
		AssertPosition(ex, line, column);
	}

	[TestMethod]
	[DataRow("1 = 2", 1, 3)]
	[DataRow("a + b = 1", 1, 7)]
	[DataRow("f() = 1", 1, 5)]
	public void ParseAssignmentToNonVariable(string input, int line, int column)
	{
		var parser = new Parser(GetFirstTokens(input));

		var ex = Assert.ThrowsExactly<FormatException>(() => parser.ParseExpression());

		Assert.Contains("Unexpected token type Assignment", ex.Message);
		AssertPosition(ex, line, column);
	}

	[TestMethod]
	public void ParseOtherTokenInsteadOfClosingParenthesis()
	{
		var parser = new Parser(GetFirstTokens("(a b)"));

		var ex = Assert.ThrowsExactly<FormatException>(() => parser.ParseExpression());

		Assert.Contains(
			"Unexpected token type Identifier \"b\" instead of ParenthesisClose",
			ex.Message);
		AssertPosition(ex, 1, 4);
	}

	// The lexer rejects an unclosed parenthesis, so this test builds the tokens directly, like an
	// application that passes its own tokens to the parser.
	[TestMethod]
	public void ParseUnclosedParenthesis()
	{
		List<Token> tokens =
		[
			new Token(TokenType.ParenthesisOpen, "(", new LineCol(1, 1)),
			new Token(TokenType.Number, "0", new LineCol(1, 2))
		];
		var parser = new Parser(tokens);

		var ex = Assert.ThrowsExactly<FormatException>(() => parser.ParseExpression());

		Assert.Contains("Unexpected end", ex.Message);
	}
}
