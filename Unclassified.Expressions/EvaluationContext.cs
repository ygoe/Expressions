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
	public Dictionary<string, Func<int, IEnumerable<DoubleOrString>, DoubleOrString>> Functions { get; } = [];

	/// <summary>
	/// Gets the defined reference values.
	/// </summary>
	public Dictionary<string, DoubleOrString> References { get; } = [];
}
