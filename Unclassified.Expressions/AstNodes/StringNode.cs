using System.Globalization;
using System.Text;

namespace Unclassified.Expressions.AstNodes;

/// <summary>
/// Represents a string literal node in an abstract syntax tree (AST).
/// </summary>
public class StringNode : AstNode
{
	private bool isInterpreted;
	private DoubleOrString interpretedValue;

	/// <summary>
	/// Initialises a new instance of the <see cref="StringNode"/> class.
	/// </summary>
	/// <param name="value">The value of the string literal token.</param>
	/// <param name="lineCol">The line and column number of the token.</param>
	public StringNode(string value, LineCol lineCol)
	{
		Value = value;
		LineCol = lineCol;
	}

	/// <summary>
	/// Gets the original string value of the token.
	/// </summary>
	public string Value { get; }

	/// <inheritdoc/>
	public override DoubleOrString Evaluate(EvaluationContext context)
	{
		if (!isInterpreted)
		{
			string str = GetStringValue();
			interpretedValue = DoubleOrString.Convert(str);
			isInterpreted = true;
		}
		return interpretedValue;
	}

	private string GetStringValue()
	{
		if (Value.Length < 2 || Value[0] != '"' || Value[^1] != '"')
			throw new InvalidOperationException("Missing string literal delimiters.");

		var sb = new StringBuilder();
		for (int i = 1; i < Value.Length - 1; i++)
		{
			char ch = Value[i];
			if (ch == '\\')
			{
				if (i + 1 >= Value.Length - 1)
					throw new InvalidOperationException("Incomplete escape sequence.");
				char ch2 = Value[i + 1];
				switch (ch2)
				{
					case 'x':
						sb.Append(ParseHexEscape(i, 2));
						i += 2;
						break;
					case 'u':
						sb.Append(ParseHexEscape(i, 4));
						i += 4;
						break;
					default:
						sb.Append(ch2 switch
						{
							'e' => '\e',
							'n' => '\n',
							'r' => '\r',
							't' => '\t',
							'"' => '"',
							'\\' => '\\',
							_ => throw new FormatException(
								$"Invalid escape sequence \"\\{ch2}\" in line {LineCol.Line}, column {LineCol.Column + i}.")
						});
						break;
				}
				i++;
			}
			else
			{
				sb.Append(ch);
			}
		}
		return sb.ToString();
	}

	/// <summary>
	/// Parses the hex digits of a <c>\x</c> or <c>\u</c> escape sequence into its character.
	/// </summary>
	/// <remarks>
	/// The lexer also accepts a backslash followed by any single character, so a hex escape from
	/// the input can have too few or invalid digits.
	/// </remarks>
	/// <param name="backslashIndex">The index of the backslash in <see cref="Value"/>.</param>
	/// <param name="digitCount">The number of hex digits that the escape sequence requires.</param>
	/// <returns>The character with the code point of the hex digits.</returns>
	/// <exception cref="FormatException">When the escape sequence does not have
	///   <paramref name="digitCount"/> hex digits.</exception>
	private char ParseHexEscape(int backslashIndex, int digitCount)
	{
		int digitsStart = backslashIndex + 2;
		int contentEnd = Value.Length - 1;
		int digitsEnd = Math.Min(digitsStart + digitCount, contentEnd);
		string digits = Value[digitsStart..digitsEnd];
		if (digits.Length < digitCount || !digits.All(char.IsAsciiHexDigit))
		{
			throw new FormatException(
				$"Invalid escape sequence \"{Value[backslashIndex..digitsEnd]}\" " +
				$"in line {LineCol.Line}, column {LineCol.Column + backslashIndex}.");
		}
		return (char)int.Parse(digits, NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture);
	}

	/// <inheritdoc/>
	protected override IEnumerable<AstNode> EnumerateChildren() => [];

	/// <inheritdoc/>
	public override bool Equals(object? obj) =>
		obj is StringNode stringNode &&
		stringNode.Value == Value;

	/// <inheritdoc/>
	[ExcludeFromCodeCoverage]
	public override int GetHashCode() => Value.GetHashCode();
}
