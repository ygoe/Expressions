using Unclassified.Expressions.AstNodes;
using static Unclassified.Expressions.UnitTests.TestSupport.TestHelpers;

namespace Unclassified.Expressions.UnitTests.AstNodes;

/// <summary>
/// Tests the structural equality and the traversal of syntax tree nodes.
/// </summary>
[TestClass]
public sealed class AstNodeShould
{
	private static readonly NumberNode numNode = new(0, default);
	private static readonly StringNode strNode = new("", default);

	public static IEnumerable<object[]> EqualNodeRows =>
	[
		[new AddOpNode(numNode, numNode, default), new AddOpNode(numNode, numNode, default)],
		[
			new AddOpNode(numNode, numNode, new LineCol(1, 3)),
			new AddOpNode(numNode, numNode, new LineCol(4, 7))
		],
		[new AssignmentNode("a", numNode, default), new AssignmentNode("a", numNode, default)],
		[new BitwiseNotOpNode(numNode, default), new BitwiseNotOpNode(numNode, default)],
		[new FunctionCallNode("a", [numNode], default), new FunctionCallNode("a", [numNode], default)],
		[new NumberNode(12, default), new NumberNode(12, default)],
		[new NumberNode(12, new LineCol(1, 1)), new NumberNode(12, new LineCol(2, 5))],
		[new ReferenceNode("a", default), new ReferenceNode("a", default)],
		[new StringNode("a", default), new StringNode("a", default)],
		[new VariableNode("a", default), new VariableNode("a", default)],
	];

	public static IEnumerable<object[]> DifferentNodeRows =>
	[
		[new AddOpNode(numNode, numNode, default), new AddOpNode(strNode, numNode, default)],
		[new AddOpNode(numNode, numNode, default), new AddOpNode(numNode, strNode, default)],
		[new AddOpNode(numNode, numNode, default), new SubtractOpNode(numNode, numNode, default)],
		[new AddOpNode(numNode, numNode, default), numNode],
		[new AssignmentNode("a", numNode, default), new AssignmentNode("a", strNode, default)],
		[new AssignmentNode("a", numNode, default), new AssignmentNode("b", numNode, default)],
		[new AssignmentNode("a", numNode, default), numNode],
		[new BitwiseNotOpNode(numNode, default), new BitwiseNotOpNode(strNode, default)],
		[new BitwiseNotOpNode(numNode, default), new NegateOpNode(numNode, default)],
		[new BitwiseNotOpNode(numNode, default), numNode],
		[new FunctionCallNode("a", [numNode], default), new FunctionCallNode("a", [strNode], default)],
		[new FunctionCallNode("a", [numNode], default), new FunctionCallNode("a", [], default)],
		[new FunctionCallNode("a", [numNode], default), new FunctionCallNode("b", [numNode], default)],
		[new FunctionCallNode("a", [numNode], default), numNode],
		[new NumberNode(12, default), new NumberNode(34, default)],
		[new NumberNode(12, default), strNode],
		[new ReferenceNode("a", default), new ReferenceNode("b", default)],
		[new ReferenceNode("a", default), strNode],
		[new StringNode("a", default), new StringNode("b", default)],
		[new StringNode("a", default), strNode],
		[new VariableNode("a", default), new VariableNode("b", default)],
		[new VariableNode("a", default), strNode],
	];

	public static IEnumerable<object[]> NodeCountRows =>
	[
		[new AssignmentNode("", numNode, default), 2],
		[new AddOpNode(numNode, numNode, default), 3],
		[new FunctionCallNode("", [], default), 1],
		[new FunctionCallNode("", [numNode], default), 2],
		[numNode, 1],
		[new ReferenceNode("", default), 1],
		[strNode, 1],
		[new NegateOpNode(numNode, default), 2],
		[new VariableNode("", default), 1],
	];

	/// <summary>
	/// Checks that nodes of the same type with the same values and children are equal, whatever
	/// their positions.
	/// </summary>
	[TestMethod]
	[DynamicData(nameof(EqualNodeRows))]
	public void EqualNodeWithSameStructure(AstNode node, AstNode other)
	{
		bool isEqual = node.Equals(other);

		Assert.IsTrue(isEqual);
	}

	/// <summary>
	/// Checks that nodes are not equal when their types, values, names or children differ.
	/// </summary>
	[TestMethod]
	[DynamicData(nameof(DifferentNodeRows))]
	public void DifferFromNodeWithOtherStructure(AstNode node, AstNode other)
	{
		bool isEqual = node.Equals(other);

		Assert.IsFalse(isEqual);
	}

	/// <summary>
	/// Checks that the traversal of a parsed tree returns each node before its children, from the
	/// left child to the right one.
	/// </summary>
	[TestMethod]
	public void TraverseNodesInDepthFirstOrder()
	{
		var ast = Parse("xy = (1 + 2) * 3");

		var nodes = ast.TraverseNodes().ToList();

		Assert.HasCount(6, nodes);
		Assert.IsInstanceOfType<AssignmentNode>(nodes[0]);
		Assert.IsInstanceOfType<MultiplyOpNode>(nodes[1]);
		Assert.IsInstanceOfType<AddOpNode>(nodes[2]);
		Assert.AreEqual(1, ((NumberNode)nodes[3]).Value);
		Assert.AreEqual(2, ((NumberNode)nodes[4]).Value);
		Assert.AreEqual(3, ((NumberNode)nodes[5]).Value);
	}

	/// <summary>
	/// Checks that the traversal of each node type returns the node itself and all its children.
	/// </summary>
	[TestMethod]
	[DynamicData(nameof(NodeCountRows))]
	public void TraverseNodeWithAllChildren(AstNode node, int expectedCount)
	{
		var nodes = node.TraverseNodes();

		Assert.HasCount(expectedCount, nodes);
	}
}
