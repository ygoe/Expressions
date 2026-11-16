namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a node in an abstract syntax tree (AST).
/// </summary>
public abstract class AstNode
{
	/// <summary>
	/// Gets the line and column where the token for the node starts in the input.
	/// </summary>
	public LineCol LineCol { get; protected set; }

	/// <summary>
	/// Evaluates the node into a result value.
	/// </summary>
	/// <param name="context">The context used for the evaluation.</param>
	/// <returns>The return value of the expression node.</returns>
	public abstract DoubleOrString Evaluate(EvaluationContext context);

	/// <summary>
	/// Enumerates all child nodes.
	/// </summary>
	protected abstract IEnumerable<AstNode> EnumerateChildren();

	/// <summary>
	/// Recursively iterates all nodes of the expression, in left-to-right and depth-first order.
	/// </summary>
	/// <returns>A sequence that contains all nodes of the expression.</returns>
	public IEnumerable<AstNode> TraverseNodes()
	{
		yield return this;
		foreach (var child in EnumerateChildren())
		{
			foreach (var descendant in child.TraverseNodes())
			{
				yield return descendant;
			}
		}
	}

	/// <summary>
	/// Converts a boolean value to a double number for use in expression evaluation.
	/// </summary>
	/// <param name="value">The value to convert.</param>
	/// <returns>1, if the <paramref name="value"/> is true; 0, if it is false.</returns>
	protected static double BooleanToDouble(bool value) => value ? 1.0 : 0.0;

	/// <summary>
	/// Interprets a value as boolean for the boolean operators.
	/// </summary>
	/// <param name="value">The value to interpret.</param>
	/// <returns>true, if the <paramref name="value"/> is a number other than 0 or a non-empty string;
	///   otherwise, false.</returns>
	protected static bool IsTrue(DoubleOrString value) =>
		value.IsNumber ? value.Number != 0 : value.String?.Length > 0;
}
