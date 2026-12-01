namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a bitwise OR operator node in an abstract syntax tree (AST).
/// </summary>
public class BitwiseOrOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="BitwiseOrOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public BitwiseOrOpNode(AstNode left, AstNode right, LineCol lineCol)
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
		return leftValue.GetInteger(Left.LineCol) | rightValue.GetInteger(Right.LineCol);
	}
}
