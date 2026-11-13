namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a number literal node in an abstract syntax tree (AST).
/// </summary>
public class NumberNode : AstNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="NumberNode"/> class.
	/// </summary>
	/// <param name="value">The value of the number literal token.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public NumberNode(double value, LineCol lineCol)
	{
		Value = value;
		LineCol = lineCol;
	}

	/// <summary>
	/// Gets the number value represented by the token.
	/// </summary>
	public double Value { get; }

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context) => Value;

	/// <inheritdoc/>
	protected override IEnumerable<AstNode> EnumerateChildren() => [];

	/// <inheritdoc/>
	public override bool Equals(object? obj) =>
		obj is NumberNode numberNode &&
		numberNode.Value == Value;

	/// <inheritdoc/>
	[ExcludeFromCodeCoverage]
	public override int GetHashCode() => Value.GetHashCode();
}
