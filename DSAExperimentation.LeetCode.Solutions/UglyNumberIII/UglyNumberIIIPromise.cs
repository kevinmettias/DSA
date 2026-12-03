namespace DSAExperimentation.LeetCode.Solutions.UglyNumberIII;

// LC 1201's promise about its input: the three factors multiply within LeetCode's range for them. The
// statement states "1 <= n, a, b, c <= 10^9" and "1 <= a * b * c <= 10^18". LeetCode's judge never
// poses another. Eight of the dataset's cases multiply past it - cases 3, 79 and 111 reach 10^27, case
// 31 999999797000013718999691363, case 57 6000000000000000000, case 67 999999787000015038999647893,
// case 97 999999997000000002000000000 and case 118 1000003000002000000 - so the rank they define runs
// past the result range the statement guarantees. A harness that runs them asks this first.
internal static class UglyNumberIIIPromise
{
    // The statement's "10^18".
    private const long LargestFactorProduct = 1_000_000_000_000_000_000;

    public static bool IsKeptBy(int rank, int firstFactor, int secondFactor, int thirdFactor)
    {
        // Wider than long: 10^9 * 10^9 * 10^9 is 10^27, which a 64-bit product would wrap.
        var product = (Int128)firstFactor * secondFactor * thirdFactor;

        return product >= 1 && product <= LargestFactorProduct;
    }
}
