using DSAExperimentation.Algorithms.Sequences.StringMatching;

namespace DSAExperimentation.Tests.Algorithms.Sequences.StringMatching;

// ZFunctionPatternSearch forwards to ZFunction: the same starts, overlapping ones included.
public sealed partial class ZFunctionPatternSearchTests
{
    private static readonly int[] Starts = [1, 3];

    [Fact]
    public void FindAll_Banana_IsTheSearchsStarts() => Assert.Equal(Starts, ZFunctionPatternSearch.FindAll("banana", "ana"));
}
