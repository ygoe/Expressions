using System.Globalization;

namespace Unclassified.Expressions.UnitTests;

internal static class TestHelpers
{
	public static void AssertTokens(List<List<Token>> expected, List<List<Token>> actual)
	{
		Assert.AreEqual(expected.Count, actual.Count, "Different number of expressions.");
		for (int i = 0; i < expected.Count; i++)
		{
			Assert.AreEqual(expected[i].Count, actual[i].Count, "Different number of tokens in the expression.");
			for (int j = 0; j < expected[i].Count; j++)
			{
				Assert.AreEqual(expected[i][j].Type, actual[i][j].Type);
				Assert.AreEqual(expected[i][j].Value.ToString(), actual[i][j].Value.ToString());
				Assert.AreEqual(expected[i][j].LineCol, actual[i][j].LineCol);
			}
		}
	}

	public static void AssertTokens(List<Token> expected, List<List<Token>> actual)
	{
		AssertTokens([expected], actual);
	}

	public static List<Token> GetFirstTokens(string input)
	{
		var lexer = new Lexer(new LexerOptions
		{
			AllowReferences = true
		});
		return lexer.Tokenize(input).First();
	}

	public static List<List<Token>> GetTokens(string input)
	{
		var lexer = new Lexer(new LexerOptions
		{
			AllowReferences = true
		});
		return lexer.Tokenize(input);
	}

	public static bool ConvertToDoubleOrString(object? value, out double doubleValue, out string? stringValue)
	{
		doubleValue = 0;
		stringValue = null;
		if (value == null)
		{
			return false;
		}
		if (value is double d)
		{
			doubleValue = d;
			return true;
		}
		stringValue = Convert.ToString(value, CultureInfo.InvariantCulture)!;
		return double.TryParse(stringValue, CultureInfo.InvariantCulture, out doubleValue);
	}

	public static double ConvertToDouble(object? value)
	{
		if (!ConvertToDoubleOrString(value, out double d, out string? _))
			throw new FormatException($"Value \"{value}\" cannot be interpreted as number.");
		return d;
	}

	public static string? ConvertToString(object? value)
	{
		if (value == null)
			return null;
		return Convert.ToString(value, CultureInfo.InvariantCulture);
	}
}
