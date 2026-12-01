using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class LexerShould
{
	[TestMethod]
	[DataRow("0")]
	[DataRow("123")]
	[DataRow("2.345")]
	public void TokenizeNumber(string input)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(input);

		AssertTokens([new Token(TokenType.Number, input, new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	[DataRow(@"""abc""")]
	[DataRow(@"""""")]
	[DataRow(@""" abc """)]
	public void TokenizeString(string input)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(input);

		AssertTokens([new Token(TokenType.String, input, new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	[DataRow(@"""abc\nd""")]
	[DataRow(@"""abc\\d""")]
	[DataRow(@"""abc\""d""")]
	[DataRow(@"""abc\""""")]
	[DataRow(@"""\""abc""")]
	public void TokenizeStringWithEscapeSequence(string input)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(input);

		AssertTokens([new Token(TokenType.String, input, new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	[DataRow("a")]
	[DataRow("ab1c2")]
	[DataRow("ab_")]
	[DataRow("_abc")]
	[DataRow("_12a")]
	[DataRow("größe")]
	public void TokenizeIdentifier(string input)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(input);

		AssertTokens([new Token(TokenType.Identifier, input, new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	[DataRow("+")]
	[DataRow("-")]
	[DataRow("*")]
	[DataRow("/")]
	[DataRow("..")]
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
	public void TokenizeOperator(string input)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(input);

		AssertTokens([new Token(TokenType.Operator, input, new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	public void TokenizeAssignment()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize("=");

		AssertTokens([new Token(TokenType.Assignment, "=", new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	[DataRow("$123")]
	[DataRow("$2!")]
	[DataRow("$12P1D")]
	[DataRow("$12PT2H3M!")]
	[DataRow("#567")]
	public void TokenizeReference(string input)
	{
		var lexer = new Lexer(new LexerOptions
		{
			AllowReferences = true
		});

		var tokensList = lexer.Tokenize(input);

		AssertTokens([new Token(TokenType.Reference, input, new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	public void TokenizeReferenceFollowedByInequalityOperator()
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
	public void TokenizeReferenceWithModifierFollowedByEqualityOperator()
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
	public void TokenizeParentheses()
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
	public void TokenizeComma()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(",");

		AssertTokens([new Token(TokenType.Comma, ",", new LineCol(1, 1))], tokensList);
	}

	[TestMethod]
	[DataRow("-1")]
	[DataRow("2*-1")]
	[DataRow("2-1")]
	[DataRow("a-1")]
	[DataRow(@"""a""-1")]
	[DataRow("$1-1")]
	[DataRow("(0)-1")]
	public void TokenizeMinusBeforeNumberAsOperator(string input)
	{
		var lexer = new Lexer(new LexerOptions
		{
			AllowReferences = true
		});

		var tokensList = lexer.Tokenize(input);

		var tokens = tokensList.Single();
		Assert.AreEqual(TokenType.Operator, tokens[^2].Type);
		Assert.AreEqual("-", tokens[^2].Value);
		Assert.AreEqual(TokenType.Number, tokens[^1].Type);
		Assert.AreEqual("1", tokens[^1].Value);
	}

	[TestMethod]
	public void TokenizeFunctionCallWithMixedArguments()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(@"translate(value, ""on"", 1, ""off"", 0, null)");

		AssertTokens(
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
			],
			tokensList);
	}

	[TestMethod]
	public void SplitExpressionsAtLineBreaks()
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
	[DataRow("-2", 2)]
	[DataRow("- 2", 3)]
	public void KeepSpaceAfterMinusInNumberPosition(string input, int numberColumn)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(input);

		AssertTokens(
			[
				new Token(TokenType.Operator, "-", new LineCol(1, 1)),
				new Token(TokenType.Number, "2", new LineCol(1, numberColumn)),
			],
			tokensList);
	}

	[TestMethod]
	[DataRow("1\r\n2")]
	[DataRow("\n1\n\n2\n")]
	public void SkipEmptyLines(string input)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(input);

		Assert.HasCount(2, tokensList);
		Assert.AreEqual("1", tokensList[0].Single().Value);
		Assert.AreEqual("2", tokensList[1].Single().Value);
	}

	[TestMethod]
	[DataRow("")]
	[DataRow("  ")]
	[DataRow("\n\r\n")]
	public void ReturnNoExpressionForEmptyInput(string input)
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(input);

		Assert.IsEmpty(tokensList);
	}

	[TestMethod]
	public void IgnoreLineBreaksInParentheses()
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
}
