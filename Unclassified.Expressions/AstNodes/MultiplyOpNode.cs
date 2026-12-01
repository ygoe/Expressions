using System.Text;

namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents an arithmetic multiplication or string repetition operator node in an abstract syntax tree (AST).
/// </summary>
public class MultiplyOpNode : BinaryOpNode
{
	/// <summary>
	/// The maximum length of a string that the repetition creates.
	/// </summary>
	/// <remarks>
	/// The count comes from the input, so without a limit a short expression could allocate
	/// gigabytes. The value must match README.md.
	/// </remarks>
	public const int MaxRepeatLength = 1_048_576;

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
		if (leftValue.IsNull || rightValue.IsNull)
			return DoubleOrString.Null;
		if (leftValue.IsNumber)
		{
			if (rightValue.IsNumber)
			{
				return ToNumberResult(leftValue.Number * rightValue.Number);
			}
			return Repeat(rightValue.GetString(), leftValue.Integer);
		}
		else if (rightValue.IsNumber)
		{
			return Repeat(leftValue.GetString(), rightValue.Integer);
		}
		throw new FormatException(
			$"The * operator does not accept two string operands in line {Left.LineCol.Line}, column {Left.LineCol.Column}.");
	}

	/// <summary>
	/// Repeats a string, or returns an empty string for a count of zero or less, like Python.
	/// </summary>
	/// <exception cref="FormatException">When the result would be longer than
	///   <see cref="MaxRepeatLength"/>.</exception>
	private string? Repeat(string? str, int count)
	{
		if (str == null)
			return null;
		if (count <= 0)
			return "";
		long length = (long)str.Length * count;
		if (length > MaxRepeatLength)
		{
			throw new FormatException(
				$"The * operator result exceeds the maximum string length of {MaxRepeatLength} " +
				$"in line {LineCol.Line}, column {LineCol.Column}.");
		}
		var sb = new StringBuilder((int)length);
		while (count-- > 0)
		{
			sb.Append(str);
		}
		return sb.ToString();
	}
}
