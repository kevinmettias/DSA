namespace DSAExperimentation.LeetCode.Solutions.LongestBinarySubsequenceLessThanOrEqualToK;

// The domain the subset enumeration supports: a binary string whose characters an unsigned 64-bit mask
// can address. The bound is the solution's one declaration, read here and by its refusal, and Reason is
// the message that refusal throws.
internal static class LongestBinarySubsequenceLessThanOrEqualToKDomain
{
    internal const string Reason = "The subset enumeration's 64-bit mask reaches 63 elements at most.";

    public static bool IsInDomain(string bits, int maxValue) =>
        bits.Length <= LongestBinarySubsequenceLessThanOrEqualToKSolution.LargestMaskableElementCount;
}
