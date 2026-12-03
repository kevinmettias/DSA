namespace DSAExperimentation.LeetCode.Solutions.UglyNumberIII;

// LC 1201's promise about its input: the three factors multiply within LeetCode's range for them, and
// the requested rank is reached inside the result range the statement guarantees. The statement states
// "1 <= n, a, b, c <= 10^9", "1 <= a * b * c <= 10^18" and "It is guaranteed that the result will be in
// range [1, 2 * 10^9]". LeetCode's judge never poses another.
//
// Eight of the dataset's cases multiply past the product bound - cases 3, 79 and 111 reach 10^27, case
// 31 999999797000013718999691363, case 57 6000000000000000000, case 67 999999787000015038999647893,
// case 97 999999997000000002000000000 and case 118 1000003000002000000. Two more keep that bound but
// break the result guarantee: case 12 (rank 100,000,000 over factors 41, 89 and 97) reaches its rank at
// 2,207,652,973, and case 124 (rank 1,000,000,000 over 10, 11 and 12) at 4,125,000,000, both past
// 2 * 10^9; their recorded 2,000,000,000 is the upper bound clamped rather than either answer. A
// harness that runs them asks this first.
internal static class UglyNumberIIIPromise
{
    // The statement's "10^18".
    private const long LargestFactorProduct = 1_000_000_000_000_000_000;

    // The statement's "2 * 10^9", the largest result it guarantees.
    private const long LargestResult = 2_000_000_000;

    public static bool IsKeptBy(int rank, int firstFactor, int secondFactor, int thirdFactor)
    {
        // Wider than long: 10^9 * 10^9 * 10^9 is 10^27, which a 64-bit product would wrap.
        var product = (Int128)firstFactor * secondFactor * thirdFactor;

        if (product < 1 || product > LargestFactorProduct)
        {
            return false;
        }

        // The rank-th ugly number is at or below 2 * 10^9 exactly when that many ugly numbers fit
        // under it. The problem's counting rule answers that in long - three terms of up to 2 * 10^9
        // sum past int - and the product bound above keeps every LCM it divides by inside long too.
        var multiples = new MultiplesOfThreeFactors(
            firstFactor, secondFactor, thirdFactor, LargestResult);

        return multiples.CountUpTo(LargestResult) >= rank;
    }
}
