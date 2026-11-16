namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a coalescing operator node in an abstract syntax tree (AST).
/// </summary>
public class CoalesceOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="CoalesceOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public CoalesceOpNode(AstNode left, AstNode right, LineCol lineCol)
		: base(left, right, lineCol)
	{
	}

	/// <inheritdoc/>
	/// <remarks>
	/// The right operand is only evaluated if the left operand is null, so an error in it does not
	/// fail the evaluation otherwise.
	/// </remarks>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		DoubleOrString leftValue = Left.Evaluate(context);
		return leftValue.IsNumber || leftValue.String != null ? leftValue : Right.Evaluate(context);
	}
}
