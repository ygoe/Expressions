namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents an arithmetic remainder operator node in an abstract syntax tree (AST).
/// </summary>
/// <remarks>
/// The remainder belongs to the floor division of <see cref="FloorDivideOpNode"/> and has the
/// sign of the divisor, like in Python, not of the dividend like in C#.
/// </remarks>
public class ModuloOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="ModuloOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public ModuloOpNode(AstNode left, AstNode right, LineCol lineCol)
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
			throw CreateDivisionByZeroException();
		return ToNumberResult(FloorDivision.Divide(dividend, divisor).Remainder);
	}
}
