namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a boolean NOT operator node in an abstract syntax tree (AST).
/// </summary>
public class BooleanNotOpNode : UnaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="BooleanNotOpNode"/> class.
	/// </summary>
	/// <param name="operand">The operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public BooleanNotOpNode(AstNode operand, LineCol lineCol)
		: base(operand, lineCol)
	{
	}

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		DoubleOrString operandValue = Operand.Evaluate(context);
		if (!operandValue.IsNumber)
			operandValue = BooleanToDouble(operandValue.String?.Length > 0);
		return BooleanToDouble(operandValue.Number == 0);
	}
}
