using System.Diagnostics;
using System.Globalization;
using Unclassified.Expressions.AstNodes;

namespace Unclassified.Expressions;

/// <summary>
/// Implements the parsing of the tokens from the lexer into an abstract syntax tree.
/// </summary>
public class Parser
{
	private readonly List<Token> tokens;
	private int position;

	/// <summary>
	/// Initialises a new instance of the <see cref="Parser"/> class.
	/// </summary>
	/// <param name="tokens">The tokens of a single expression.</param>
	public Parser(List<Token> tokens)
	{
		this.tokens = tokens;
	}

	private Token Current => position < tokens.Count ? tokens[position] : new Token();

	/// <summary>
	/// Parses the expression tokens into an abstract syntax tree.
	/// </summary>
	/// <returns>The expression root node.</returns>
	/// <exception cref="FormatException">When the token sequence cannot be parsed.</exception>
	public AstNode ParseExpression()
	{
		position = 0;
		var node = ParseAssignment();
		if (Current.Type != TokenType.None)
			throw new FormatException(GetUnexpectedTokenMessage(Current));
		return node;
	}

	/// <summary>
	/// Determines whether an operator token value is a binary operator.
	/// </summary>
	/// <param name="op">The value of an operator token, like <c>+</c> or <c>&amp;&amp;</c>.</param>
	/// <remarks>
	/// The <c>-</c> operator is both a binary and a unary operator; the parser decides by its
	/// position.
	/// </remarks>
	public static bool IsBinaryOperator(string op) => GetBinaryPrecedence(op) != null;

	private Token Consume(TokenType type)
	{
		var token = position < tokens.Count ? tokens[position++] : new Token();
		if (token.Type == TokenType.None)
			throw new FormatException("Unexpected end.");
		if (token.Type != type)
			throw new FormatException(GetUnexpectedTokenMessage(token, type));
		return token;
	}

	private bool Match(TokenType type) => Current.Type == type;

	private bool MatchNext(TokenType type) =>
		position + 1 < tokens.Count && tokens[position + 1].Type == type;

	private AstNode ParseExpressionInternal()
	{
		return ParseAssignment();
	}

	private AstNode ParseAssignment()
	{
		if (Match(TokenType.Identifier) && MatchNext(TokenType.Assignment))
		{
			var variable = Consume(TokenType.Identifier);
			var assignment = Consume(TokenType.Assignment);
			var expression = ParseAssignment();
			return new AssignmentNode(variable.Value, expression, assignment.LineCol);
		}
		return ParseBinaryExpression(int.MaxValue);
	}

	private AstNode ParseBinaryExpression(int precedence)
	{
		bool isLeftUnary = Match(TokenType.Operator) && IsUnaryOperator(Current);
		AstNode left = ParseUnaryExpression();
		while (Match(TokenType.Operator) &&
			GetBinaryPrecedence(Current.Value) is int opPrecedence &&
			opPrecedence <= precedence)
		{
			var op = Consume(TokenType.Operator);
			if (isLeftUnary && op.Value == "**")
			{
				throw new FormatException(
					$"The ** operator requires parentheses around a unary operation on its left " +
					$"in line {op.LineCol.Line}, column {op.LineCol.Column}.");
			}
			isLeftUnary = false;
			// Right-associative operators parse an operator of the same precedence into the right
			// operand, all others leave it to this loop.
			int rightPrecedence = IsRightAssociative(op) ? opPrecedence : opPrecedence - 1;
			var right = ParseBinaryExpression(rightPrecedence);
			left = op.Value switch
			{
				"+" => new AddOpNode(left, right, op.LineCol),
				"&" => new BitwiseAndOpNode(left, right, op.LineCol),
				"|" => new BitwiseOrOpNode(left, right, op.LineCol),
				"^" => new BitwiseXorOpNode(left, right, op.LineCol),
				"&&" => new BooleanAndOpNode(left, right, op.LineCol),
				"||" => new BooleanOrOpNode(left, right, op.LineCol),
				"^^" => new BooleanXorOpNode(left, right, op.LineCol),
				"??" => new CoalesceOpNode(left, right, op.LineCol),
				".." => new ConcatOpNode(left, right, op.LineCol),
				"/" => new DivideOpNode(left, right, op.LineCol),
				"==" => new EqualOpNode(left, right, op.LineCol),
				"//" => new FloorDivideOpNode(left, right, op.LineCol),
				">" => new GreaterThanOpNode(left, right, op.LineCol),
				">=" => new GreaterThanOrEqualOpNode(left, right, op.LineCol),
				"<" => new LessThanOpNode(left, right, op.LineCol),
				"<=" => new LessThanOrEqualOpNode(left, right, op.LineCol),
				"%" => new ModuloOpNode(left, right, op.LineCol),
				"*" => new MultiplyOpNode(left, right, op.LineCol),
				"!=" => new NotEqualOpNode(left, right, op.LineCol),
				"**" => new PowerOpNode(left, right, op.LineCol),
				"<<" => new LeftShiftOpNode(left, right, op.LineCol),
				">>" => new RightShiftOpNode(left, right, op.LineCol),
				"-" => new SubtractOpNode(left, right, op.LineCol),
				// Unreachable, value already checked by GetBinaryPrecedence()
				_ => throw new UnreachableException($"Invalid binary operator \"{op.Value}\"."),
			};
		}
		return left;
	}

