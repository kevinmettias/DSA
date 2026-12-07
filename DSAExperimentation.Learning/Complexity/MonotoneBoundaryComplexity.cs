using DSAExperimentation.Learning.Model;
using DSAExperimentation.LeetCode.Solutions.CapacityToShipPackagesWithinDDays;
using DSAExperimentation.LeetCode.Solutions.FindFirstAndLastPositionOfElementInSortedArray;
using DSAExperimentation.LeetCode.Solutions.FirstBadVersion;
using DSAExperimentation.LeetCode.Solutions.KokoEatingBananas;
using DSAExperimentation.LeetCode.Solutions.SearchInsertPosition;
using DSAExperimentation.LeetCode.Solutions.SplitArrayLargestSum;
using DSAExperimentation.LeetCode.Solutions.SqrtX;

namespace DSAExperimentation.Learning.Complexity;

// The monotone boundary search slice's strategies under their problems' constraints (O11). Each
// bisecting strategy evaluates its predicate once per halving of the candidate range, which is the
// library's MonotonePredicateSearch and BinarySearch contract; the record reads that contract in the
// problem's quantities and adds what one evaluation costs. Integer arithmetic and comparison are O(1)
// throughout, which every problem's 32-bit bounds allow.
internal static class MonotoneBoundaryComplexity
{
    private const string ConstantArithmetic = "integer arithmetic and comparisons take O(1)";

    private const string SortedInput = "nums is sorted in non-decreasing order, as the statement guarantees";

    private const string MonotonePredicate =
        "the feasibility predicate is monotone in the candidate, which the search assumes and never checks";

    private static readonly ComplexityVariable ArrayLength = new("n", "nums.length");

