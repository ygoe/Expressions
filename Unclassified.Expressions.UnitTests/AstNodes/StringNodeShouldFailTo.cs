using Unclassified.Expressions.AstNodes;

namespace Unclassified.Expressions.UnitTests.AstNodes;

[TestClass]
public sealed class StringNodeShouldFailTo
{
	// The lexer only produces string literals with both delimiters and no backslash directly
	// before the closing delimiter, so these values are passed to the node directly, like an
	// application that creates its own nodes.
	[TestMethod]
	[DataRow(@"")]
	[DataRow(@"""")]
	[DataRow(@"abc")]
	[DataRow(@"""abc")]
	[DataRow(@"abc""")]
	[DataRow(@"""\""")]
	public void EvaluateIncompleteLiteral(string value)
	{
		var node = new StringNode(value, new LineCol(1, 1));
		var context = new EvaluationContext();

		Assert.ThrowsExactly<InvalidOperationException>(() => node.Evaluate(context));
	}
}
