using DSAExperimentation.Products.Sequences.Patterns;

namespace DSAExperimentation.Tests.Products.Sequences.Patterns;

// RollingHashPatternSearch forwards to RollingHashSearch: the same starts, overlapping ones included.
public sealed partial class RollingHashPatternSearchTests
{
    private static readonly int[] Starts = [1, 3];

    [Fact]
    public void FindAll_Banana_IsTheSearchsStarts() => Assert.Equal(Starts, RollingHashPatternSearch.FindAll("banana", "ana"));
}
