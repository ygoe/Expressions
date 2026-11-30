using System.Text;

namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents an arithmetic multiplication or string repetition operator node in an abstract syntax tree (AST).
/// </summary>
public class MultiplyOpNode : BinaryOpNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="MultiplyOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public MultiplyOpNode(AstNode left, AstNode right, LineCol lineCol)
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
				return leftValue.Number * rightValue.Number;
			}
			return Repeat(rightValue.GetString(), leftValue.Integer);
		}
		else if (rightValue.IsNumber)
		{
			return Repeat(leftValue.GetString(), rightValue.Integer);
		}
		throw new FormatException(
			$"The * operator does not accept two string operands in line {Left.LineCol.Line}, column {Left.LineCol.Column}.");

		static string? Repeat(string? str, int count)
		{
			if (str == null)
				return null;
			var sb = new StringBuilder(str.Length * count);
			while (count-- > 0)
			{
				sb.Append(str);
			}
			return sb.ToString();
		}
	}
}
