using DSAExperimentation.LeetCode.Solutions.FindPolygonWithTheLargestPerimeter;

namespace DSAExperimentation.LeetCode.Solutions.Tests.FindPolygonWithTheLargestPerimeter;

public sealed partial class FindPolygonWithTheLargestPerimeterDomainTests
{
    [Fact]
    public void IsInDomain_TrueAtTheBoundAndFalsePastIt()
    {
        var largest = FindPolygonWithTheLargestPerimeterSolution.LargestMaskableElementCount;

        Assert.True(FindPolygonWithTheLargestPerimeterDomain.IsInDomain(new int[largest]));
        Assert.False(FindPolygonWithTheLargestPerimeterDomain.IsInDomain(new int[largest + 1]));
    }

    [Fact]
    public void Refusal_RefusesPastTheBound()
    {
        var largest = FindPolygonWithTheLargestPerimeterSolution.LargestMaskableElementCount;

        Assert.Equal(1UL << largest, FindPolygonWithTheLargestPerimeterSolution.SubsetMaskBound(largest));
        Assert.Throws<ArgumentOutOfRangeException>(() => FindPolygonWithTheLargestPerimeterSolution.SubsetMaskBound(largest + 1));
    }
}
