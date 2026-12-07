using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

/// <summary>
/// Tests how the lexer splits an input into expressions and tokens.
/// </summary>
[TestClass]
public sealed class LexerShould
{
	/// <summary>
	/// Checks that a number literal becomes a single Number token.
	/// </summary>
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

	/// <summary>
	/// Checks that a string literal, also an empty one or one with spaces, becomes a single String
	/// token that includes its delimiters.
	/// </summary>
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

	/// <summary>
	/// Checks that a string literal with escape sequences, also an escaped delimiter at its start
	/// or end, becomes a single String token with its text unchanged.
	/// </summary>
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

	/// <summary>
	/// Checks that a name of letters, digits and underscores, also with non-ASCII letters or a
	/// leading underscore, becomes a single Identifier token.
	/// </summary>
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

	/// <summary>
	/// Checks that each operator symbol becomes a single Operator token.
	/// </summary>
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

	/// <summary>
	/// Checks that a single equals sign becomes an Assignment token.
	/// </summary>
	[TestMethod]
	public void TokenizeAssignment()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize("=");

		AssertTokens([new Token(TokenType.Assignment, "=", new LineCol(1, 1))], tokensList);
	}

	/// <summary>
	/// Checks that a reference starting with <c>$</c> or <c>#</c>, also with its suffix, becomes a
	/// single Reference token when references are allowed.
	/// </summary>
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

	/// <summary>
	/// Checks that the <c>!</c> of a <c>!=</c> operator directly after a reference belongs to the
	/// operator, not to the reference.
	/// </summary>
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

	/// <summary>
	/// Checks that a reference keeps its <c>!</c> modifier when a <c>==</c> operator directly
	/// follows it.
	/// </summary>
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

	/// <summary>
	/// Checks that an opening and a closing parenthesis become a ParenthesisOpen and a
	/// ParenthesisClose token.
	/// </summary>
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

	/// <summary>
	/// Checks that a comma becomes a Comma token.
	/// </summary>
	[TestMethod]
	public void TokenizeComma()
	{
		var lexer = new Lexer();

		var tokensList = lexer.Tokenize(",");

		AssertTokens([new Token(TokenType.Comma, ",", new LineCol(1, 1))], tokensList);
	}

	/// <summary>
	/// Checks that a minus before a number is an Operator token of its own, whatever token precedes
	/// it.
	/// </summary>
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

	/// <summary>
	/// Checks that a function call with identifier, string and number arguments yields all its
	/// tokens at their columns.
	/// </summary>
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

	/// <summary>
	/// Checks that a line break ends an expression and starts the token list of the next one, with
	/// the positions counted in lines and columns.
	/// </summary>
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

	/// <summary>
	/// Checks that a space between a minus and a number stays outside both tokens, so that the
	/// Number token starts after it.
	/// </summary>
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

	/// <summary>
	/// Checks that empty lines, also at the start and end of the input or after CRLF line breaks,
	/// produce no expression of their own.
	/// </summary>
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

	/// <summary>
	/// Checks that an empty input or one of only spaces and line breaks yields no expression.
	/// </summary>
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

	/// <summary>
	/// Checks that a line break inside parentheses continues the expression, while one after the
	/// closing parenthesis ends it.
	/// </summary>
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
