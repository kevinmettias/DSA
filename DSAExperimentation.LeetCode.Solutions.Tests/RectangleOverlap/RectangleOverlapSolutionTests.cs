using DSAExperimentation.LeetCode.Solutions.RectangleOverlap;

namespace DSAExperimentation.LeetCode.Solutions.Tests.RectangleOverlap;

// Harness only: both strategies are RectangleOverlapSolution's - the closed-form
// O(1) axis-interval check and the unit-grid brute force it has to beat, now under
// test itself instead of sitting unasserted as a benchmark-only baseline.
public sealed partial class RectangleOverlapSolutionTests
{
    public static TheoryData<RectangleOverlapCase> Examples =>
        new()
        {
            // LeetCode's first example: rec1 = [0,0,2,2], rec2 = [1,1,3,3] -> true
            { new RectangleOverlapCase(Rec1: [0, 0, 2, 2], Rec2: [1, 1, 3, 3], Expected: true) },
            // LeetCode's second example: rec1 = [0,0,1,1], rec2 = [1,0,2,1] -> false
            // (they touch along an edge, which is zero overlap area)
            { new RectangleOverlapCase(Rec1: [0, 0, 1, 1], Rec2: [1, 0, 2, 1], Expected: false) },
            // LeetCode's third example: rec1 = [0,0,1,1], rec2 = [2,2,3,3] -> false
            { new RectangleOverlapCase(Rec1: [0, 0, 1, 1], Rec2: [2, 2, 3, 3], Expected: false) },
            // One rectangle entirely inside the other
            { new RectangleOverlapCase(Rec1: [0, 0, 10, 10], Rec2: [3, 3, 5, 5], Expected: true) },
            // Touching at a single corner only: still zero overlap area
            { new RectangleOverlapCase(Rec1: [0, 0, 1, 1], Rec2: [1, 1, 2, 2], Expected: false) },
            // Overlapping on x but disjoint on y: both axes must overlap
            { new RectangleOverlapCase(Rec1: [0, 0, 4, 1], Rec2: [1, 5, 3, 8], Expected: false) },
            // Negative coordinates: the bounding box the grid arm allocates has to
            // be translated, not indexed from the origin
            { new RectangleOverlapCase(Rec1: [-3, -3, -1, -1], Rec2: [-2, -2, 0, 0], Expected: true) },
        };

    [Theory]
    [MemberData(nameof(Examples))]
    public void IsOverlappingByClosedFormAxisIntervals_LeetCodeExamples_ReturnsExpectedOverlap(
        RectangleOverlapCase example)
    {
        var actual = RectangleOverlapSolution.IsOverlappingByClosedFormAxisIntervals(
            example.Rec1, example.Rec2);

        Assert.Equal(example.Expected, actual);
    }

    [Theory]
    [MemberData(nameof(Examples))]
    public void IsOverlappingByUnitGridIntersectionScan_LeetCodeExamples_ReturnsExpectedOverlap(
        RectangleOverlapCase example)
    {
        var actual = RectangleOverlapSolution.IsOverlappingByUnitGridIntersectionScan(
            example.Rec1, example.Rec2);

        Assert.Equal(example.Expected, actual);
    }

    // P0.1-W5's declared domain: the scan refuses a box whose cell count does not
    // fit an int rather than index a wrapped grid. The boundary is tested on the
    // count itself, because a box of int.MaxValue cells cannot be allocated.
    public static TheoryData<long, long> RefusedBoxes =>
        new()
        {
            { (long)int.MaxValue + 1, 1 },
            { 2_000_000_000, 2_000_000_000 },
            { 0, 1 },
            { -1, 1 },
        };

    [Fact]
    public void CellCount_BoxAtTheDomain_ReturnsEveryCell() =>
        Assert.Equal(int.MaxValue, RectangleOverlapSolution.CellCount(int.MaxValue, 1));

    [Theory]
    [MemberData(nameof(RefusedBoxes))]
    public void CellCount_BoxPastTheDomain_Refuses(long boxWidth, long boxHeight) =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => RectangleOverlapSolution.CellCount(boxWidth, boxHeight));

    // The probe's case 35: a box of 2 * 10^9 by 2 * 10^9 cells, whose count wrapped
    // an int and threw OverflowException before the domain was enforced.
    [Fact]
    public void IsOverlappingByUnitGridIntersectionScan_BoxPastTheDomain_Refuses() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => RectangleOverlapSolution.IsOverlappingByUnitGridIntersectionScan(
                [-1_000_000_000, -1_000_000_000, 1_000_000_000, 1_000_000_000],
                [0, 0, 1, 1]));

    // One LeetCode example: the two rectangles and whether they overlap with a
    // positive area. The expected value is named at every construction site, so a row
    // reads as the case it is rather than as a bare `true` whose meaning is its
    // position. Nested because it is only ever used inside this test class - it is
    // this harness's own vocabulary, not a type another file would import.
    public readonly record struct RectangleOverlapCase(int[] Rec1, int[] Rec2, bool Expected);
}
