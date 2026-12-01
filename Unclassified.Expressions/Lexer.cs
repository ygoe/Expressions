using System.Text.RegularExpressions;

namespace Unclassified.Expressions;

/// <summary>
/// Implements the lexical tokenisation of an expression string.
/// </summary>
public partial class Lexer
{
	/// <summary>
	/// Initialises a new instance of the <see cref="Lexer"/> class with default options.
	/// </summary>
	public Lexer()
		: this(new LexerOptions())
	{
	}

	/// <summary>
	/// Initialises a new instance of the <see cref="Lexer"/> class.
	/// </summary>
	/// <param name="options">The lexer options.</param>
	public Lexer(LexerOptions options)
	{
		Options = options;
	}

	/// <summary>
	/// Gets the lexer options.
	/// </summary>
	public LexerOptions Options { get; }

	// Hint: \G matches at the start with the startat parameter > 0 whereas ^ only works for startat == 0

	// A "-" before a number is always an operator, which the parser reads as negation or
	// subtraction. The token positions still show whether a space followed the "-".
	[GeneratedRegex(@"\G[0-9]+(?:\.[0-9]+)?")]
	private static partial Regex NumberRegex();

	[GeneratedRegex(@"\G""(?:\\x[0-9A-Fa-f]{2}|\\u[0-9A-Fa-f]{4}|\\.|[^""\\\n])*""")]
	private static partial Regex StringRegex();

	// Unicode general category L: letters, N: numbers
	[GeneratedRegex(@"\G[\p{L}_][\p{L}\p{N}_]*")]
	private static partial Regex IdentifierRegex();

	// ! suffix is not recognised with a single = afterwards, but is recognised with == afterwards
	// to correctly recognise following valid operators without spaces. Assignment to a reference
	// with ! suffix is not allowed anyway.
	[GeneratedRegex(@"\G(?:\$[0-9]+(?:P[-.0-9A-Z]*[A-Z])?(?:!(?!=)|!(?===))?|#[0-9]+)")]
	private static partial Regex ReferenceRegex();

	// Longer operators first so that they are recognised as single instead of possibly two shorter operators
	[GeneratedRegex(@"\G(?:\*\*|//|\.\.|<<|>>|==|!=|<=|>=|&&|\|\||\^\^|\?\?|[+\-*/%^&|!~<>])")]
	private static partial Regex OperatorRegex();

	/// <summary>
	/// Tokenises the expression string into tokens that can be parsed into an abstract syntax tree.
	/// </summary>
	/// <param name="input">The expression string.</param>
	/// <returns>A list of lists of tokens, with all tokens in a single expression in a sublist.</returns>
	/// <exception cref="FormatException">When the expression contains invalid content.</exception>
	/// <remarks>
	/// The lexer can read multiple expressions, separated by line breaks. The tokens of each
	/// expression go into their own list and the returned list then contains all of these lists.
	/// Line breaks that occur while there are unclosed parentheses are ignored.
	/// </remarks>
	public List<List<Token>> Tokenize(string input)
	{
		List<List<Token>> expressions = [];
		List<Token> tokens = [];
		int parenDepth = 0;
		int line = 1;
		int column = 1;

		for (int pos = 0; pos < input.Length;)
		{
			Match match;
			if ((match = NumberRegex().Match(input, pos)).Success)
			{
				tokens.Add(new Token(TokenType.Number, input.Substring(pos, match.Length), new LineCol(line, column)));
				pos += match.Length;
				column += match.Length;
			}
			else if ((match = StringRegex().Match(input, pos)).Success)
			{
				tokens.Add(new Token(TokenType.String, input.Substring(pos, match.Length), new LineCol(line, column)));
				pos += match.Length;
				column += match.Length;
			}
			else if ((match = IdentifierRegex().Match(input, pos)).Success)
			{
				tokens.Add(new Token(TokenType.Identifier, input.Substring(pos, match.Length), new LineCol(line, column)));
				pos += match.Length;
				column += match.Length;
			}
			else if (Options.AllowReferences && (match = ReferenceRegex().Match(input, pos)).Success)
			{
				tokens.Add(new Token(TokenType.Reference, input.Substring(pos, match.Length), new LineCol(line, column)));
				pos += match.Length;
				column += match.Length;
			}
			else if ((match = OperatorRegex().Match(input, pos)).Success)
			{
				tokens.Add(new Token(TokenType.Operator, input.Substring(pos, match.Length), new LineCol(line, column)));
				pos += match.Length;
				column += match.Length;
			}
			else if (input[pos] == '=')
			{
				tokens.Add(new Token(TokenType.Assignment, input.Substring(pos, 1), new LineCol(line, column)));
				pos++;
				column++;
			}
			else if (input[pos] == '(')
			{
				tokens.Add(new Token(TokenType.ParenthesisOpen, input.Substring(pos, 1), new LineCol(line, column)));
				parenDepth++;
				pos++;
				column++;
			}
			else if (input[pos] == ')')
			{
				tokens.Add(new Token(TokenType.ParenthesisClose, input.Substring(pos, 1), new LineCol(line, column)));
				if (parenDepth <= 0)
					throw new FormatException($"Unexpected closing parenthesis in line {line}, column {column}.");
				parenDepth--;
				pos++;
				column++;
			}
			else if (input[pos] == ',')
			{
				tokens.Add(new Token(TokenType.Comma, input.Substring(pos, 1), new LineCol(line, column)));
				pos++;
				column++;
			}
			else if (input[pos] == '\n')
			{
				if (parenDepth == 0)
				{
					if (tokens.Count > 0)
					{
						expressions.Add(tokens);
						tokens = [];
					}
				}
				pos++;
				line++;
				column = 1;
			}
			else if (char.IsWhiteSpace(input[pos]))
			{
				pos++;
				column++;
			}
			else
			{
				throw new FormatException($"Unexpected character \"{input[pos]}\" in line {line}, column {column}.");
			}
		}
		if (parenDepth > 0)
		{
			throw new FormatException("Unclosed parenthesis.");
		}
		if (tokens.Count > 0)
		{
			expressions.Add(tokens);
		}
		return expressions;
	}
}
