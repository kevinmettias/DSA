using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Domain.Mathematics.Algebra.Numerals;
using DSAExperimentation.LeetCode.Solutions.UniqueThreeDigitEvenNumbers;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are UniqueThreeDigitEvenNumbersSolution's, the same
// methods CatalogCaseTests proves correct. LC caps digits.length at
// 10, so [Params] stays within that range rather than the larger sizes this
// project's other benchmarks use.
public class UniqueThreeDigitEvenNumbersBenchmarks
{
    private const int Seed = 3483;

    private int[] _digits = [];

    [Params(5, 10)]
    public int DigitCount { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(Seed);
        _digits = SeededDraws.Values(DigitCount, 0, DecimalDigits.Size, random);
    }

    [Benchmark(Baseline = true)]
    public int IndexPermutationScan() => UniqueThreeDigitEvenNumbersSolution.CountByIndexPermutationScan(_digits);

    [Benchmark]
    public int Backtracking() => UniqueThreeDigitEvenNumbersSolution.CountByBacktracking(_digits);
}
