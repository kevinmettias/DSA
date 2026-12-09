using DSAExperimentation.Algorithms.Sequences.StringMatching;

namespace DSAExperimentation.Tests.Algorithms.Sequences.StringMatching;

// PrefixFunctionPatternSearch forwards to PrefixFunctionSearch: the same starts, overlapping ones included.
public sealed partial class PrefixFunctionPatternSearchTests
{
    private static readonly int[] Starts = [1, 3];

    [Fact]
    public void FindAll_Banana_IsTheSearchsStarts() => Assert.Equal(Starts, PrefixFunctionPatternSearch.FindAll("banana", "ana"));
}
