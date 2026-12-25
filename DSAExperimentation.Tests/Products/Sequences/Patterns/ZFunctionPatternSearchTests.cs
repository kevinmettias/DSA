using DSAExperimentation.Products.Sequences.Patterns;

namespace DSAExperimentation.Tests.Products.Sequences.Patterns;

// ZFunctionPatternSearch forwards to ZFunction: the same starts, overlapping ones included.
public sealed partial class ZFunctionPatternSearchTests
{
    private static readonly int[] Starts = [1, 3];

    [Fact]
    public void FindAll_Banana_IsTheSearchsStarts() => Assert.Equal(Starts, ZFunctionPatternSearch.FindAll("banana", "ana"));
}
