namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a bitwise complement operator node in an abstract syntax tree (AST).
/// </summary>
public class BitwiseNotOpNode : UnaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="BitwiseNotOpNode"/> class.
	/// </summary>
	/// <param name="operand">The operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public BitwiseNotOpNode(AstNode operand, LineCol lineCol)
		: base(operand, lineCol)
	{
	}

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		DoubleOrString operandValue = Operand.Evaluate(context);
		if (operandValue.IsNull)
			return DoubleOrString.Null;
		int i = operandValue.GetInteger(Operand.LineCol);
		return ~i;
	}
}
