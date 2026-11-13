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

	/// <inheritdoc/>
	public override bool Equals(object? obj) =>
		obj is BinaryOpNode binaryOpNode &&
		obj.GetType() == obj.GetType() &&
		binaryOpNode.Left.Equals(Left) &&
		binaryOpNode.Right.Equals(Right);

	/// <inheritdoc/>
	[ExcludeFromCodeCoverage(Justification = "Behaviour not publicly specified")]
	public override int GetHashCode() => HashCode.Combine(Left, Right);
}
