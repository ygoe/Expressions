using System.Collections;
using Unclassified.Expressions.AstNodes;

namespace Unclassified.Expressions;

/// <summary>
/// Provides the argument values of a function call, each evaluated when it is first accessed and
/// then remembered.
/// </summary>
/// <remarks>
/// A function that reads its arguments by index evaluates only those it needs, so an error in an
/// argument it skips does not fail the call. Enumerating evaluates the arguments in order.
/// </remarks>
internal sealed class LazyArgumentList : IReadOnlyList<DoubleOrString>
{
	private readonly List<AstNode> arguments;
	private readonly EvaluationContext context;
	private readonly DoubleOrString?[] values;

	/// <summary>
	/// Initialises a new instance of the <see cref="LazyArgumentList"/> class.
	/// </summary>
	/// <param name="arguments">The function call argument expression nodes.</param>
	/// <param name="context">The context used for the evaluation of the arguments.</param>
	public LazyArgumentList(List<AstNode> arguments, EvaluationContext context)
	{
		this.arguments = arguments;
		this.context = context;
		values = new DoubleOrString?[arguments.Count];
	}

	/// <inheritdoc/>
	public int Count => values.Length;

	/// <inheritdoc/>
	public DoubleOrString this[int index]
	{
		get
		{
			ArgumentOutOfRangeException.ThrowIfNegative(index);
			ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, values.Length);
			return values[index] ??= arguments[index].Evaluate(context);
		}
	}

	/// <inheritdoc/>
	public IEnumerator<DoubleOrString> GetEnumerator()
	{
		for (int i = 0; i < values.Length; i++)
		{
			yield return this[i];
		}
	}

	/// <inheritdoc/>
	IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
