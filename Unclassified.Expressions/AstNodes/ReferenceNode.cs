namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a reference access node in an abstract syntax tree (AST).
/// </summary>
public class ReferenceNode : AstNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="ReferenceNode"/> class.
	/// </summary>
	/// <param name="reference">The value of the reference token.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public ReferenceNode(string reference, LineCol lineCol)
	{
		Reference = reference;
		LineCol = lineCol;
	}

	/// <summary>
	/// Gets the name of the reference.
	/// </summary>
	public string Reference { get; }

	private string? referenceString;

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		referenceString ??= Reference.TrimEnd('!');
		return context.References.TryGetValue(referenceString, out var value) ? value : null;
	}

	/// <inheritdoc/>
	protected override IEnumerable<AstNode> EnumerateChildren() => [];

	/// <inheritdoc/>
	public override bool Equals(object? obj) =>
		obj is ReferenceNode referenceNode &&
		referenceNode.Reference == Reference;

	/// <inheritdoc/>
	[ExcludeFromCodeCoverage]
	public override int GetHashCode() => Reference.GetHashCode();
}
