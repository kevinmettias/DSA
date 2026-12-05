using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.ReverseBits;

namespace DSAExperimentation.LeetCode.Solutions.Tests.ReverseBits;

// The promise's catalog cases: LeetCodeCatalog.Cases is the examples, then the dataset. The one case
// it drops reverses to 2^31, which the signed int the question returns cannot hold.
public sealed partial class ReverseBitsPromiseTests
{
    public static TheoryData<uint, bool> Inputs =>
        new()
        {
            { 43261596u, true },
            { 2147483644u, true },
            { 0u, true },
            { 1u, false },
            { 3u, false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsWhenTheInputIsAnEvenSignedValue(uint value, bool expected)
        => Assert.Equal(expected, ReverseBitsPromise.IsKeptBy(value));

    [Fact]
    public void IsKeptBy_CatalogCases_DropsExactlyTheCasesWhoseAnswerLeavesAnInt()
        => CatalogPromiseAssertions.KeepsExactlyTheCasesInsideTheStatedGuarantee(
            LeetCodeCatalog.Cases("reverse-bits"),
            testCase => ReverseBitsPromise.IsKeptBy(testCase.Input<uint>(0)),
            1,
            testCase => IsWithinStatedBounds(testCase.Input<uint>(0)));

    // The statement's "0 <= n <= 2^31 - 2" and "n is even".
    private static bool IsWithinStatedBounds(uint value) => value <= 2_147_483_646 && value % 2 == 0;
}
