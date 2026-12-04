namespace DSAExperimentation.LeetCode.Solutions.RectangleOverlap;

// LeetCode 836. Rectangle Overlap: two axis-aligned rectangles overlap with
// positive area exactly when both axes' intervals overlap strictly.
//
// The closed-form strategy is O(1) scalar arithmetic and composes no repo
// primitive at all - the same "lighter repo-primitive fit" RectangleAreaSolution
// already documents for LC 223, whose closed-form overlap arithmetic this is the
// boolean half of. The unit-grid strategy is the naive brute force it has to
// beat: materialize rectangle 1's covered unit cells on a scratch grid, then scan
// rectangle 2's cells for a marked one. Its internals stay a plain bool[] rather
// than this repo's DynamicArray<bool>, for the reason RectangleAreaSolution gives
// - a baseline represents "what you would write without this repo", and the only
// input container here is LeetCode's own int[] pair.
//
// The unit-grid strategy is a restricted strategy (ARCHITECTURE 21.3): its declared
// domain is a bounding box of at most int.MaxValue unit cells with positive sides,
// the largest grid an int index and a bool[] can address. The statement's coordinates
// reach 10^9, so a box can hold 4 * 10^18 cells; there width * height wraps an int and
// the scan would paint or read the wrong cells (P0.1's probe saw
// IndexOutOfRangeException and OverflowException). Past the domain it refuses, and a
// catalog case it refuses is not applicable - never judged, executed or compared.
// P0.1-W6a's evidence found the six cases the scan's former 9,000,000-cell reach left
// out were all domain refusals, so that budget reach was removed in P1.8-W2 and the
// domain alone keeps them out.
[LeetCodeQuestion("rectangle-overlap", LeetCodeAnswerOrder.AsWritten, Promise = typeof(RectangleOverlapPromise))]
internal static class RectangleOverlapSolution
{
    internal const int X1 = 0;
    internal const int Y1 = 1;
    internal const int X2 = 2;
    internal const int Y2 = 3;

    // The scan's declared domain's largest cell count: an int indexes a bool[] and
    // holds every intermediate index arithmetic on it. RectangleOverlapDomain reads
    // this declaration through IsBoxRepresentable too.
    internal const int LargestSupportedCellCount = int.MaxValue;

    // Positive-area overlap on each axis independently: the intervals [x1, x2) and
    // [y1, y2) must each overlap strictly, so touching edges report false.
    public static bool IsOverlappingByClosedFormAxisIntervals(int[] rec1, int[] rec2) =>
        rec1[X1] < rec2[X2] && rec2[X1] < rec1[X2] &&
        rec1[Y1] < rec2[Y2] && rec2[Y1] < rec1[Y2];

    // The textbook brute force: paint every unit cell rectangle 1 covers onto a
    // scratch grid spanning both rectangles' bounding box, then walk rectangle 2's
    // cells looking for one already painted. O(width * height) in the bounding box
    // rather than O(1), and it answers the same question - a shared cell exists
    // exactly when the two rectangles share positive area. Its declared domain is
    // enforced by CellCount below; inside it the grid's int indices stay in bounds,
    // and the catalog cases it refuses are not applicable rather than run.
    [LeetCodeDomain(typeof(RectangleOverlapDomain))]
    [StrategyRoles(StrategyRole.Restricted)]
    public static bool IsOverlappingByUnitGridIntersectionScan(int[] rec1, int[] rec2)
    {
        var minX = Math.Min(rec1[X1], rec2[X1]);
        var minY = Math.Min(rec1[Y1], rec2[Y1]);
        var maxX = Math.Max(rec1[X2], rec2[X2]);
        var maxY = Math.Max(rec1[Y2], rec2[Y2]);

        var boxWidth = (long)maxX - minX;
        var boxHeight = (long)maxY - minY;
        var covered = new bool[CellCount(boxWidth, boxHeight)];
        var width = (int)boxWidth;

        MarkRectangle(covered, width, (minX, minY), rec1);

        return IsIntersectingMarkedGrid(covered, width, (minX, minY), rec2);
    }

    private static void MarkRectangle(bool[] covered, int width, (int X, int Y) origin, int[] rect)
    {
        for (var y = rect[Y1]; y < rect[Y2]; y++)
        {
            for (var x = rect[X1]; x < rect[X2]; x++)
            {
                covered[((y - origin.Y) * width) + (x - origin.X)] = true;
            }
        }
    }

    private static bool IsIntersectingMarkedGrid(bool[] covered, int width, (int X, int Y) origin, int[] rect)
    {
        for (var y = rect[Y1]; y < rect[Y2]; y++)
        {
            for (var x = rect[X1]; x < rect[X2]; x++)
            {
                if (covered[((y - origin.Y) * width) + (x - origin.X)])
                {
                    return true;
                }
            }
        }

        return false;
    }

    // The scan's declared domain, enforced: both sides positive and within an int,
    // and their product at most int.MaxValue, so the grid can be allocated and every
    // (row * width) + column index computed without wrapping. Computed in long and
    // checked before any cast; past the domain the strategy refuses rather than
    // answer from a wrapped grid.
    internal static int CellCount(long boxWidth, long boxHeight)
    {
        if (!IsBoxRepresentable(boxWidth, boxHeight))
        {
            throw new ArgumentOutOfRangeException(
                nameof(boxWidth),
                boxWidth,
                RectangleOverlapDomain.Reason);
        }

        return (int)(boxWidth * boxHeight);
    }

    // The domain's one predicate: a box with positive sides whose cell count an int holds. CellCount
    // and RectangleOverlapDomain both read it, so the domain and the refusal cannot disagree.
    internal static bool IsBoxRepresentable(long boxWidth, long boxHeight) =>
        // The pattern checks short-circuit, so the product is only computed once both
        // sides are known to fit an int, where it cannot overflow a long.
        boxWidth is > 0 and <= LargestSupportedCellCount
            && boxHeight is > 0 and <= LargestSupportedCellCount
            && boxWidth * boxHeight <= LargestSupportedCellCount;
}
