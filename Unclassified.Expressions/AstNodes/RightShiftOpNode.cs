namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a bitwise right-shift operator node in an abstract syntax tree (AST).
/// </summary>
public class RightShiftOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="RightShiftOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public RightShiftOpNode(AstNode left, AstNode right, LineCol lineCol)
		: base(left, right, lineCol)
	{
	}

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		DoubleOrString leftValue = Left.Evaluate(context);
		DoubleOrString rightValue = Right.Evaluate(context);
		if (leftValue.IsNull || rightValue.IsNull)
			return DoubleOrString.Null;
		return leftValue.GetInteger(Left.LineCol) >> rightValue.GetInteger(Right.LineCol);
	}
}
