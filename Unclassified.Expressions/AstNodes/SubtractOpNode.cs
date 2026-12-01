namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents an arithmetic subtraction operator node in an abstract syntax tree (AST).
/// </summary>
public class SubtractOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="SubtractOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public SubtractOpNode(AstNode left, AstNode right, LineCol lineCol)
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
		double left = leftValue.GetNumber(Left.LineCol);
		double right = rightValue.GetNumber(Right.LineCol);
		return ToNumberResult(left - right);
	}
}
