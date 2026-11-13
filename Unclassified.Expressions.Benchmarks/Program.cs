using BenchmarkDotNet.Running;

namespace Unclassified.Expressions.Benchmarks;

public class Program
{
	public static void Main()
	{
		BenchmarkRunner.Run<Evaluation>();
	}
}
