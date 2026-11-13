using Unclassified.Expressions.AstNodes;
using static Unclassified.Expressions.UnitTests.TestHelpers;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class ParserShouldParse
{
	[TestMethod]
	public void Addition()
	{
		var tokens = GetFirstTokens("1 + 23");
		var parser = new Parser(tokens);

		var ast = parser.ParseExpression();

		Assert.AreEqual(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new NumberNode(23, new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	[TestMethod]
	public void Negation()
	{
		var tokens = GetFirstTokens("!1");
		var parser = new Parser(tokens);

		var ast = parser.ParseExpression();

		Assert.AreEqual(
			new BooleanNotOpNode(
				new NumberNode(1, new LineCol(1, 2)),
				new LineCol(1, 1)),
			ast);
	}

	[TestMethod]
	public void Parentheses()
	{
		var tokens = GetFirstTokens("(1 + 2) * 3");
		var parser = new Parser(tokens);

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
	public void Assignment()
	{
		var tokens = GetFirstTokens("xy = (1 + 2) * 3");
		var parser = new Parser(tokens);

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
	public void VariableAccess()
	{
		var tokens = GetFirstTokens("1 + abc");
		var parser = new Parser(tokens);

		var ast = parser.ParseExpression();

		Assert.AreEqual(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new VariableNode("abc", new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	[TestMethod]
	public void FunctionCall()
	{
		var tokens = GetFirstTokens("1 + abc()");
		var parser = new Parser(tokens);

		var ast = parser.ParseExpression();

		Assert.AreEqual(
			new AddOpNode(
				new NumberNode(1, new LineCol(1, 1)),
				new FunctionCallNode("abc", [], new LineCol(1, 5)),
				new LineCol(1, 3)),
			ast);
	}

	[TestMethod]
	public void FunctionCallWithSimpleArgument()
	{
		var tokens = GetFirstTokens("1 + abc(4)");
		var parser = new Parser(tokens);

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
	public void FunctionCallWithExpressionArgument()
	{
		var tokens = GetFirstTokens("1 + abc(2 * (3 + 4))");
		var parser = new Parser(tokens);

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
	public void FunctionCallWithSimpleArguments()
	{
		var tokens = GetFirstTokens("abc(1, 2, \"3\")");
		var parser = new Parser(tokens);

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
	public void NestedFunctionCalls()
	{
		var tokens = GetFirstTokens("abc(1 + x(2, 3), 4)");
		var parser = new Parser(tokens);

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

	[TestMethod]
	public void TraverseNodes()
	{
		var tokens = GetFirstTokens("xy = (1 + 2) * 3");
		var parser = new Parser(tokens);
		var ast = parser.ParseExpression();

		var nodes = ast.TraverseNodes().ToList();

		Assert.AreEqual(6, nodes.Count);
		Assert.IsInstanceOfType<AssignmentNode>(nodes[0]);
		Assert.IsInstanceOfType<MultiplyOpNode>(nodes[1]);
		Assert.IsInstanceOfType<AddOpNode>(nodes[2]);
		Assert.IsInstanceOfType<NumberNode>(nodes[3]);
		Assert.AreEqual(1, ((NumberNode)nodes[3]).Value);
		Assert.IsInstanceOfType<NumberNode>(nodes[4]);
		Assert.AreEqual(2, ((NumberNode)nodes[4]).Value);
		Assert.IsInstanceOfType<NumberNode>(nodes[5]);
		Assert.AreEqual(3, ((NumberNode)nodes[5]).Value);
	}
}
