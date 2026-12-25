using DSAExperimentation.Products.Sequences.Patterns;

namespace DSAExperimentation.Tests.Products.Sequences.Patterns;

// PrefixFunctionPatternSearch forwards to PrefixFunctionSearch: the same starts, overlapping ones included.
public sealed partial class PrefixFunctionPatternSearchTests
{
    private static readonly int[] Starts = [1, 3];

    [Fact]
    public void FindAll_Banana_IsTheSearchsStarts() => Assert.Equal(Starts, PrefixFunctionPatternSearch.FindAll("banana", "ana"));
}
