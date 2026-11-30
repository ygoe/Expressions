using Unclassified.Expressions.AstNodes;

namespace Unclassified.Expressions.UnitTests.AstNodes;

[TestClass]
public sealed class StringNodeShouldFailTo
{
	// The lexer only produces complete string literals, so these values are passed to the node
	// directly, like an application that creates its own nodes.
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
	public void EvaluateIncompleteLiteral(string value)
	{
		var node = new StringNode(value, new LineCol(1, 1));
		var context = new EvaluationContext();

		Assert.ThrowsExactly<InvalidOperationException>(() => node.Evaluate(context));
	}
}
