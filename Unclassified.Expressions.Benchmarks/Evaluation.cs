using System.Linq.Expressions;
using BenchmarkDotNet.Attributes;
using Unclassified.Expressions.AstNodes;

namespace Unclassified.Expressions.Benchmarks;

[MemoryDiagnoser]
public class Evaluation
{
	private readonly AstNode node;
	private readonly EvaluationContext context;
	private readonly Func<DoubleOrString> compiledExpression;
	private readonly Func<DoubleOrString> interpretedExpression;

	public Evaluation()
	{
		var lexer = new Lexer();
		var tokens = lexer.Tokenize("1 + 5 * (4 - 2) / 2");
		var parser = new Parser(tokens[0]);
		node = parser.ParseExpression();
		context = new EvaluationContext();

		var expr = Expression.Lambda<Func<DoubleOrString>>(ToExpression(node));
		compiledExpression = expr.Compile();
		interpretedExpression = expr.Compile(preferInterpretation: true);
	}

	private static Expression ToExpression(AstNode node) => node switch
	{
		AddOpNode addOpNode => ConvertToDoubleOrStringExpression(Expression.Add(
			ConvertToDoubleExpression(ToExpression(addOpNode.Left)),
			ConvertToDoubleExpression(ToExpression(addOpNode.Right)))),
		SubtractOpNode subtractOpNode => ConvertToDoubleOrStringExpression(Expression.Subtract(
			ConvertToDoubleExpression(ToExpression(subtractOpNode.Left)),
			ConvertToDoubleExpression(ToExpression(subtractOpNode.Right)))),
		MultiplyOpNode multiplyOpNode => ConvertToDoubleOrStringExpression(Expression.Multiply(
			ConvertToDoubleExpression(ToExpression(multiplyOpNode.Left)),
			ConvertToDoubleExpression(ToExpression(multiplyOpNode.Right)))),
		DivideOpNode divideOpNode => ConvertToDoubleOrStringExpression(Expression.Divide(
			ConvertToDoubleExpression(ToExpression(divideOpNode.Left)),
			ConvertToDoubleExpression(ToExpression(divideOpNode.Right)))),
		NumberNode numberNode => ConvertToDoubleOrStringExpression(Expression.Constant(numberNode.Value)),
		_ => throw new NotImplementedException(),
	};

	private static Expression ConvertToDoubleExpression(Expression innerExpression) =>
		Expression.Call(
			innerExpression,
			((Func<double>)new DoubleOrString().GetNumber).Method);

	private static Expression ConvertToDoubleOrStringExpression(Expression innerExpression) =>
		innerExpression.Type == typeof(double) ?
			Expression.New(
				typeof(DoubleOrString).GetConstructor([typeof(double)])!,
				innerExpression) :
			Expression.Call(
				null,
				((Func<object?, DoubleOrString>)DoubleOrString.Convert).Method,
				Expression.Convert(innerExpression, typeof(object)));

	[Benchmark(Baseline = true)]
	public void CallCompiledExpression()
	{
		if (compiledExpression().GetNumber() != 6)
			throw new Exception("Wrong result value.");
	}

	[Benchmark]
	public void CallInterpretedExpression()
	{
		if (interpretedExpression().GetNumber() != 6)
			throw new Exception("Wrong result value.");
	}

	[Benchmark]
	public void EvaluateAstNodes()
	{
		if (node.Evaluate(context).GetNumber() != 6)
			throw new Exception("Wrong result value.");
	}
}