    internal static IReadOnlyList<ComplexityRecord> All { get; } =
    [
        new(
            typeof(SearchInsertPositionSolution),
            nameof(SearchInsertPositionSolution.SearchInsertByLinearScan),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(1)",
            [ArrayLength],
            [SortedInput, ConstantArithmetic],
            [new("one forward pass until an element is at least target", "O(n)")]),
        new(
            typeof(SearchInsertPositionSolution),
            nameof(SearchInsertPositionSolution.SearchInsertByBinarySearchLowerBound),
            "O(log n)",
            ComplexityBound.WorstCase,
            "O(1)",
            [ArrayLength],
            [SortedInput, ConstantArithmetic],
            [new("BinarySearch.LowerBound, comparisons", "O(log n)")]),
        new(
            typeof(FindFirstAndLastPositionOfElementInSortedArraySolution),
            nameof(FindFirstAndLastPositionOfElementInSortedArraySolution.SearchRangeByLinearScan),
            "O(n)",
            ComplexityBound.WorstCase,
            "O(1)",
            [ArrayLength],
            [SortedInput, ConstantArithmetic, "the two-element answer is output, not auxiliary space"],
            [new("Array.IndexOf from the front", "O(n)"), new("Array.LastIndexOf from the back, when target occurs", "O(n)")]),
        new(
            typeof(FindFirstAndLastPositionOfElementInSortedArraySolution),
            nameof(FindFirstAndLastPositionOfElementInSortedArraySolution.SearchRangeByBinarySearchBounds),
            "O(log n)",
            ComplexityBound.WorstCase,
            "O(1)",
            [ArrayLength],
            [SortedInput, ConstantArithmetic, "the two-element answer is output, not auxiliary space"],
            [new("BinarySearch.LowerBound, comparisons", "O(log n)"), new("BinarySearch.UpperBound, comparisons", "O(log n)")]),
        new(
            typeof(FirstBadVersionSolution),
            nameof(FirstBadVersionSolution.FirstBadVersionByLinearScan),
            "O(b)",
            ComplexityBound.WorstCase,
            "O(1)",
            [new("b", "the first bad version, at most n, the version count")],
            ["one isBadVersion call takes O(1)"],
            [new("isBadVersion calls, versions 1 to b", "O(b)")]),
        new(
            typeof(FirstBadVersionSolution),
            nameof(FirstBadVersionSolution.FirstBadVersionByPredicateSearch),
            "O(log n)",
            ComplexityBound.WorstCase,
            "O(1)",
            [new("n", "the version count")],
            ["one isBadVersion call takes O(1)", "the versions from the first bad one on are all bad, as the statement says"],
            [new("MonotonePredicateSearch.FirstTrue over [1, n], isBadVersion calls", "O(log n)")]),
        new(
            typeof(SqrtXSolution),
            nameof(SqrtXSolution.RootByNewtonIteration),
            "O(log x)",
            ComplexityBound.WorstCase,
            "O(1)",
            [new("x", "the input value")],
            [
                ConstantArithmetic,
                "Newton's iteration starts above the root and roughly halves the guess while it is far from it, " +
                "then converges quadratically, so the iteration count is logarithmic and, for x below 2^31, bounded by a constant",
            ],
            [new("Newton iterations, each one division and one comparison", "O(log x)")]),
        new(
            typeof(SqrtXSolution),
            nameof(SqrtXSolution.RootByBinarySearch),
            "O(log c)",
            ComplexityBound.WorstCase,
            "O(1)",
            [new("c", "min(x, 46 341), the last candidate IntegerSquareRoot.Floor searches, x being the input value")],
            [ConstantArithmetic, "squaring a candidate below 46 342 fits a long"],
            [new("IntegerSquareRoot.Floor, MonotonePredicateSearch.FirstTrue over [0, c], square comparisons", "O(log c)")]),
        new(
            typeof(KokoEatingBananasSolution),
            nameof(KokoEatingBananasSolution.MinEatingSpeedByManualBisection),
            "O(n log M)",
            ComplexityBound.WorstCase,
            "O(1)",
            [new("n", "piles.length"), new("M", "max(piles), the fastest speed worth trying")],
            [ConstantArithmetic, MonotonePredicate],
            [new("bisection over speeds [1, M], probes", "O(log M)"), new("hours needed at one speed, a pass over piles", "O(n)")],
            new("max(piles), one pass", "O(n)")),
        new(
            typeof(KokoEatingBananasSolution),
            nameof(KokoEatingBananasSolution.MinEatingSpeedByPredicateSearch),
            "O(n log M)",
            ComplexityBound.WorstCase,
            "O(1)",
            [new("n", "piles.length"), new("M", "max(piles), the fastest speed worth trying")],
            [ConstantArithmetic, MonotonePredicate],
            [
                new("MonotonePredicateSearch.FirstTrue over speeds [1, M], probes", "O(log M)"),
                new("ClearsEveryPile at one speed, a pass over piles", "O(n)"),
            ],
            new("max(piles), one pass", "O(n)")),
        new(
            typeof(CapacityToShipPackagesWithinDDaysSolution),
            nameof(CapacityToShipPackagesWithinDDaysSolution.ShipWithinDaysByManualBisection),
            "O(n log(S - W + 1))",
            ComplexityBound.WorstCase,
            "O(1)",
            [new("n", "weights.length"), new("S", "sum(weights)"), new("W", "max(weights)")],
            [ConstantArithmetic, MonotonePredicate],
            [
                new("bisection over capacities [W, S], probes", "O(log(S - W + 1))"),
                new("days needed at one capacity, a loading pass over weights", "O(n)"),
            ],
            new("max(weights) and sum(weights), two passes", "O(n)")),
        new(
            typeof(CapacityToShipPackagesWithinDDaysSolution),
            nameof(CapacityToShipPackagesWithinDDaysSolution.ShipWithinDaysByPredicateSearch),
            "O(n log(S - W + 1))",
            ComplexityBound.WorstCase,
            "O(1)",
            [new("n", "weights.length"), new("S", "sum(weights)"), new("W", "max(weights)")],
            [ConstantArithmetic, MonotonePredicate],
            [
                new("MonotonePredicateSearch.FirstTrue over capacities [W, S], probes", "O(log(S - W + 1))"),
                new("ShipsWithinDays at one capacity, a loading pass over weights", "O(n)"),
            ],
            new("max(weights) and sum(weights), two passes", "O(n)")),
        new(
            typeof(SplitArrayLargestSumSolution),
            nameof(SplitArrayLargestSumSolution.MinimizedLargestSumByManualBinarySearch),
            "O(n log(S - W + 1))",
            ComplexityBound.WorstCase,
            "O(1)",
            [new("n", "nums.length"), new("S", "sum(nums)"), new("W", "max(nums)")],
            [ConstantArithmetic, MonotonePredicate],
            [
                new("bisection over limits [W, S], probes", "O(log(S - W + 1))"),
                new("subarrays needed under one limit, a greedy pass over nums", "O(n)"),
            ],
            new("max(nums) and sum(nums), two passes", "O(n)")),
        new(
            typeof(SplitArrayLargestSumSolution),
            nameof(SplitArrayLargestSumSolution.MinimizedLargestSumByPredicateSearch),
            "O(n log(S - W + 1))",
            ComplexityBound.WorstCase,
            "O(1)",
            [new("n", "nums.length"), new("S", "sum(nums)"), new("W", "max(nums)")],
            [ConstantArithmetic, MonotonePredicate],
            [
                new("MonotonePredicateSearch.FirstTrue over limits [W, S], probes", "O(log(S - W + 1))"),
                new("SplitsWithinLimit under one limit, a greedy pass over nums", "O(n)"),
            ],
            new("max(nums) and sum(nums), two passes", "O(n)")),
    ];
}
