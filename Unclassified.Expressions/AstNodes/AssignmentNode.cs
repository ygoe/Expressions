namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a variable assignment node in an abstract syntax tree (AST).
/// </summary>
public class AssignmentNode : AstNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="AssignmentNode"/> class.
	/// </summary>
	/// <param name="variableName">The value of the variable identifier token.</param>
	/// <param name="expression">The expression node of the value to assign to the variable.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public AssignmentNode(string variableName, AstNode expression, LineCol lineCol)
	{
		VariableName = variableName;
		Expression = expression;
		LineCol = lineCol;
	}

	/// <summary>
	/// Gets the name of the assigned variable.
	/// </summary>
	public string VariableName { get; }

	/// <summary>
	/// Gets the expression node of the value to assign to the variable.
	/// </summary>
	public AstNode Expression { get; }

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		var value = Expression.Evaluate(context);
		context.Variables[VariableName] = value;
		return value;
	}

	/// <inheritdoc/>
	protected override IEnumerable<AstNode> EnumerateChildren() => [Expression];

	/// <inheritdoc/>
	public override bool Equals(object? obj) =>
		obj is AssignmentNode assignmentNode &&
		assignmentNode.VariableName == VariableName &&
		assignmentNode.Expression.Equals(Expression);

	/// <inheritdoc/>
	[ExcludeFromCodeCoverage(Justification = "Behaviour not publicly specified")]
	public override int GetHashCode() => HashCode.Combine(VariableName, Expression);
}