	private AstNode ParseUnaryExpression()
	{
		if (Match(TokenType.Operator) && IsUnaryOperator(Current))
		{
			var op = Consume(TokenType.Operator);
			var operand = ParseUnaryExpression();
			return op.Value switch
			{
				"!" => new BooleanNotOpNode(operand, op.LineCol),
				"-" => new NegateOpNode(operand, op.LineCol),
				"~" => new BitwiseNotOpNode(operand, op.LineCol),
				// Unreachable, value already checked by IsUnaryOperator()
				_ => throw new UnreachableException($"Invalid unary operator \"{op.Value}\"."),
			};
		}
		return ParsePrimary();
	}

	private AstNode ParsePrimary()
	{
		if (Match(TokenType.Number))
		{
			var number = Consume(TokenType.Number);
			return new NumberNode(double.Parse(number.Value, CultureInfo.InvariantCulture), number.LineCol);
		}
		if (Match(TokenType.String))
		{
			var str = Consume(TokenType.String);
			return new StringNode(str.Value, str.LineCol);
		}
		if (Match(TokenType.Reference))
		{
			var reference = Consume(TokenType.Reference);
			return new ReferenceNode(reference.Value, reference.LineCol);
		}
		if (Match(TokenType.ParenthesisOpen))
		{
			Consume(TokenType.ParenthesisOpen);
			var expr = ParseExpressionInternal();
			Consume(TokenType.ParenthesisClose);
			return expr;
		}
		if (Match(TokenType.Identifier))
		{
			if (MatchNext(TokenType.ParenthesisOpen))
			{
				var funcName = Consume(TokenType.Identifier);
				Consume(TokenType.ParenthesisOpen);
				var args = new List<AstNode>();
				if (!Match(TokenType.ParenthesisClose))
				{
					args.Add(ParseExpressionInternal());
					while (Match(TokenType.Comma))
					{
						Consume(TokenType.Comma);
						args.Add(ParseExpressionInternal());
					}
				}
				Consume(TokenType.ParenthesisClose);
				return new FunctionCallNode(funcName.Value, args, funcName.LineCol);
			}
			else
			{
				var identifier = Consume(TokenType.Identifier);
				return new VariableNode(identifier.Value, identifier.LineCol);
			}
		}
		if (Match(TokenType.None))
		{
			throw new FormatException("Unexpected end.");
		}
		throw new FormatException(GetUnexpectedTokenMessage(Current));
	}

	private static string GetUnexpectedTokenMessage(Token token, TokenType? expectedType = null)
	{
		string expected = expectedType != null ? $" instead of {expectedType}" : "";
		return $"Unexpected token type {token.Type} \"{token.Value}\"{expected} " +
			$"in line {token.LineCol.Line}, column {token.LineCol.Column}.";
	}

	/// <summary>
	/// Determines whether a binary operator groups from right to left, like in JavaScript.
	/// </summary>
	private static bool IsRightAssociative(Token token) => token.Value == "**";

	private static bool IsUnaryOperator(Token token) => token.Value switch
	{
		"!" or "-" or "~" => true,
		_ => false
	};

	/// <summary>
	/// Returns the precedence of a binary operator, or null if the value is no binary operator.
	/// </summary>
	/// <remarks>
	/// <para>
	/// A lower value binds stronger. The values must match the operator table in README.md. Unary
	/// operators bind stronger than all binary operators, so <see cref="ParseBinaryExpression"/>
	/// rejects a unary operation as the left operand of <c>**</c> instead of guessing its meaning.
	/// </para>
	/// <para>
	/// C# reference:
	/// <see href="https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/operators/#operator-precedence"/>
	/// </para>
	/// </remarks>
	private static int? GetBinaryPrecedence(string op) => op switch
	{
		"**" => 1,

		"*" => 2,
		"/" => 2,
		"//" => 2,
		"%" => 2,

		"+" => 3,
		"-" => 3,

		".." => 4,

		"<<" => 5,
		">>" => 5,

		"<" => 6,
		"<=" => 6,
		">" => 6,
		">=" => 6,

		"==" => 7,
		"!=" => 7,

		"&" => 8,

		"^" => 9,

		"|" => 10,

		"&&" => 11,

		"^^" => 12,

		"||" => 13,

		"??" => 14,

		_ => null
	};
}
