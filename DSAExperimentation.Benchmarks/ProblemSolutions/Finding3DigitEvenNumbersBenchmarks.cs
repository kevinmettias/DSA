using DSAExperimentation.Benchmarks.Fixtures;
using DSAExperimentation.Domain.Mathematics.Algebra.Notation;
using DSAExperimentation.LeetCode.Solutions.Finding3DigitEvenNumbers;

namespace DSAExperimentation.Benchmarks.ProblemSolutions;

// Harness only: both arms are Finding3DigitEvenNumbersSolution's, the same methods
// Finding3DigitEvenNumbersSolutionTests proves correct. The digit array is LeetCode's own
// input shape, so [GlobalSetup] only has to choose its size and seed.
//
// Digits are drawn from the full 0-9 alphabet specifically so most of the ~450
// possible distinct 3-digit even numbers actually get found, giving the baseline's
// growing List.Contains scan real duplicate-checking work to pay for on every
// candidate instead of exiting a mostly-empty list immediately.
public class Finding3DigitEvenNumbersBenchmarks
{
    private const int RandomSeed = 2094; // LC problem number

    private int[] _digits = [];

    [Params(30, 100)]
    public int Length { get; set; }

    [GlobalSetup]
    public void Setup()
    {
        var random = new Random(RandomSeed);
        _digits = SeededDraws.Values(Length, 0, DecimalDigits.Size, random);
    }

    [Benchmark(Baseline = true)]
    public int[] ListContainsScanDedupe() =>
        Finding3DigitEvenNumbersSolution.FindEvenNumbersByListScanDedupe(_digits);

    [Benchmark]
    public int[] SetDedupeThenMergeSort() =>
        Finding3DigitEvenNumbersSolution.FindEvenNumbersBySetDedupe(_digits);
}
