using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class LexerShouldFailTo
{
	[TestMethod]
	[DataRow("1 .", 1, 3)]
	[DataRow("1 + ?", 1, 5)]
	[DataRow("1 + .2", 1, 5)]
	[DataRow("a[1]", 1, 2)]
	public void TokenizeInvalidCharacter(string input, int line, int column)
	{
		var lexer = new Lexer();

		var ex = Assert.ThrowsExactly<FormatException>(() => lexer.Tokenize(input));

		Assert.Contains("Unexpected character", ex.Message);
		AssertPosition(ex, line, column);
	}

	[TestMethod]
	[DataRow("$1", 1, 1)]
	[DataRow("1 + #2", 1, 5)]
	public void TokenizeReferenceWithoutAllowReferences(string input, int line, int column)
	{
		var lexer = new Lexer();

		var ex = Assert.ThrowsExactly<FormatException>(() => lexer.Tokenize(input));

		Assert.Contains("Unexpected character", ex.Message);
		AssertPosition(ex, line, column);
	}

	[TestMethod]
	[DataRow(@"""abc", 1, 1)]
	[DataRow("1 + \"ab\ncd\"", 1, 5)]
	public void TokenizeUnclosedString(string input, int line, int column)
	{
		var lexer = new Lexer();

		var ex = Assert.ThrowsExactly<FormatException>(() => lexer.Tokenize(input));

		Assert.Contains("Unexpected character \"\"\"", ex.Message);
		AssertPosition(ex, line, column);
	}

	[TestMethod]
	[DataRow(")", 1, 1)]
	[DataRow("1 + )", 1, 5)]
	[DataRow("(1 + 2))", 1, 8)]
	public void TokenizeUnexpectedClosingParenthesis(string input, int line, int column)
	{
		var lexer = new Lexer();

		var ex = Assert.ThrowsExactly<FormatException>(() => lexer.Tokenize(input));

		Assert.Contains("Unexpected closing parenthesis", ex.Message);
		AssertPosition(ex, line, column);
	}

	[TestMethod]
	[DataRow("(")]
	[DataRow("(1 +")]
	[DataRow("(1 + (2)")]
	public void TokenizeUnclosedParenthesis(string input)
	{
		var lexer = new Lexer();

		var ex = Assert.ThrowsExactly<FormatException>(() => lexer.Tokenize(input));

		Assert.Contains("Unclosed parenthesis", ex.Message);
	}
}
