using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class IndexSpineTests
{
    [Fact]
    public void IndexSpine_MatchesTheTopologicalIndex()
    {
        Assert.Equal(1, IndexSpine.AtiyahSingerWitness([2, 1]));
        Assert.True(IndexSpine.MatchesTopologicalIndex(2, 1, [2, 1]));
    }
}
