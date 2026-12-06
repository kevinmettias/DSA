using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.LeetCode.Solutions.RangeSumQueryImmutable;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;
using DSAExperimentation.DataStructures.Sequences.Aggregates;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: all three arms are RangeSumQueryImmutableSolution's, the same
// methods RangeSumQueryImmutableSolutionTests proves correct, run over a fixed batch of
// queries - NumArray is constructed once per arm and sumRange is called
// QueryCount times against it, the pattern LeetCode's own class exposes, so the
// comparison is "build + QueryCount O(log n) queries" and "build + QueryCount O(1)
// queries" against "no build + QueryCount O(n) rescans".
public class RangeSumQueryImmutableBenchmarks
{
    private const int QueryCount = 500;

    // LC problem number, reused as the Random seed for reproducible benchmark input.
    private const int RandomSeed = 303;

    private const int ValueRange = 1_000;

    private int[] _nums = [];

    private (int Left, int Right)[] _queries = [];

    // Every sumRange answer, in query order - what each arm returns.
    private int[] _sums = [];
    [Params(200, 5_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(RandomSeed);
        _nums = Enumerable.Range(0, Length).Select(_ => random.Next(-ValueRange, ValueRange)).ToArray();

        _queries = new (int Left, int Right)[QueryCount];
        for (var i = 0; i < QueryCount; i++)
        {
            var left = random.Next(0, Length);
            var right = random.Next(left, Length);
            _queries[i] = (left, right);
        }

        _sums = new int[QueryCount];
    }

    [Benchmark(Baseline = true)]
    public int[] BruteForceRescan()
    {
        for (var i = 0; i < _queries.Length; i++)
        {
            _sums[i] = RangeSumQueryImmutableSolution.BruteForceRescan.SumRange(_nums, _queries[i].Left, _queries[i].Right);
        }

        return _sums;
    }

    [Benchmark]
    public int[] FenwickTreeQuery()
    {
        var tree = new FenwickTree<int, Addition<int>>(_nums);

        for (var i = 0; i < _queries.Length; i++)
        {
            _sums[i] = RangeSumQueryImmutableSolution.FenwickTree.SumRange(tree, _queries[i].Left, _queries[i].Right);
        }

        return _sums;
    }

    [Benchmark]
    public int[] PrefixSumsQuery()
    {
        var sums = new PrefixSums<int, Addition<int>>(_nums);

        for (var i = 0; i < _queries.Length; i++)
        {
            _sums[i] = RangeSumQueryImmutableSolution.PrefixSums.SumRange(sums, _queries[i].Left, _queries[i].Right);
        }

        return _sums;
    }
}
