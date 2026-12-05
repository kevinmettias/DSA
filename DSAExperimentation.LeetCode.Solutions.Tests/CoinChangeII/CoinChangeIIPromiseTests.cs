using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.CoinChangeII;

namespace DSAExperimentation.LeetCode.Solutions.Tests.CoinChangeII;

// The promise's catalog cases: LeetCodeCatalog.Cases is the examples, then the dataset. Every case
// the promise drops records a count past a signed 32-bit int, and every one it keeps records one
// that fits.
public sealed partial class CoinChangeIIPromiseTests
{
    public static TheoryData<int, int[], bool> Inputs =>
        new()
        {
            { 5, [1, 2, 5], true },
            { 3, [2], true },
            { 5001, [1], false },
            { 5000, [3, 5, 7, 8, 9, 10], false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsWhenTheCountIsASignedInt(int amount, int[] coins, bool expected)
        => Assert.Equal(expected, CoinChangeIIPromise.IsKeptBy(amount, coins));

    [Fact]
    public void IsKeptBy_CatalogCases_KeepsExactlyTheCasesInsideTheStatedGuarantee()
        => CatalogPromiseAssertions.KeepsExactlyTheCasesInsideTheStatedGuarantee(
            LeetCodeCatalog.Cases("coin-change-ii"),
            testCase => CoinChangeIIPromise.IsKeptBy(testCase.Input<int>(0), testCase.Input<int[]>(1)),
            53,
            testCase => IsWithinStatedBounds(testCase.Input<int>(0), testCase.Input<int[]>(1))
                && CatalogPromiseAssertions.IsASignedInt(testCase.ExpectedOutput));

    // The statement's "0 <= amount <= 5000", "1 <= coins.length <= 300" and "1 <= coins[i] <= 5000".
    private static bool IsWithinStatedBounds(int amount, int[] coins) =>
        amount is >= 0 and <= 5000
            && coins.Length is >= 1 and <= 300
            && coins.All(coin => coin is >= 1 and <= 5000);
}
