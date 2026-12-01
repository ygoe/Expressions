namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents an arithmetic floor division operator node in an abstract syntax tree (AST).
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
		if (leftValue.IsNull || rightValue.IsNull)
			return DoubleOrString.Null;
		double dividend = leftValue.GetNumber(Left.LineCol);
		double divisor = rightValue.GetNumber(Right.LineCol);
		if (divisor == 0)
		{
			if (dividend == 0)
				throw CreateDivisionByZeroException();
			// Infinity like in Lua, where Python throws
			return dividend / divisor;
		}
		return ToNumberResult(FloorDivision.Divide(dividend, divisor).Quotient);
	}
}
