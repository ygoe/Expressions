namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents an arithmetic negation operator node in an abstract syntax tree (AST).
/// </summary>
public class NegateOpNode : UnaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="NegateOpNode"/> class.
	/// </summary>
	/// <param name="operand">The operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public NegateOpNode(AstNode operand, LineCol lineCol)
		: base(operand, lineCol)
	{
	}

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		DoubleOrString operandValue = Operand.Evaluate(context);
		if (operandValue.IsNull)
			return DoubleOrString.Null;
		double d = operandValue.GetNumber(Operand.LineCol);
		return -d;
	}
}
