namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents an arithmetic division operator node in an abstract syntax tree (AST).
/// </summary>
public class DivideOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="DivideOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public DivideOpNode(AstNode left, AstNode right, LineCol lineCol)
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
		double dividend = leftValue.GetNumber(Left.LineCol);
		double divisor = rightValue.GetNumber(Right.LineCol);
		if (dividend == 0 && divisor == 0)
			throw CreateDivisionByZeroException();
		return ToNumberResult(dividend / divisor);
	}
}
