namespace DSAExperimentation.LeetCode.Solutions.CountKReducibleNumbersLessThanN;

// The domain the brute force supports: a binary string a long can hold. The bound is the solution's one
// declaration, read here and by ParseBinaryDigits' refusal, and Reason is the message that refusal throws.
internal static class CountKReducibleNumbersLessThanNDomain
{
    internal const string Reason = "The brute force's 64-bit value reaches 63 binary digits at most.";

    public static bool IsInDomain(string binaryDigits, int maxSteps) =>
        binaryDigits.Length <= CountKReducibleNumbersLessThanNSolution.LargestRepresentableBinaryLength;
}
