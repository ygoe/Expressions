using Unclassified.Expressions.AstNodes;

namespace Unclassified.Expressions.UnitTests;

[TestClass]
public sealed class AstNodeShould
{
	[TestMethod]
	[DataRow(@"""\a""", 0, 0)]
	public void StringNode_GetStringValue_FormatException(string value, int line, int column)
	{
		var node = new StringNode(value, new(line, column));
		var context = new EvaluationContext();

		try
		{
			node.Evaluate(context);
			Assert.Fail("Expected exception was not thrown.");
		}
		catch (FormatException ex)
		{
			if (line != 0 && !ex.Message.Contains($" in line {line}, column {column}"))
				Assert.Fail("Exception message does not have the expected line or column: " + ex.Message);
		}
	}

	[TestMethod]
	[DataRow(@"")]
	[DataRow(@"""")]
	[DataRow(@"abc")]
	[DataRow(@"""abc")]
	[DataRow(@"abc""")]
	[DataRow(@"""\""")]
	[DataRow(@"""\x""")]
	[DataRow(@"""\x0""")]
	[DataRow(@"""\u""")]
	[DataRow(@"""\u0""")]
	[DataRow(@"""\u00""")]
	[DataRow(@"""\u000""")]
	public void StringNode_GetStringValue_InvalidOperationException(string value)
	{
		var node = new StringNode(value, new(1, 1));
		var context = new EvaluationContext();

		Assert.Throws<InvalidOperationException>(() => node.Evaluate(context));
	}

	[TestMethod]
	public void EnumerateChildren()
	{
		Assert.AreEqual(2, new AssignmentNode("", new NumberNode(0, default), default).TraverseNodes().Count());
		Assert.AreEqual(3, new AddOpNode(new NumberNode(0, default), new NumberNode(0, default), default).TraverseNodes().Count());
		Assert.AreEqual(1, new FunctionCallNode("", [], default).TraverseNodes().Count());
		Assert.AreEqual(2, new FunctionCallNode("", [new NumberNode(0, default)], default).TraverseNodes().Count());
		Assert.AreEqual(1, new NumberNode(0, default).TraverseNodes().Count());
		Assert.AreEqual(1, new ReferenceNode("", default).TraverseNodes().Count());
		Assert.AreEqual(1, new StringNode("", default).TraverseNodes().Count());
		Assert.AreEqual(2, new NegateOpNode(new NumberNode(0, default), default).TraverseNodes().Count());
		Assert.AreEqual(1, new VariableNode("", default).TraverseNodes().Count());
	}

	[TestMethod]
	public void Equal()
	{
		var numNode = new NumberNode(0, default);
		var strNode = new StringNode("", default);

		// For BinaryOpNode
		Assert.IsTrue(new AddOpNode(numNode, numNode, default).Equals(new AddOpNode(numNode, numNode, default)));
		Assert.IsFalse(new AddOpNode(numNode, numNode, default).Equals(new AddOpNode(numNode, strNode, default)));
		Assert.IsFalse(new AddOpNode(numNode, numNode, default).Equals(numNode));

		Assert.IsTrue(new AssignmentNode("a", numNode, default).Equals(new AssignmentNode("a", numNode, default)));
		Assert.IsFalse(new AssignmentNode("a", numNode, default).Equals(new AssignmentNode("a", strNode, default)));
		Assert.IsFalse(new AssignmentNode("a", numNode, default).Equals(new AssignmentNode("b", numNode, default)));
		Assert.IsFalse(new AssignmentNode("a", numNode, default).Equals(numNode));

		// For UnaryOpNode
		Assert.IsTrue(new BitwiseNotOpNode(numNode, default).Equals(new BitwiseNotOpNode(numNode, default)));
		Assert.IsFalse(new BitwiseNotOpNode(numNode, default).Equals(new BitwiseNotOpNode(strNode, default)));
		Assert.IsFalse(new BitwiseNotOpNode(numNode, default).Equals(numNode));

		Assert.IsTrue(new FunctionCallNode("a", [numNode], default).Equals(new FunctionCallNode("a", [numNode], default)));
		Assert.IsFalse(new FunctionCallNode("a", [numNode], default).Equals(new FunctionCallNode("a", [strNode], default)));
		Assert.IsFalse(new FunctionCallNode("a", [numNode], default).Equals(new FunctionCallNode("a", [], default)));
		Assert.IsFalse(new FunctionCallNode("a", [numNode], default).Equals(new FunctionCallNode("b", [numNode], default)));
		Assert.IsFalse(new FunctionCallNode("a", [numNode], default).Equals(numNode));

		Assert.IsTrue(new NumberNode(12, default).Equals(new NumberNode(12, default)));
		Assert.IsFalse(new NumberNode(12, default).Equals(new NumberNode(34, default)));
		Assert.IsFalse(new NumberNode(12, default).Equals(strNode));

		Assert.IsTrue(new ReferenceNode("a", default).Equals(new ReferenceNode("a", default)));
		Assert.IsFalse(new ReferenceNode("a", default).Equals(new ReferenceNode("b", default)));
		Assert.IsFalse(new ReferenceNode("a", default).Equals(strNode));

		Assert.IsTrue(new StringNode("a", default).Equals(new StringNode("a", default)));
		Assert.IsFalse(new StringNode("a", default).Equals(new StringNode("b", default)));
		Assert.IsFalse(new StringNode("a", default).Equals(strNode));

		Assert.IsTrue(new VariableNode("a", default).Equals(new VariableNode("a", default)));
		Assert.IsFalse(new VariableNode("a", default).Equals(new VariableNode("b", default)));
		Assert.IsFalse(new VariableNode("a", default).Equals(strNode));
	}
}
