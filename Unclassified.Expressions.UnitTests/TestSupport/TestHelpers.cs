using Unclassified.Expressions.AstNodes;

namespace Unclassified.Expressions.UnitTests.TestSupport;

/// <summary>
/// Provides the lexer, parser and assertion steps that many tests share.
/// </summary>
/// <remarks>
/// The lexer of these helpers allows references, so that tests of references use the same path as
/// all other tests.
/// </remarks>
internal static class TestHelpers
{
	/// <summary>
	/// Asserts that a syntax tree has the expected structure and node positions.
	/// </summary>
	/// <remarks>
	/// <see cref="AstNode.Equals(object?)"/> only compares the structure, so the positions are
	/// compared separately along <see cref="AstNode.TraverseNodes"/>.
	/// </remarks>
	public static void AssertNodes(AstNode expected, AstNode actual)
	{
		Assert.AreEqual(expected, actual);
		var expectedPositions = expected.TraverseNodes()
			.Select(n => n.LineCol)
			.ToList();
		var actualPositions = actual.TraverseNodes()
			.Select(n => n.LineCol)
			.ToList();
		CollectionAssert.AreEqual(expectedPositions, actualPositions, "Different node positions.");
	}

	/// <summary>
	/// Asserts that an exception message ends with the position of the problem in the input.
	/// </summary>
	public static void AssertPosition(Exception ex, int line, int column)
	{
		Assert.EndsWith($" in line {line}, column {column}.", ex.Message);
	}

	/// <summary>
	/// Asserts that the token lists of several expressions have the expected tokens.
	/// </summary>
	public static void AssertTokens(List<List<Token>> expected, List<List<Token>> actual)
	{
		Assert.HasCount(expected.Count, actual, "Different number of expressions.");
		for (int i = 0; i < expected.Count; i++)
		{
			Assert.HasCount(
				expected[i].Count,
				actual[i],
				"Different number of tokens in the expression.");
			for (int j = 0; j < expected[i].Count; j++)
			{
				Assert.AreEqual(expected[i][j].Type, actual[i][j].Type);
				Assert.AreEqual(expected[i][j].Value, actual[i][j].Value);
				Assert.AreEqual(expected[i][j].LineCol, actual[i][j].LineCol);
			}
		}
	}

	/// <summary>
	/// Asserts that the token list of a single expression has the expected tokens.
	/// </summary>
	public static void AssertTokens(List<Token> expected, List<List<Token>> actual)
	{
		AssertTokens([expected], actual);
	}

	/// <summary>
	/// Creates a context with functions that show which arguments are evaluated: <c>fail()</c>
	/// throws, <c>pick(i, …)</c> returns argument i + 1 by index, and <c>twice(x)</c> returns the
	/// sum of reading its argument twice.
	/// </summary>
	public static EvaluationContext CreateLazinessTestContext()
	{
		var context = new EvaluationContext();
		context.Functions["fail"] = (argCount, args) =>
			throw new InvalidOperationException("Evaluated.");
		context.Functions["pick"] = (argCount, args) =>
		{
			var argsList = (IReadOnlyList<DoubleOrString>)args;
			return argsList[(int)argsList[0].Number + 1];
		};
		context.Functions["twice"] = (argCount, args) =>
		{
			var argsList = (IReadOnlyList<DoubleOrString>)args;
			return argsList[0].Number + argsList[0].Number;
		};
		return context;
	}

	/// <summary>
	/// Tokenizes, parses and evaluates the first expression of the input.
	/// </summary>
	public static DoubleOrString Evaluate(string input, EvaluationContext context)
	{
		return Parse(input).Evaluate(context);
	}

	/// <summary>
	/// Returns the tokens of the first expression of the input.
	/// </summary>
	public static List<Token> GetFirstTokens(string input)
	{
		return GetTokens(input).First();
	}

	/// <summary>
	/// Returns the token lists of all expressions of the input.
	/// </summary>
	public static List<List<Token>> GetTokens(string input)
	{
		var lexer = new Lexer(new LexerOptions
		{
			AllowReferences = true
		});
		return lexer.Tokenize(input);
	}

	/// <summary>
	/// Tokenizes and parses the first expression of the input.
	/// </summary>
	public static AstNode Parse(string input)
	{
		var parser = new Parser(GetFirstTokens(input));
		return parser.ParseExpression();
	}
}
