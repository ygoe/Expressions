using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

/// <summary>
/// Tests the inputs that the lexer rejects with a <see cref="FormatException"/>.
/// </summary>
[TestClass]
public sealed class LexerShouldFailTo
{
	/// <summary>
	/// Checks that a character that starts no token, such as <c>?</c>, <c>[</c> or a dot without a
	/// leading digit, fails at its position.
	/// </summary>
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

	/// <summary>
	/// Checks that a reference is an unexpected character at its position when
	/// <see cref="LexerOptions.AllowReferences"/> is not set.
	/// </summary>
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

	/// <summary>
	/// Checks that a string without a closing delimiter on the same line fails at its opening
	/// delimiter.
	/// </summary>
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

	/// <summary>
	/// Checks that a closing parenthesis without a matching opening one fails at its position.
	/// </summary>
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

	/// <summary>
	/// Checks that an opening parenthesis that is still open at the end of the input fails.
	/// </summary>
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
