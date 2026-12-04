namespace DSAExperimentation.LeetCode.Solutions.FindPolygonWithTheLargestPerimeter;

// The domain the subset brute force supports: a side set whose elements an unsigned 64-bit mask can
// address. The bound is the solution's one declaration, read here and by its refusal, and Reason is
// the message that refusal throws.
internal static class FindPolygonWithTheLargestPerimeterDomain
{
    internal const string Reason = "The subset enumeration's 64-bit mask reaches 63 elements at most.";

    public static bool IsInDomain(int[] nums) =>
        nums.Length <= FindPolygonWithTheLargestPerimeterSolution.LargestMaskableElementCount;
}
