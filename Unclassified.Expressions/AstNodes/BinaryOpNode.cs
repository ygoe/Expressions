namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a binary operator node in an abstract syntax tree (AST).
/// </summary>
public abstract class BinaryOpNode : AstNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="BinaryOpNode"/> class.
	/// </summary>
	/// <param name="left">The left operand expression node.</param>
	/// <param name="right">The right operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public BinaryOpNode(AstNode left, AstNode right, LineCol lineCol)
	{
		Left = left;
		Right = right;
		LineCol = lineCol;
	}

	/// <summary>
	/// Gets the left operand expression node.
	/// </summary>
	public AstNode Left { get; }

	/// <summary>
	/// Gets the right operand expression node.
	/// </summary>
	public AstNode Right { get; }

	/// <inheritdoc/>
	protected override IEnumerable<AstNode> EnumerateChildren() => [Left, Right];

	/// <summary>
	/// Creates the exception for a division by zero that has no number as result, at the position
	/// of the <see cref="Right"/> operand.
	/// </summary>
	/// <remarks>
	/// A nonzero number divided by zero is infinity, but 0 / 0 and a remainder of a division by
	/// zero would be NaN, which a <see cref="DoubleOrString"/> cannot hold as a number.
	/// </remarks>
	protected FormatException CreateDivisionByZeroException()
	{
		return new FormatException(
			$"Division by zero in line {Right.LineCol.Line}, column {Right.LineCol.Column}.");
	}

	/// <summary>
	/// Returns the calculated number as result value and throws an exception if it is NaN.
	/// </summary>
	/// <param name="result">The number that the operator calculated.</param>
	/// <returns>The result value.</returns>
	/// <exception cref="FormatException">When the result is NaN.</exception>
	/// <remarks>
	/// A <see cref="DoubleOrString"/> would turn NaN into null, which stands for a missing or
	/// unknown operand. A calculation without a number result, like infinity minus infinity, is
	/// an error instead, at the position of the operator.
	/// </remarks>
	protected DoubleOrString ToNumberResult(double result)
	{
		if (double.IsNaN(result))
		{
			throw new FormatException(
				$"Result is not a number in line {LineCol.Line}, column {LineCol.Column}.");
		}
		return result;
	}

	/// <inheritdoc/>
	public override bool Equals(object? obj) =>
		obj is BinaryOpNode binaryOpNode &&
		obj.GetType() == GetType() &&
		binaryOpNode.Left.Equals(Left) &&
		binaryOpNode.Right.Equals(Right);

	/// <inheritdoc/>
	[ExcludeFromCodeCoverage(Justification = "Behaviour not publicly specified")]
	public override int GetHashCode() => HashCode.Combine(Left, Right);
}
