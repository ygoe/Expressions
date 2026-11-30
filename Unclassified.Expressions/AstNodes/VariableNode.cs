namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a variable access node in an abstract syntax tree (AST).
/// </summary>
public class VariableNode : AstNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="VariableNode"/> class.
	/// </summary>
	/// <param name="name">The value of the variable identifier token.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public VariableNode(string name, LineCol lineCol)
	{
		Name = name;
		LineCol = lineCol;
	}

	/// <summary>
	/// Gets the name of the accessed variable.
	/// </summary>
	public string Name { get; }

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		return context.Variables.TryGetValue(Name, out var value) ? value : null;
	}

	/// <inheritdoc/>
	protected override IEnumerable<AstNode> EnumerateChildren() => [];

	/// <inheritdoc/>
	public override bool Equals(object? obj) =>
		obj is VariableNode variableNode &&
		variableNode.Name == Name;

	/// <inheritdoc/>
	[ExcludeFromCodeCoverage]
	public override int GetHashCode() => Name.GetHashCode();
}
