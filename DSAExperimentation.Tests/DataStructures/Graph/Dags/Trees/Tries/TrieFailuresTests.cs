using DSAExperimentation.DataStructures.Graph.Dags.Trees.Tries;

namespace DSAExperimentation.Tests.DataStructures.Graph.Dags.Trees.Tries;

public sealed partial class TrieFailuresTests
{
    [Fact]
    public void ThrowNotAChildRank_NamesTheRank() =>
        Assert.Equal("rank", Assert.Throws<ArgumentOutOfRangeException>(() => TrieFailures.ThrowNotAChildRank(2)).ParamName);

    [Fact]
    public void ThrowCountFull_IsAnOverflow() =>
        Assert.Throws<OverflowException>(TrieFailures.ThrowCountFull);
}
