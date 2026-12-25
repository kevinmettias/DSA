using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.LeetCode.Solutions.MinimumStabilityFactorOfArray;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are MinimumStabilityFactorOfArraySolution's, the same
// methods CatalogCaseTests proves correct. The composed arm is
// handed a prebuilt SegmentTree<int, GcdOperation<int>>, so the O(n log n) tree build is
// charged to [GlobalSetup] rather than the binary search being measured.
public class MinimumStabilityFactorOfArrayBenchmarks
{
    private const int Seed = 3605;
    private const int MaxModifications = 20;

    private int[] _nums = [];

    private SegmentTree<int, GcdOperation<int>> _gcdTree = null!;
    [Params(200, 2_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        _nums = StabilityFactorWorkloads.Build(Length, seed: Seed);
        _gcdTree = new SegmentTree<int, GcdOperation<int>>(_nums);
    }

    [Benchmark(Baseline = true)]
    public int BruteForceGcdScan() =>
        MinimumStabilityFactorOfArraySolution.MinStabilityByBruteForceGcdScan(_nums, MaxModifications);

    [Benchmark]
    public int SegmentTreeGcd() =>
        MinimumStabilityFactorOfArraySolution.MinStabilityBySegmentTreeGcd(_gcdTree, MaxModifications);
}
