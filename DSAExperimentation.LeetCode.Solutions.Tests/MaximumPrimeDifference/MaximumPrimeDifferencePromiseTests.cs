using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.MaximumPrimeDifference;

namespace DSAExperimentation.LeetCode.Solutions.Tests.MaximumPrimeDifference;

// The promise's catalog cases: LeetCodeCatalog.Cases is the examples, then the dataset. Every case
// the promise drops holds no prime at all, and every one it keeps holds at least one.
public sealed partial class MaximumPrimeDifferencePromiseTests
{
    public static TheoryData<int[], bool> Inputs =>
        new()
        {
            { [4, 2, 9, 5, 3], true },
            { [4, 8, 2, 8], true },
            { [1, 4, 6, 8, 10], false },
            { [1], false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsWhenTheInputHoldsAPrime(int[] nums, bool expected)
        => Assert.Equal(expected, MaximumPrimeDifferencePromise.IsKeptBy(nums));

    [Fact]
    public void IsKeptBy_CatalogCases_DropsOnlyTheInputsWithoutAPrime()
        => CatalogPromiseAssertions.KeepsExactlyTheCasesInsideTheStatedGuarantee(
            LeetCodeCatalog.Cases("maximum-prime-difference"),
            testCase => MaximumPrimeDifferencePromise.IsKeptBy(testCase.Input<int[]>(0)),
            3,
            testCase => testCase.Input<int[]>(0).Any(IsPrime));

    // The statement's "The input is generated such that the number of prime numbers in the nums is
    // at least one", read without the promise's own trial division from the smallest prime.
    private static bool IsPrime(int value)
    {
        if (value < 2)
        {
            return false;
        }

        for (var divisor = 2; divisor * divisor <= value; divisor++)
        {
            if (value % divisor == 0)
            {
                return false;
            }
        }

        return true;
    }
}
