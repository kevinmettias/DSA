using DSAExperimentation.Algorithms.Sequences.StringMatching;

namespace DSAExperimentation.Tests.Algorithms.Sequences.StringMatching;

// RollingHashPatternSearch forwards to RollingHashSearch: the same starts, overlapping ones included.
public sealed partial class RollingHashPatternSearchTests
{
    private static readonly int[] Starts = [1, 3];

    [Fact]
    public void FindAll_Banana_IsTheSearchsStarts() => Assert.Equal(Starts, RollingHashPatternSearch.FindAll("banana", "ana"));
}
