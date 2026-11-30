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
						if (i + 1 + 2 >= Value.Length - 1)
							throw new InvalidOperationException("Incomplete escape sequence.");
						sb.Append((char)int.Parse(Value[(i + 2)..(i + 4)], NumberStyles.AllowHexSpecifier));
						i += 2;
						break;
					case 'u':
						if (i + 1 + 4 >= Value.Length - 1)
							throw new InvalidOperationException("Incomplete escape sequence.");
						sb.Append((char)int.Parse(Value[(i + 2)..(i + 6)], NumberStyles.AllowHexSpecifier));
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
