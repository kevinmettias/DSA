using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Domain.Mathematics.Algebra.Numerals;
using DSAExperimentation.LeetCode.Solutions.FindTriangularSumOfAnArray;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are FindTriangularSumOfAnArraySolution's, the same methods
// FindTriangularSumOfAnArraySolutionTests proves correct. No closed-form shortcut is
// composable from this repo's primitives, so both run the identical O(n^2) pairwise
// reduction - a raw in-place int[] buffer against this repo's own DynamicArray<int>
// rebuilt fresh each round - isolating the primitive's own overhead rather than
// comparing two different algorithms. LC 2221 caps the array at 1000 digits, so the
// larger Length is that cap.
public class FindTriangularSumOfAnArrayBenchmarks
{
    private const int RandomSeed = 2221; // LC problem number

    private int[] _nums = [];

    [Params(200, 1_000)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(RandomSeed);
        // LC 2221's inputs are single decimal digits.
        _nums = SeededDraws.Values(Length, 0, DecimalDigits.Size, random);
    }

    [Benchmark(Baseline = true)]
    public int InPlaceArrayReduction() => FindTriangularSumOfAnArraySolution.TriangularSumByInPlaceArray(_nums);

    [Benchmark]
    public int DynamicArrayReduction() => FindTriangularSumOfAnArraySolution.TriangularSumByDynamicArray(_nums);
}
