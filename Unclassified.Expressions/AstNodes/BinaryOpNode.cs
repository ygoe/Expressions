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
	/// Returns the number of the right operand value for a division and throws an exception if it
	/// is 0.
	/// </summary>
	/// <param name="rightValue">The value of the <see cref="Right"/> operand.</param>
	/// <returns>The divisor, other than 0.</returns>
	/// <exception cref="FormatException">When the value is not a number or is 0.</exception>
	protected double GetDivisor(DoubleOrString rightValue)
	{
		double divisor = rightValue.GetNumber(Right.LineCol);
		if (divisor == 0)
		{
			throw new FormatException(
				$"Division by zero in line {Right.LineCol.Line}, column {Right.LineCol.Column}.");
		}
		return divisor;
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
