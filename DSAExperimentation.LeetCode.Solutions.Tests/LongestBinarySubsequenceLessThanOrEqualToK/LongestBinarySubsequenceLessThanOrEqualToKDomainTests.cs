using DSAExperimentation.LeetCode.Solutions.LongestBinarySubsequenceLessThanOrEqualToK;

namespace DSAExperimentation.LeetCode.Solutions.Tests.LongestBinarySubsequenceLessThanOrEqualToK;

public sealed partial class LongestBinarySubsequenceLessThanOrEqualToKDomainTests
{
    [Fact]
    public void IsInDomain_TrueAtTheBoundAndFalsePastIt()
    {
        var largest = LongestBinarySubsequenceLessThanOrEqualToKSolution.LargestMaskableElementCount;

        Assert.True(LongestBinarySubsequenceLessThanOrEqualToKDomain.IsInDomain(new string('1', largest), 1));
        Assert.False(LongestBinarySubsequenceLessThanOrEqualToKDomain.IsInDomain(new string('1', largest + 1), 1));
    }

    [Fact]
    public void Refusal_RefusesPastTheBound()
    {
        var largest = LongestBinarySubsequenceLessThanOrEqualToKSolution.LargestMaskableElementCount;

        Assert.Equal(1UL << largest, LongestBinarySubsequenceLessThanOrEqualToKSolution.SubsetMaskBound(largest));
        Assert.Throws<ArgumentOutOfRangeException>(
            () => LongestBinarySubsequenceLessThanOrEqualToKSolution.SubsetMaskBound(largest + 1));
    }
}
