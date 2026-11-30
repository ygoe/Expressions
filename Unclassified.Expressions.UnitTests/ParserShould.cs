using Unclassified.Expressions.AstNodes;
using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class ParserShould
{
	[TestMethod]
	public void ParseBinaryOperator()
	{
		var parser = new Parser(GetFirstTokens("1 + 23"));

		var ast = parser.ParseExpression();

		Assert.AreEqual(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new NumberNode(23, new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	[TestMethod]
	public void ParseUnaryOperator()
	{
		var parser = new Parser(GetFirstTokens("!1"));

		var ast = parser.ParseExpression();

		Assert.AreEqual(
			new BooleanNotOpNode(
				new NumberNode(1, new LineCol(1, 2)),
				new LineCol(1, 1)),
			ast);
	}

	[TestMethod]
	public void ParseParentheses()
	{
		var parser = new Parser(GetFirstTokens("(1 + 2) * 3"));

		var ast = parser.ParseExpression();

		Assert.AreEqual(
			new MultiplyOpNode(
				new AddOpNode(
					new NumberNode(1, new LineCol(1, 2)),
					new NumberNode(2, new LineCol(1, 6)),
					new LineCol(1, 4)),
				new NumberNode(3, new LineCol(1, 11)),
				new LineCol(1, 9)),
			ast);
	}

	[TestMethod]
	public void ParseAssignment()
	{
		var parser = new Parser(GetFirstTokens("xy = (1 + 2) * 3"));

		var ast = parser.ParseExpression();

		Assert.AreEqual(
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

	[TestMethod]
	public void ParseVariable()
	{
		var parser = new Parser(GetFirstTokens("1 + abc"));

		var ast = parser.ParseExpression();

		Assert.AreEqual(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new VariableNode("abc", new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	[TestMethod]
	public void ParseFunctionCallWithoutArguments()
	{
		var parser = new Parser(GetFirstTokens("1 + abc()"));

		var ast = parser.ParseExpression();

		Assert.AreEqual(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new FunctionCallNode("abc", [], new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	[TestMethod]
	public void ParseFunctionCallWithArgument()
	{
		var parser = new Parser(GetFirstTokens("1 + abc(4)"));

		var ast = parser.ParseExpression();

		Assert.AreEqual(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new FunctionCallNode(
					"abc",
					[new NumberNode(4, new LineCol(1, 9))],
					new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	[TestMethod]
	public void ParseFunctionCallWithExpressionArgument()
	{
		var parser = new Parser(GetFirstTokens("1 + abc(2 * (3 + 4))"));

		var ast = parser.ParseExpression();

		Assert.AreEqual(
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

	[TestMethod]
	public void ParseFunctionCallWithArguments()
	{
		var parser = new Parser(GetFirstTokens("abc(1, 2, \"3\")"));

		var ast = parser.ParseExpression();

		Assert.AreEqual(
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

	[TestMethod]
	public void ParseNestedFunctionCalls()
	{
		var parser = new Parser(GetFirstTokens("abc(1 + x(2, 3), 4)"));

		var ast = parser.ParseExpression();

		Assert.AreEqual(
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
}
