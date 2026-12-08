using DSAExperimentation.Algorithms.Search.GameSearch;

namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch;

// Deeper-replaces (program S, R5) takes the slot only for an entry searched at least as deep as the resident one.
public sealed partial class DeeperReplacesTests
{
    private const int Deep = 4;
    private const int Shallow = 1;

    [Fact]
    public void ShouldReplace_AShallowerEntry_KeepsTheResident()
    {
        var replaces = DeeperReplaces.ShouldReplace(Entry(Deep), Entry(Shallow));

        Assert.False(replaces);
    }

    [Fact]
    public void ShouldReplace_AnEntryAsDeep_Replaces()
    {
        var replaces = DeeperReplaces.ShouldReplace(Entry(Deep), Entry(Deep));

        Assert.True(replaces);
    }

    private static TableEntry<int> Entry(int depth) => new(depth, 0, ScoreBound.Exact, 0);
}
