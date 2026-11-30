namespace Unclassified.Expressions;

/// <summary>
/// Provides data used during the evaluation of an expression.
/// </summary>
public class EvaluationContext
{
	/// <summary>
	/// Gets the variables values.
	/// </summary>
	public Dictionary<string, DoubleOrString> Variables { get; } = [];

	/// <summary>
	/// Gets the defined functions.
	/// </summary>
	/// <remarks>
	/// A function receives the number of its arguments and their values. The values are an
	/// <see cref="IReadOnlyList{T}"/> that evaluates each argument when it is first accessed, so a
	/// function that accesses them by index can leave unneeded arguments unevaluated.
	/// </remarks>
	public Dictionary<string, Func<int, IEnumerable<DoubleOrString>, DoubleOrString>> Functions { get; } = [];

	/// <summary>
	/// Gets the defined reference values.
	/// </summary>
	public Dictionary<string, DoubleOrString> References { get; } = [];
}
