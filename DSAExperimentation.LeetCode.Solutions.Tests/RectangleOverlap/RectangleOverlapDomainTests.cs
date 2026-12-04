using DSAExperimentation.LeetCode.Solutions.RectangleOverlap;

namespace DSAExperimentation.LeetCode.Solutions.Tests.RectangleOverlap;

public sealed partial class RectangleOverlapDomainTests
{
    [Fact]
    public void IsInDomain_TrueForARepresentableBoxAndFalsePastIt()
    {
        var small = new[] { 0, 0, 1, 1 };
        var large = new[] { 0, 0, 100_000, 100_000 };

        Assert.True(RectangleOverlapDomain.IsInDomain(small, small));
        Assert.False(RectangleOverlapDomain.IsInDomain(large, large));
    }

    [Fact]
    public void Refusal_RefusesPastTheBound()
    {
        Assert.Equal(1, RectangleOverlapSolution.CellCount(1, 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => RectangleOverlapSolution.CellCount(100_000, 100_000));
    }

    // The one predicate the domain and CellCount read.
    [Fact]
    public void IsBoxRepresentable_AgreesWithCellCountAroundTheBound()
    {
        Assert.True(RectangleOverlapSolution.IsBoxRepresentable(1, 1));
        Assert.False(RectangleOverlapSolution.IsBoxRepresentable(100_000, 100_000));
    }
}
