using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

// AFA bisimilarity as the greatest fixed point and the finite Ramsey property.
public sealed class NonWellFoundedSetsTests
{
    [Fact]
    public void Bisimulation_IdentifiesASelfLoopWithATwoCycle()
    {
        var selfLoop = new SetGraph(1, [[0]]);
        var twoCycle = new SetGraph(2, [[1], [0]]);
        var leaf = new SetGraph(1, [[]]);

        Assert.True(Bisimulation.AreBisimilar(selfLoop, 0, twoCycle, 0));
        Assert.False(Bisimulation.AreBisimilar(selfLoop, 0, leaf, 0));
        Assert.True(Bisimulation.AreBisimilar(leaf, 0, leaf, 0));
    }

    [Fact]
    public void Ramsey_R33IsSixAndNotFive()
    {
        Assert.True(RamseyFacts.EveryColoringHasMonochromaticClique(6, 3, 2));
        Assert.False(RamseyFacts.EveryColoringHasMonochromaticClique(5, 3, 2));
    }
}
