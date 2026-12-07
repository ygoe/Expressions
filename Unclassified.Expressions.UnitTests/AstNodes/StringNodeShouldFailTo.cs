using Unclassified.Expressions.AstNodes;

namespace Unclassified.Expressions.UnitTests.AstNodes;

/// <summary>
/// Tests the string literal values that a string node cannot evaluate.
/// </summary>
[TestClass]
public sealed class StringNodeShouldFailTo
{
	/// <summary>
	/// Checks that a value without both delimiters, or with an escaped closing delimiter, throws an
	/// <see cref="InvalidOperationException"/> on evaluation.
	/// </summary>
	/// <remarks>
	/// The lexer only produces string literals with both delimiters and no backslash directly
	/// before the closing delimiter, so these values are passed to the node directly, like an
	/// application that creates its own nodes.
	/// </remarks>
	[TestMethod]
	[DataRow(@"")]
	[DataRow(@"""")]
	[DataRow(@"abc")]
	[DataRow(@"""abc")]
	[DataRow(@"""\""")]
	public void EvaluateIncompleteLiteral(string value)
	{
		var node = new StringNode(value, new LineCol(1, 1));
		var context = new EvaluationContext();

		Assert.ThrowsExactly<InvalidOperationException>(() => node.Evaluate(context));
	}
}
