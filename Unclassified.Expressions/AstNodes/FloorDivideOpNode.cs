namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents an arithmetic division operator node in an abstract syntax tree (AST).
/// </summary>
public class FloorDivideOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="FloorDivideOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public FloorDivideOpNode(AstNode left, AstNode right, LineCol lineCol)
		: base(left, right, lineCol)
	{
	}

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		DoubleOrString leftValue = Left.Evaluate(context);
		DoubleOrString rightValue = Right.Evaluate(context);
		return Math.Floor(leftValue.GetNumber(Left.LineCol) / rightValue.GetNumber(Right.LineCol));
	}
}
