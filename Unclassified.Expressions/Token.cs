namespace Unclassified.Expressions;

/// <summary>
/// Defines token types that the <see cref="Lexer"/> can identify in an expression.
/// </summary>
public enum TokenType
{
	/// <summary>No token.</summary>
	None,
	/// <summary>A number literal.</summary>
	Number,
	/// <summary>A string literal.</summary>
	String,
	/// <summary>An identifier, possibly a variable or function name.</summary>
	Identifier,
	/// <summary>An operator, unary or binary.</summary>
	Operator,
	/// <summary>The equal sign of a variable assignment.</summary>
	Assignment,
	/// <summary>A reference.</summary>
	Reference,
	/// <summary>The opening parenthesis character or a subexpression or function call.</summary>
	ParenthesisOpen,
	/// <summary>The closing parenthesis character or a subexpression or function call.</summary>
	ParenthesisClose,
	/// <summary>The comma character separating function call arguments.</summary>
	Comma
}

/// <summary>
/// A token identified by the <see cref="Lexer"/>.
/// </summary>
/// <param name="Type">The token type.</param>
/// <param name="Value">The original string value of the complete token.</param>
/// <param name="LineCol">The line and column where the token starts in the input.</param>
public record struct Token(TokenType Type, string Value, LineCol LineCol);

/// <summary>
/// Defines a line and a column number in the input string.
/// </summary>
/// <param name="Line">The line number, starting at 1.</param>
/// <param name="Column">The column number, starting at 1.</param>
public record struct LineCol(int Line, int Column);
