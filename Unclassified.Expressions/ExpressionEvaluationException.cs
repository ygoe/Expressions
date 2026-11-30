namespace Unclassified.Expressions;

/// <summary>
/// The exception that is thrown when evaluating an expression fails at runtime, carrying the
/// context (such as the function name and source position) needed to locate the failure.
/// </summary>
/// <remarks>
/// A failure that is already an <see cref="ExpressionEvaluationException"/> is not wrapped again as
/// it propagates outward, so the reported context stays that of the innermost failing node.
/// </remarks>
public class ExpressionEvaluationException : Exception
{
	/// <summary>
	/// Initializes a new instance of the <see cref="ExpressionEvaluationException"/> class.
	/// </summary>
	/// <param name="message">The message that describes the error.</param>
	/// <param name="innerException">The exception that caused the failure.</param>
	public ExpressionEvaluationException(string message, Exception? innerException = null)
		: base(message, innerException)
	{
	}
}
