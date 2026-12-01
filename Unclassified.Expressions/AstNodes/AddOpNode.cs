namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents an arithmetic addition operator node in an abstract syntax tree (AST).
/// </summary>
/// <remarks>
/// Strings are concatenated by <see cref="ConcatOpNode"/> instead, because a numeric string
/// operand would make it ambiguous whether to add or to concatenate.
/// </remarks>
public class AddOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="AddOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public AddOpNode(AstNode left, AstNode right, LineCol lineCol)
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
		return ToNumberResult(left + right);
	}
}
