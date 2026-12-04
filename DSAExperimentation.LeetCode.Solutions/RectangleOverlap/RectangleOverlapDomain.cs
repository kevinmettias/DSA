namespace DSAExperimentation.LeetCode.Solutions.RectangleOverlap;

// The domain the unit-grid scan supports: a bounding box with positive sides whose cell count an int
// holds. The bound is the solution's one declaration, read through IsBoxRepresentable by both this
// domain and CellCount's refusal, and Reason is the message that refusal throws.
internal static class RectangleOverlapDomain
{
    internal const string Reason =
        "The unit-grid scan's box reaches int.MaxValue unit cells at most, with positive sides.";

    public static bool IsInDomain(int[] rec1, int[] rec2)
    {
        var minX = Math.Min(rec1[RectangleOverlapSolution.X1], rec2[RectangleOverlapSolution.X1]);
        var minY = Math.Min(rec1[RectangleOverlapSolution.Y1], rec2[RectangleOverlapSolution.Y1]);
        var maxX = Math.Max(rec1[RectangleOverlapSolution.X2], rec2[RectangleOverlapSolution.X2]);
        var maxY = Math.Max(rec1[RectangleOverlapSolution.Y2], rec2[RectangleOverlapSolution.Y2]);

        return RectangleOverlapSolution.IsBoxRepresentable((long)maxX - minX, (long)maxY - minY);
    }
}
