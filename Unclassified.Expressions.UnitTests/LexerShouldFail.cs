namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class LexerShouldFail
{
	[TestMethod]
	[DataRow("1 .", 1, 3)]
	[DataRow("1 + ?", 1, 5)]
	[DataRow("1 + .2", 1, 5)]
	[DataRow("1 + .(2)", 1, 5)]
	[DataRow("a[1]", 1, 2)]
	public void InvalidContent(string input, int line, int column)
	{
		var lexer = new Lexer();

		try
		{
			lexer.Tokenize(input);
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("Unexpected character"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
			if (!ex.Message.Contains($" in line {line}, column {column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}

	[TestMethod]
	[DataRow(")", 1, 1)]
	[DataRow("1 + )", 1, 5)]
	[DataRow("(1 + 2))", 1, 8)]
	public void UnexpectedClosingParenthesis(string input, int line, int column)
	{
		var lexer = new Lexer();

		try
		{
			lexer.Tokenize(input);
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("Unexpected closing parenthesis"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
			if (!ex.Message.Contains($" in line {line}, column {column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}

	[TestMethod]
	[DataRow("(")]
	[DataRow("1 (")]
	[DataRow("1+(")]
	[DataRow("(1 +")]
	[DataRow("1 + (2")]
	[DataRow("(1 + (2)")]
	public void UnclosedParenthesis(string input)
	{
		var lexer = new Lexer();

		try
		{
			lexer.Tokenize(input);
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (!ex.Message.Contains("Unclosed parenthesis"))
				Assert.Fail("Exception message does not have the expected content: " + ex.Message);
		}
	}
}
