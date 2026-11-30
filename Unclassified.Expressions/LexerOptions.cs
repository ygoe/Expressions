namespace Unclassified.Expressions;

/// <summary>
/// Defines options for the <see cref="Lexer"/>.
/// </summary>
public class LexerOptions
{
	/// <summary>
	/// Gets or sets a value indicating whether references with a $ or # prefix are allowed in
	/// expressions.
	/// </summary>
	public bool AllowReferences { get; set; }
}
