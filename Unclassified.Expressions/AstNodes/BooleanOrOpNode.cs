namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a boolean OR operator node in an abstract syntax tree (AST).
/// </summary>
public class BooleanOrOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="BooleanOrOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public BooleanOrOpNode(AstNode left, AstNode right, LineCol lineCol)
		: base(left, right, lineCol)
	{
	}

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		DoubleOrString leftValue = Left.Evaluate(context);
		DoubleOrString rightValue = Right.Evaluate(context);
		if (!leftValue.IsNumber)
			leftValue = BooleanToDouble(leftValue.String?.Length > 0);
		if (!rightValue.IsNumber)
			rightValue = BooleanToDouble(rightValue.String?.Length > 0);
		return BooleanToDouble(leftValue.Number != 0 || rightValue.Number != 0);
	}
}
