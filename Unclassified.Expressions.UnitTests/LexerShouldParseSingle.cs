using static Unclassified.Expressions.UnitTests.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class LexerShouldParseSingle
{
	[TestMethod]
	[DataRow("0")]
	[DataRow("1")]
	[DataRow("2")]
	[DataRow("123")]
	[DataRow("1.0")]
	[DataRow("2.345")]
	[DataRow("-2")]
	[DataRow("-2.3")]
	public void Number(string numberStr)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(numberStr);

		AssertTokens([ new Token(TokenType.Number, numberStr, new LineCol(1, 1)) ], tokensList);
	}

	[TestMethod]
	[DataRow(@"""abc""")]
	[DataRow(@"""""")]
	[DataRow(@""" abc """)]
	public void String(string str)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(str);

		AssertTokens([ new Token(TokenType.String, str, new LineCol(1, 1)) ], tokensList);
	}

	[TestMethod]
	[DataRow(@"""abc\nd""")]
	[DataRow(@"""abc\\d""")]
	[DataRow(@"""abc\""d""")]
	[DataRow(@"""abc\""""")]
	[DataRow(@"""\""abc""")]
	public void StringWithEscapeSequence(string str)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(str);

		AssertTokens([ new Token(TokenType.String, str, new LineCol(1, 1)) ], tokensList);
	}

	[TestMethod]
	[DataRow("a")]
	[DataRow("b")]
	[DataRow("xyz")]
	[DataRow("ab1")]
	[DataRow("ab12")]
	[DataRow("ab1c2")]
	[DataRow("ab_")]
	[DataRow("_abc")]
	[DataRow("_12a")]
	[DataRow("_123")]
	public void Identifier(string str)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(str);

		AssertTokens([new Token(TokenType.Identifier, str, new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	[DataRow("+")]
	[DataRow("-")]
	[DataRow("*")]
	[DataRow("/")]
	[DataRow("&")]
	[DataRow("|")]
	[DataRow("^")]
	[DataRow("<<")]
	[DataRow(">>")]
	[DataRow("==")]
	[DataRow("!=")]
	[DataRow("<")]
	[DataRow(">")]
	[DataRow("<=")]
	[DataRow(">=")]
	[DataRow("&&")]
	[DataRow("||")]
	[DataRow("!")]
	[DataRow("~")]
	public void Operator(string op)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(op);

		AssertTokens([new Token(TokenType.Operator, op, new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	public void Assignment()
	{
		var lexer = new Lexer();
		string str = "=";

		var tokensList = lexer.Tokenize(str);

		AssertTokens([new Token(TokenType.Assignment, str, new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	[DataRow("$0")]
	[DataRow("$1")]
	[DataRow("$123")]
	[DataRow("$2!")]
	[DataRow("$345!")]
	[DataRow("$12P1D")]
	[DataRow("$12PT2H3M!")]
	[DataRow("#0")]
	[DataRow("#1")]
	[DataRow("#567")]
	public void Reference(string str)
	{
		var lexer = new Lexer(new LexerOptions
		{
			AllowReferences = true
		});

		var tokensList = lexer.Tokenize(str);

		AssertTokens([new Token(TokenType.Reference, str, new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	public void ReferenceWithInequalityOperator()
	{
		var lexer = new Lexer(new LexerOptions
		{
			AllowReferences = true
		});

		var tokensList = lexer.Tokenize("$12!=4");

		AssertTokens(
			[
				new Token(TokenType.Reference, "$12", new LineCol(1, 1)),
				new Token(TokenType.Operator, "!=", new LineCol(1, 4)),
				new Token(TokenType.Number, "4", new LineCol(1, 6))
			],
			tokensList);
	}

	[TestMethod]
	public void ReferenceWithEqualityOperator()
	{
		var lexer = new Lexer(new LexerOptions
		{
			AllowReferences = true
		});

		var tokensList = lexer.Tokenize("$12!==4");

		AssertTokens(
			[
				new Token(TokenType.Reference, "$12!", new LineCol(1, 1)),
				new Token(TokenType.Operator, "==", new LineCol(1, 5)),
				new Token(TokenType.Number, "4", new LineCol(1, 7))
			],
			tokensList);
	}

	[TestMethod]
	public void Parentheses()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize("()");

		AssertTokens(
			[
				new Token(TokenType.ParenthesisOpen, "(", new LineCol(1, 1)),
				new Token(TokenType.ParenthesisClose, ")", new LineCol(1, 2))
			],
			tokensList);
	}

	[TestMethod]
	public void Comma()
	{
		var lexer = new Lexer();
		string str = ",";

		var tokensList = lexer.Tokenize(str);

		AssertTokens([new Token(TokenType.Comma, str, new LineCol(1, 1))], tokensList);
	}
}
