using DSAExperimentation.LeetCode.Solutions.FibonacciNumber;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: every arm is FibonacciNumberSolution's, the same methods
// CatalogCaseTests proves correct - the naive O(2^n) double-recursion baseline
// vs. this repo's Memoizer-backed O(n) top-down DP vs. the O(1)-space rolling pair.
// SequenceIndex is kept modest (<=30) because the baseline's blowup is real, not
// because the other two arms need it. The same recurrence is Climbing Stairs'
// (LC 70), which ClimbingStairsBenchmarks measures on its own terms.
public class FibonacciNumberBenchmarks
{
    [Params(20, 30)]
    public int SequenceIndex { get; set; }

    [Benchmark(Baseline = true)]
    public int NaiveRecursion() => FibonacciNumberSolution.FibByNaiveRecursion(SequenceIndex);

    [Benchmark]
    public int MemoizedTopDown() => FibonacciNumberSolution.FibByMemoizedTopDown(SequenceIndex);

    [Benchmark]
    public int IterativeRollingPair() => FibonacciNumberSolution.FibByIterativeRollingPair(SequenceIndex);

    /// <summary>The sum over the walks along a line, one place after another.</summary>
    [Benchmark]
    public int LineWalk() => FibonacciNumberSolution.FibByLineWalk(SequenceIndex);

    /// <summary>The same sum, written out for its longest step.</summary>
    [Benchmark]
    public int WrittenOutWalk() => FibonacciNumberSolution.FibByWrittenOutWalk(SequenceIndex);
}
