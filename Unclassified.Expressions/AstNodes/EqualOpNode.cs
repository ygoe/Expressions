namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a equality comparison operator node in an abstract syntax tree (AST).
/// </summary>
public class EqualOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="EqualOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public EqualOpNode(AstNode left, AstNode right, LineCol lineCol)
		: base(left, right, lineCol)
	{
	}

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		DoubleOrString leftValue = Left.Evaluate(context);
		DoubleOrString rightValue = Right.Evaluate(context);
		if (leftValue.IsNumber)
		{
			if (rightValue.IsNumber)
			{
				return BooleanToDouble(leftValue.Number == rightValue.Number);
			}
			return BooleanToDouble(leftValue.GetString()!.CompareTo(rightValue.String) == 0);
		}
		return BooleanToDouble(leftValue.String?.CompareTo(rightValue.GetString()) == 0);
	}
}
