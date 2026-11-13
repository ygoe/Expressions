
namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents an arithmetic addition or string concatenation operator node in an abstract syntax tree (AST).
/// </summary>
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
		if (leftValue.IsNumber)
		{
			if (rightValue.IsNumber)
			{
				return leftValue.Number + rightValue.Number;
			}
			return leftValue.GetString() + rightValue.String;
		}
		return leftValue.String + rightValue.GetString();
	}
}
