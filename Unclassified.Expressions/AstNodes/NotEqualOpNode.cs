namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents an inequality comparison operator node in an abstract syntax tree (AST).
/// </summary>
public class NotEqualOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="NotEqualOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public NotEqualOpNode(AstNode left, AstNode right, LineCol lineCol)
		: base(left, right, lineCol)
	{
	}

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		DoubleOrString leftValue = Left.Evaluate(context);
		DoubleOrString rightValue = Right.Evaluate(context);
		return BooleanToDouble(DoubleOrString.CompareValues(leftValue, rightValue) != 0);
	}
}
