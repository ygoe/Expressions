using static Unclassified.Expressions.UnitTests.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class LexerShouldParseMultiple
{
	[TestMethod]
	public void Numbers()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize("1, 2, 3");

		AssertTokens(
			[
				new Token(TokenType.Number, "1", new LineCol(1, 1)),
				new Token(TokenType.Comma, ",", new LineCol(1, 2)),
				new Token(TokenType.Number, "2", new LineCol(1, 4)),
				new Token(TokenType.Comma, ",", new LineCol(1, 5)),
				new Token(TokenType.Number, "3", new LineCol(1, 7)),
			],
			tokensList);
	}

	[TestMethod]
	public void Strings()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(@"""1"" ""2""");

		AssertTokens(
			[
				new Token(TokenType.String, @"""1""", new LineCol(1, 1)),
				new Token(TokenType.String, @"""2""", new LineCol(1, 5)),
			],
			tokensList);
	}

	[TestMethod]
	public void Identifiers()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize("ab cde");

		AssertTokens(
			[
				new Token(TokenType.Identifier, "ab", new LineCol(1, 1)),
				new Token(TokenType.Identifier, "cde", new LineCol(1, 4)),
			],
			tokensList);
	}

	[TestMethod]
	public void Expressions()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize("1 + 2 \n 3 * 4-5");

		AssertTokens(
			[
				[
					new Token(TokenType.Number, "1", new LineCol(1, 1)),
					new Token(TokenType.Operator, "+", new LineCol(1, 3)),
					new Token(TokenType.Number, "2", new LineCol(1, 5)),
				],
				[
					new Token(TokenType.Number, "3", new LineCol(2, 2)),
					new Token(TokenType.Operator, "*", new LineCol(2, 4)),
					new Token(TokenType.Number, "4", new LineCol(2, 6)),
					new Token(TokenType.Operator, "-", new LineCol(2, 7)),
					new Token(TokenType.Number, "5", new LineCol(2, 8)),
				],
			],
			tokensList);
	}

	[TestMethod]
	public void ExpressionsWithParentheses()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize("1 (2 \n + 3) \n 4");

		AssertTokens(
			[
				[
					new Token(TokenType.Number, "1", new LineCol(1, 1)),
					new Token(TokenType.ParenthesisOpen, "(", new LineCol(1, 3)),
					new Token(TokenType.Number, "2", new LineCol(1, 4)),
					new Token(TokenType.Operator, "+", new LineCol(2, 2)),
					new Token(TokenType.Number, "3", new LineCol(2, 4)),
					new Token(TokenType.ParenthesisClose, ")", new LineCol(2, 5)),
				],
				[
					new Token(TokenType.Number, "4", new LineCol(3, 2)),
				],
			],
			tokensList);
	}

	[TestMethod]
	public void FunctionCallWithMixedArgs()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(@"translate(value, ""on"", 1, ""off"", 0, null)");

		AssertTokens(
			[
				[
					new Token(TokenType.Identifier, "translate", new LineCol(1, 1)),
					new Token(TokenType.ParenthesisOpen, "(", new LineCol(1, 10)),
					new Token(TokenType.Identifier, "value", new LineCol(1, 11)),
					new Token(TokenType.Comma, ",", new LineCol(1, 16)),
					new Token(TokenType.String, @"""on""", new LineCol(1, 18)),
					new Token(TokenType.Comma, ",", new LineCol(1, 22)),
					new Token(TokenType.Number, "1", new LineCol(1, 24)),
					new Token(TokenType.Comma, ",", new LineCol(1, 25)),
					new Token(TokenType.String, @"""off""", new LineCol(1, 27)),
					new Token(TokenType.Comma, ",", new LineCol(1, 32)),
					new Token(TokenType.Number, "0", new LineCol(1, 34)),
					new Token(TokenType.Comma, ",", new LineCol(1, 35)),
					new Token(TokenType.Identifier, "null", new LineCol(1, 37)),
					new Token(TokenType.ParenthesisClose, ")", new LineCol(1, 41)),
				]
			],
			tokensList);
	}
}
