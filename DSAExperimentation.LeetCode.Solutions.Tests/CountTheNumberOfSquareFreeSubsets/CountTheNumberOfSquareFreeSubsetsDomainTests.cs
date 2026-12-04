using DSAExperimentation.LeetCode.Solutions.CountTheNumberOfSquareFreeSubsets;

namespace DSAExperimentation.LeetCode.Solutions.Tests.CountTheNumberOfSquareFreeSubsets;

public sealed partial class CountTheNumberOfSquareFreeSubsetsDomainTests
{
    [Fact]
    public void IsInDomain_TrueAtTheBoundAndFalsePastIt()
    {
        var largest = CountTheNumberOfSquareFreeSubsetsSolution.LargestMaskableElementCount;

        Assert.True(CountTheNumberOfSquareFreeSubsetsDomain.IsInDomain(new int[largest]));
        Assert.False(CountTheNumberOfSquareFreeSubsetsDomain.IsInDomain(new int[largest + 1]));
    }

    [Fact]
    public void Refusal_RefusesPastTheBound()
    {
        var largest = CountTheNumberOfSquareFreeSubsetsSolution.LargestMaskableElementCount;

        Assert.Equal(1UL << largest, CountTheNumberOfSquareFreeSubsetsSolution.SubsetMaskBound(largest));
        Assert.Throws<ArgumentOutOfRangeException>(() => CountTheNumberOfSquareFreeSubsetsSolution.SubsetMaskBound(largest + 1));
    }
}
