using DSAExperimentation.LeetCode.Catalog;
using DSAExperimentation.LeetCode.Solutions.TwoSum;

namespace DSAExperimentation.LeetCode.Solutions.Tests.TwoSum;

// The promise's catalog cases: LeetCodeCatalog.Cases is the examples, then the dataset. Every case
// the promise drops has no pair or more than one, and every one it keeps has exactly one.
public sealed partial class TwoSumPromiseTests
{
    public static TheoryData<int[], int, bool> Inputs =>
        new()
        {
            { [2, 7, 11, 15], 9, true },
            { [3, 3], 6, true },
            { [1, 2, 3], 100, false },
            { [1, 2, 3, 4], 5, false },
            { [3], 6, false },
        };

    [Theory]
    [MemberData(nameof(Inputs))]
    public void IsKeptBy_Input_HoldsWhenExactlyOnePairReachesTheTarget(int[] nums, int target, bool expected)
        => Assert.Equal(expected, TwoSumPromise.IsKeptBy(nums, target));

    [Fact]
    public void IsKeptBy_CatalogCases_DropsEveryCaseWithoutExactlyOnePair()
        => CatalogPromiseAssertions.KeepsExactlyTheCasesInsideTheStatedGuarantee(
            LeetCodeCatalog.Cases("two-sum"),
            testCase => TwoSumPromise.IsKeptBy(testCase.Input<int[]>(0), testCase.Input<int>(1)),
            42,
            testCase => PairCount(testCase.Input<int[]>(0), testCase.Input<int>(1)) == 1);

    // The statement's "each input would have exactly one solution".
    private static int PairCount(int[] nums, int target)
    {
        var count = 0;

        for (var i = 0; i < nums.Length; i++)
        {
            for (var j = i + 1; j < nums.Length; j++)
            {
                if (nums[i] + nums[j] == target)
                {
                    count++;
                }
            }
        }

        return count;
    }
}
