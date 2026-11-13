using static Unclassified.Expressions.UnitTests.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class ParserShouldFail
{
	[TestMethod]
	[DataRow(@"1 ""a""", 1, 3)]
	[DataRow("()", 1, 2)]
	[DataRow("(,)", 1, 2)]
	[DataRow("1,2", 1, 2)]
	public void ExtraContent(string input, int line, int column)
	{
		var tokens = GetFirstTokens(input);
		var parser = new Parser(tokens);

		try
		{
			parser.ParseExpression();
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("Unexpected token type"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
			if (!ex.Message.Contains($" in line {line}, column {column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}

	[TestMethod]
	[DataRow(@"""ab\c""", 1, 4)]
	public void InvalidEscapeSequence(string input, int line, int column)
	{
		var tokens = GetFirstTokens(input);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();

		try
		{
			ast.Evaluate(context);
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("Invalid escape sequence"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
			if (!ex.Message.Contains($" in line {line}, column {column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}

	[TestMethod]
	[DataRow(@"1 / ""a""", 1, 5)]
	public void InvalidNumber(string input, int line, int column)
	{
		var tokens = GetFirstTokens(input);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();

		try
		{
			ast.Evaluate(context);
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("cannot be interpreted as number"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
			if (!ex.Message.Contains($" in line {line}, column {column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}

	[TestMethod]
	[DataRow(@"""a"" * ""b""", 1, 1)]
	public void MultiplyWithTwoStrings(string input, int line, int column)
	{
		var tokens = GetFirstTokens(input);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();

		try
		{
			ast.Evaluate(context);
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("does not accept two string operands"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
			if (!ex.Message.Contains($" in line {line}, column {column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}

	[TestMethod]
	[DataRow(@"f()", 1, 1)]
	public void CallingUndefinedFunction(string input, int line, int column)
	{
		var tokens = GetFirstTokens(input);
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();
		var context = new EvaluationContext();

		try
		{
			ast.Evaluate(context);
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("Unknown function name"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
			if (!ex.Message.Contains($" in line {line}, column {column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}

	[TestMethod]
	public void End()
	{
		string input = "1 +";
		var tokens = GetFirstTokens(input);
		var parser = new Parser(tokens);

		try
		{
			parser.ParseExpression();
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("Unexpected end"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
		}
	}

	[TestMethod]
	public void EndWithIllegalTokens()
	{
		List<Token> tokens =
		[
			new Token(TokenType.ParenthesisOpen, "(", new LineCol(1, 1)),
			new Token(TokenType.Number, "0", new LineCol(1, 2))
		];
		var parser = new Parser(tokens);

		try
		{
			parser.ParseExpression();
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("Unexpected end"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
		}
	}

	[TestMethod]
	public void IllegalTokens()
	{
		List<Token> tokens =
		[
			new Token(TokenType.ParenthesisOpen, "(", new LineCol(1, 1)),
			new Token(TokenType.Number, "0", new LineCol(1, 2)),
			new Token(TokenType.Number, "0", new LineCol(1, 3))
		];
		var parser = new Parser(tokens);

		try
		{
			parser.ParseExpression();
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("Unexpected token type"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
			if (!ex.Message.Contains($" in line {tokens[2].LineCol.Line}, column {tokens[2].LineCol.Column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}

	[TestMethod]
	public void IllegalBinaryOperator()
	{
		List<Token> tokens =
		[
			new Token(TokenType.Number, "0", new LineCol(1, 1)),
			new Token(TokenType.Operator, "xy", new LineCol(1, 2)),
			new Token(TokenType.Number, "0", new LineCol(1, 4)),
		];
		var parser = new Parser(tokens);

		try
		{
			parser.ParseExpression();
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (InvalidOperationException ex)
		{
			if (!ex.Message.Contains("Invalid binary operator"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
		}
	}

	[TestMethod]
	public void IllegalUnaryOperator()
	{
		List<Token> tokens =
		[
			new Token(TokenType.Operator, "xy", new LineCol(1, 1)),
			new Token(TokenType.Number, "0", new LineCol(1, 3)),
		];
		var parser = new Parser(tokens);

		try
		{
			parser.ParseExpression();
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("Unexpected token type"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
			if (!ex.Message.Contains($" in line {tokens[0].LineCol.Line}, column {tokens[0].LineCol.Column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}
}
