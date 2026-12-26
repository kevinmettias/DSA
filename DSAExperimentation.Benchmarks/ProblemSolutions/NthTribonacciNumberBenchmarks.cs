using DSAExperimentation.LeetCode.Solutions.NthTribonacciNumber;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are NthTribonacciNumberSolution's, the same methods
// NthTribonacciNumberSolutionTests proves correct - the naive triple recursion vs. this
// repo's Memoizer-backed O(n) top-down DP. The same shape as
// FibonacciNumberBenchmarks, with three prior terms summed instead of two.
public class NthTribonacciNumberBenchmarks
{
    [Params(20, 30)]
    public int TermIndex { get; set; }

    [Benchmark(Baseline = true)]
    public int NaiveRecursion() => NthTribonacciNumberSolution.TribonacciByNaiveRecursion(TermIndex);

    [Benchmark]
    public int MemoizedTopDown() => NthTribonacciNumberSolution.TribonacciByMemoizedTopDown(TermIndex);

    /// <summary>The sum over the walks along a line, one place after another.</summary>
    [Benchmark]
    public int LineWalk() => NthTribonacciNumberSolution.TribonacciByLineWalk(TermIndex);

    /// <summary>The same sum, written out for its longest step.</summary>
    [Benchmark]
    public int WrittenOutWalk() => NthTribonacciNumberSolution.TribonacciByWrittenOutWalk(TermIndex);
}
