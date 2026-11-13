namespace Unclassified.Expressions;

/// <summary>
/// Defines options for the <see cref="Lexer"/>.
/// </summary>
public class LexerOptions
{
	/// <summary>
	/// Allow references with $ and # prefix in expressions.
	/// </summary>
	public bool AllowReferences { get; set; }
}
