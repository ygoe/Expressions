namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a function call node in an abstract syntax tree (AST).
/// </summary>
public class FunctionCallNode : AstNode
{
	/// <summary>
	/// Initialises a new instance of the <see cref="FunctionCallNode"/> class.
	/// </summary>
	/// <param name="functionName">The value of the function identifier token.</param>
	/// <param name="arguments">The function call argument expression nodes.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public FunctionCallNode(string functionName, List<AstNode> arguments, LineCol lineCol)
	{
		FunctionName = functionName;
		Arguments = arguments;
		LineCol = lineCol;
	}

	/// <summary>
	/// Gets the name of the called function.
	/// </summary>
	public string FunctionName { get; }

	/// <summary>
	/// Gets the function call argument expression nodes.
	/// </summary>
	public List<AstNode> Arguments { get; }

	/// <inheritdoc/>
	/// <remarks>
	/// The function receives its arguments as an <see cref="IReadOnlyList{T}"/> that evaluates each
	/// argument when it is first accessed and then remembers its value. An argument that the
	/// function does not access is never evaluated, so an error in it does not fail the call.
	/// </remarks>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		if (!context.Functions.TryGetValue(FunctionName, out var func))
			throw new ExpressionEvaluationException(
				$"Unknown function name \"{FunctionName}\" in line {LineCol.Line}, column {LineCol.Column}.");

		try
		{
			return func(Arguments.Count, new LazyArgumentList(Arguments, context));
		}
		catch (ExpressionEvaluationException)
		{
			// Already annotated by a nested call (an argument or an inner function); keep the
			// innermost context instead of re-attributing the failure to this function
			throw;
		}
		catch (Exception ex)
		{
			throw new ExpressionEvaluationException(
				$"Function \"{FunctionName}\" failed with \"{ex.Message}\" " +
					$"in line {LineCol.Line}, column {LineCol.Column}.",
				ex);
		}
	}

	/// <inheritdoc/>
	protected override IEnumerable<AstNode> EnumerateChildren() => Arguments;

	/// <inheritdoc/>
	public override bool Equals(object? obj) =>
		obj is FunctionCallNode functionCallNode &&
		functionCallNode.FunctionName == FunctionName &&
		functionCallNode.Arguments.SequenceEqual(Arguments);

	/// <inheritdoc/>
	[ExcludeFromCodeCoverage(Justification = "Behaviour not publicly specified")]
	public override int GetHashCode() => HashCode.Combine(
		FunctionName,
		Arguments.Aggregate(0, [ExcludeFromCodeCoverage] (a, b) => HashCode.Combine(a, b)));
}
