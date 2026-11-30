namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a string concatenation operator node in an abstract syntax tree (AST).
/// </summary>
/// <remarks>
/// The result is always a string. A number operand keeps its original text if it has one, and
/// null counts as an empty string.
/// </remarks>
public class ConcatOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="ConcatOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public ConcatOpNode(AstNode left, AstNode right, LineCol lineCol)
		: base(left, right, lineCol)
	{
	}

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		DoubleOrString leftValue = Left.Evaluate(context);
		DoubleOrString rightValue = Right.Evaluate(context);
		return leftValue.GetString() + rightValue.GetString();
	}
}
