namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a boolean OR operator node in an abstract syntax tree (AST).
/// </summary>
public class BooleanOrOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="BooleanOrOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public BooleanOrOpNode(AstNode left, AstNode right, LineCol lineCol)
		: base(left, right, lineCol)
	{
	}

	/// <inheritdoc/>
	/// <remarks>
	/// The right operand is only evaluated if the left operand is false, so an error in it does not
	/// fail the evaluation otherwise.
	/// </remarks>
	public override DoubleOrString Evaluate(EvaluationContext context) =>
		BooleanToDouble(IsTrue(Left.Evaluate(context)) || IsTrue(Right.Evaluate(context)));
}
