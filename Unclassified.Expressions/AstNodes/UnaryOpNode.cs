namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a unary operator node in an abstract syntax tree (AST).
/// </summary>
public abstract class UnaryOpNode : AstNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="UnaryOpNode"/> class.
	/// </summary>
	/// <param name="operand">The operand expression node.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public UnaryOpNode(AstNode operand, LineCol lineCol)
	{
		Operand = operand;
		LineCol = lineCol;
	}

	/// <summary>
	/// Gets the operand expression node.
	/// </summary>
	public AstNode Operand { get; }

	/// <inheritdoc/>
	protected override IEnumerable<AstNode> EnumerateChildren() => [Operand];

	/// <inheritdoc/>
	public override bool Equals(object? obj) =>
		obj is UnaryOpNode unaryOpNode &&
		obj.GetType() == obj.GetType() &&
		unaryOpNode.Operand.Equals(Operand);

	/// <inheritdoc/>
	[ExcludeFromCodeCoverage]
	public override int GetHashCode() => Operand.GetHashCode();
}
