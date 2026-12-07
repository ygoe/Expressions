using Unclassified.Expressions.AstNodes;
using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

/// <summary>
/// Tests the syntax trees that the parser builds from the tokens of an expression.
/// </summary>
[TestClass]
public sealed class ParserShould
{
	/// <summary>
	/// Checks that a binary operation becomes its operator node with both operands, at the
	/// position of the operator.
	/// </summary>
	[TestMethod]
	public void ParseBinaryOperator()
	{
		var parser = new Parser(GetFirstTokens("1 + 23"));

		var ast = parser.ParseExpression();

		AssertNodes(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new NumberNode(23, new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	/// <summary>
	/// Checks that a unary operation becomes its operator node with its operand, at the position of
	/// the operator.
	/// </summary>
	[TestMethod]
	public void ParseUnaryOperator()
	{
		var parser = new Parser(GetFirstTokens("!1"));

		var ast = parser.ParseExpression();

		AssertNodes(
			new BooleanNotOpNode(
				new NumberNode(1, new LineCol(1, 2)),
				new LineCol(1, 1)),
			ast);
	}

	/// <summary>
	/// Checks that a minus before a number becomes a negation node of a positive number.
	/// </summary>
	[TestMethod]
	public void ParseNegativeNumberAsNegation()
	{
		var parser = new Parser(GetFirstTokens("-2"));

		var ast = parser.ParseExpression();

		AssertNodes(
			new NegateOpNode(
				new NumberNode(2, new LineCol(1, 2)),
				new LineCol(1, 1)),
			ast);
	}

	/// <summary>
	/// Checks that parentheses group a subexpression as an operand without a node of their own.
	/// </summary>
	[TestMethod]
	public void ParseParentheses()
	{
		var parser = new Parser(GetFirstTokens("(1 + 2) * 3"));

		var ast = parser.ParseExpression();

		AssertNodes(
			new MultiplyOpNode(
				new AddOpNode(
					new NumberNode(1, new LineCol(1, 2)),
					new NumberNode(2, new LineCol(1, 6)),
					new LineCol(1, 4)),
				new NumberNode(3, new LineCol(1, 11)),
				new LineCol(1, 9)),
			ast);
	}

	/// <summary>
	/// Checks that an assignment becomes a node with the variable name and the whole expression on
	/// its right side, at the position of the equals sign.
	/// </summary>
	[TestMethod]
	public void ParseAssignment()
	{
		var parser = new Parser(GetFirstTokens("xy = (1 + 2) * 3"));

		var ast = parser.ParseExpression();

		AssertNodes(
			new AssignmentNode(
				"xy",
				new MultiplyOpNode(
					new AddOpNode(
						new NumberNode(1, new LineCol(1, 7)),
						new NumberNode(2, new LineCol(1, 11)),
						new LineCol(1, 9)),
					new NumberNode(3, new LineCol(1, 16)),
					new LineCol(1, 14)),
				new LineCol(1, 4)),
			ast);
	}

	/// <summary>
	/// Checks that an identifier without parentheses becomes a variable node.
	/// </summary>
	[TestMethod]
	public void ParseVariable()
	{
		var parser = new Parser(GetFirstTokens("1 + abc"));

		var ast = parser.ParseExpression();

		AssertNodes(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new VariableNode("abc", new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	/// <summary>
	/// Checks that an identifier with empty parentheses becomes a function call without arguments.
	/// </summary>
	[TestMethod]
	public void ParseFunctionCallWithoutArguments()
	{
		var parser = new Parser(GetFirstTokens("1 + abc()"));

		var ast = parser.ParseExpression();

		AssertNodes(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new FunctionCallNode("abc", [], new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	/// <summary>
	/// Checks that a function call with a single argument has that argument as its only child.
	/// </summary>
	[TestMethod]
	public void ParseFunctionCallWithArgument()
	{
		var parser = new Parser(GetFirstTokens("1 + abc(4)"));

		var ast = parser.ParseExpression();

		AssertNodes(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new FunctionCallNode(
					"abc",
					[new NumberNode(4, new LineCol(1, 9))],
					new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	/// <summary>
	/// Checks that a function argument can be an expression with operators and parentheses.
	/// </summary>
	[TestMethod]
	public void ParseFunctionCallWithExpressionArgument()
	{
		var parser = new Parser(GetFirstTokens("1 + abc(2 * (3 + 4))"));

		var ast = parser.ParseExpression();

		AssertNodes(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new FunctionCallNode(
					"abc",
					[
						new MultiplyOpNode(
							new NumberNode(2, new LineCol(1, 9)),
							new AddOpNode(
								new NumberNode(3, new LineCol(1, 14)),
								new NumberNode(4, new LineCol(1, 18)),
								new LineCol(1, 16)),
							new LineCol(1, 11))
					],
					new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	/// <summary>
	/// Checks that comma-separated arguments become the arguments of a function call in their
	/// order.
	/// </summary>
	[TestMethod]
	public void ParseFunctionCallWithArguments()
	{
		var parser = new Parser(GetFirstTokens("abc(1, 2, \"3\")"));

		var ast = parser.ParseExpression();

		AssertNodes(
			new FunctionCallNode(
				"abc",
				[
					new NumberNode(1, new LineCol(1, 5)),
					new NumberNode(2, new LineCol(1, 8)),
					new StringNode("\"3\"", new LineCol(1, 11))
				],
				new LineCol(1, 1)),
			ast);
	}

	/// <summary>
	/// Checks that a function call can be part of an argument of another function call.
	/// </summary>
	[TestMethod]
	public void ParseNestedFunctionCalls()
	{
		var parser = new Parser(GetFirstTokens("abc(1 + x(2, 3), 4)"));

		var ast = parser.ParseExpression();

		AssertNodes(
			new FunctionCallNode(
				"abc",
				[
					new AddOpNode(
						new NumberNode(1, new LineCol(1, 5)),
						new FunctionCallNode(
							"x",
							[
								new NumberNode(2, new LineCol(1, 11)),
								new NumberNode(3, new LineCol(1, 14))
							],
							new LineCol(1, 9)),
						new LineCol(1, 7)),
					new NumberNode(4, new LineCol(1, 18))
				],
				new LineCol(1, 1)),
			ast);
	}

	/// <summary>
	/// Checks that a token that the application inserts into the tokens of the lexer, without a
	/// position, is parsed like the other tokens.
	/// </summary>
	[TestMethod]
	public void ParseTokenInsertedByApplication()
	{
		var tokens = GetFirstTokens("+ 10");
		tokens.Insert(0, new Token(TokenType.Identifier, "value", default));
		var parser = new Parser(tokens);

		var ast = parser.ParseExpression();

		AssertNodes(
			new AddOpNode(
				new VariableNode("value", default),
				new NumberNode(10, new LineCol(1, 3)),
				new LineCol(1, 1)),
			ast);
	}

	/// <summary>
	/// Checks that an operator binds more strongly than an operator of the next lower precedence
	/// level.
	/// </summary>
	/// <remarks>
	/// Each row compares two neighbouring precedence levels, so that a change of one level fails a
	/// row. The parentheses in the expected input do not create a node of their own.
	/// </remarks>
	[TestMethod]
	[DataRow("-a * b", "(-a) * b")]
	[DataRow("2 * 3 ** 2", "2 * (3 ** 2)")]
	[DataRow("1 + 2 * 3", "1 + (2 * 3)")]
	[DataRow("a .. 1 - 2", "a .. (1 - 2)")]
	[DataRow("1 << a .. b", "1 << (a .. b)")]
	[DataRow("a < 1 >> 2", "a < (1 >> 2)")]
	[DataRow("a == b <= c", "a == (b <= c)")]
	[DataRow("a & b != c", "a & (b != c)")]
	[DataRow("a ^ b & c", "a ^ (b & c)")]
	[DataRow("a | b ^ c", "a | (b ^ c)")]
	[DataRow("a && b | c", "a && (b | c)")]
	[DataRow("a ^^ b && c", "a ^^ (b && c)")]
	[DataRow("a || b ^^ c", "a || (b ^^ c)")]
	[DataRow("a ?? b || c", "a ?? (b || c)")]
	public void ParseOperatorsByPrecedence(string input, string parenthesizedInput)
	{
		var expected = Parse(parenthesizedInput);

		var ast = Parse(input);

		Assert.AreEqual(expected, ast);
	}

	/// <summary>
	/// Checks that operators of the same precedence group from left to right.
	/// </summary>
	[TestMethod]
	[DataRow("10 - 4 - 3", "(10 - 4) - 3")]
	[DataRow("8 / 4 % 3", "(8 / 4) % 3")]
	[DataRow("a .. b .. c", "(a .. b) .. c")]
	[DataRow("a == b != c", "(a == b) != c")]
	public void ParseSamePrecedenceFromLeftToRight(string input, string parenthesizedInput)
	{
		var expected = Parse(parenthesizedInput);

		var ast = Parse(input);

		Assert.AreEqual(expected, ast);
	}

	/// <summary>
	/// Checks that the power operator groups from right to left, also before an operator of lower
	/// precedence.
	/// </summary>
	[TestMethod]
	[DataRow("2 ** 3 ** 2", "2 ** (3 ** 2)")]
	[DataRow("a ** b ** c * d", "(a ** (b ** c)) * d")]
	public void ParsePowerFromRightToLeft(string input, string parenthesizedInput)
	{
		var expected = Parse(parenthesizedInput);

		var ast = Parse(input);

		Assert.AreEqual(expected, ast);
	}

	/// <summary>
	/// Checks that a unary operation without parentheses is accepted as the exponent of a power.
	/// </summary>
	[TestMethod]
	[DataRow("2 ** -1", "2 ** (-1)")]
	[DataRow("2 ** !a", "2 ** (!a)")]
	public void ParseUnaryOperationAsExponent(string input, string parenthesizedInput)
	{
		var expected = Parse(parenthesizedInput);

		var ast = Parse(input);

		Assert.AreEqual(expected, ast);
	}

	/// <summary>
	/// Checks that <see cref="Parser.IsBinaryOperator"/> accepts binary operator symbols,
	/// including the minus that is also a unary operator, and rejects the unary operators, the
	/// assignment and an empty string.
	/// </summary>
	[TestMethod]
	[DataRow("+", true)]
	[DataRow("-", true)]
	[DataRow("**", true)]
	[DataRow("..", true)]
	[DataRow("&&", true)]
	[DataRow("??", true)]
	[DataRow("!", false)]
	[DataRow("~", false)]
	[DataRow("=", false)]
	[DataRow("", false)]
	public void IdentifyBinaryOperator(string op, bool expectBinary)
	{
		bool isBinary = Parser.IsBinaryOperator(op);

		Assert.AreEqual(expectBinary, isBinary);
	}
}
