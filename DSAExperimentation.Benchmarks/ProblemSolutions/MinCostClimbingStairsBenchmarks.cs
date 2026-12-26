using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.LeetCode.Solutions.MinCostClimbingStairs;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: all three arms are MinCostClimbingStairsSolution's, the same
// methods CatalogCaseTests proves correct. NaiveRecursive is kept to a
// modest StepCount since its cost blowup (O(2^n)) is real.
public class MinCostClimbingStairsBenchmarks
{
    private const int RandomSeed = 746; // LC problem number
    private const int CostUpperBound = 100; private int[] _cost = [];

    // exclusive upper bound for generated per-step cost

    [Params(20, 30)]
    public int StepCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(RandomSeed);
        _cost = SeededDraws.Values(StepCount, 1, CostUpperBound, random);
    }

    [Benchmark(Baseline = true)]
    public int NaiveRecursive() => MinCostClimbingStairsSolution.MinCostByNaiveRecursive(_cost);

    [Benchmark]
    public int MemoizedRecurrence() => MinCostClimbingStairsSolution.MinCostByMemoizedRecurrence(_cost);

    [Benchmark]
    public int IterativeConstantSpace() => MinCostClimbingStairsSolution.MinCostByIterativeConstantSpace(_cost);

    /// <summary>The sum over the walks along a line, one place after another.</summary>
    [Benchmark]
    public int LineWalk() => MinCostClimbingStairsSolution.MinCostByLineWalk(_cost);

    /// <summary>The same sum, written out for its longest step.</summary>
    [Benchmark]
    public int WrittenOutWalk() => MinCostClimbingStairsSolution.MinCostByWrittenOutWalk(_cost);
}
