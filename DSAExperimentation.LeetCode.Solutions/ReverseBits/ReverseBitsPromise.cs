namespace DSAExperimentation.LeetCode.Solutions.ReverseBits;

// LC 190's promise about its input: 0 <= n <= 2^31 - 2 and n is even. LeetCode's judge never poses
// another; an odd input's reversal sets bit 31, which the signed int the question returns cannot
// hold - n = 1 reverses to 2^31. Generated cases do not always keep the promise, so a harness that
// runs them asks this first.
internal static class ReverseBitsPromise
{
    // The statement's "2^31 - 2": odd n is excluded by the evenness check below.
    private const uint LargestEvenInput = 2_147_483_646;

    public static bool IsKeptBy(uint value) => value <= LargestEvenInput && value % 2 == 0;
}
