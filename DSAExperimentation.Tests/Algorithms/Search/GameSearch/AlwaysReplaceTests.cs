using DSAExperimentation.Algorithms.Search.GameSearch;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// Always-replace (program S, R5) takes the slot whatever the depths.
public sealed partial class AlwaysReplaceTests
{
    private const int Deep = 4;
    private const int Shallow = 1;

    [Fact]
    public void ShouldReplace_EvenAShallowerEntry_Replaces()
    {
        var replaces = AlwaysReplace.ShouldReplace(Entry(Deep), Entry(Shallow));

        Assert.True(replaces);
    }

    private static TableEntry<int> Entry(int depth) => new(depth, 0, ScoreBound.Exact, 0);
}
