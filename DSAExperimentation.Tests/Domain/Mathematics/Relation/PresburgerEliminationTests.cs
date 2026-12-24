using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

// Presburger quantifier elimination decides ∃x 2x=4 true and 2x=3 false.
public sealed class PresburgerEliminationTests
{
    [Fact]
    public void PresburgerQuantifierElimination_DecidesSmallSentences()
    {
        Assert.True(PresburgerElimination.ExistsSolution(2, 4));
        Assert.False(PresburgerElimination.ExistsSolution(2, 3));
        Assert.True(PresburgerElimination.ExistsSolution(0, 0));
        Assert.False(PresburgerElimination.ExistsSolution(0, 1));
    }

    [Fact]
    public void ExistsSolution_ForMinusOneAndTheSmallestInt_IsTrue()
        => Assert.True(PresburgerElimination.ExistsSolution(-1, int.MinValue));
}
