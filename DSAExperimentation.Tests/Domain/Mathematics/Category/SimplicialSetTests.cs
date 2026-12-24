using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// The nerve of the terminal category has one simplex in each degree and satisfies the simplicial
// identities; its chain complex has Betti numbers [1,0,0]. The nerve of the two-object category
// with one nonidentity arrow 0→1 is also contractible and satisfies the identities.
public sealed class SimplicialSetTests
{
    [Fact]
    public void TerminalCategoryNerve_SatisfiesIdentitiesAndHasPointHomology()
    {
        var terminal = new FiniteCategory(1, [0], [0], [0], new[,] { { 0 } });
        ISimplicialSet nerve = new NerveSimplicialSet(terminal, 2);

        Assert.True(SimplicialSetLaws.SatisfiesIdentities(nerve));
        Assert.Equal(1, nerve.Count(0));
        Assert.Equal(1, nerve.Count(1));
        Assert.Equal(1, nerve.Count(2));
        Assert.Equal([1, 0, 0], SimplicialSetHomology.BettiNumbers<ModuloThree>(nerve));
    }

    [Fact]
    public void DiscreteTwoObjectNerve_HasTwoComponentsAndNoHigherHomology()
    {
        // Morphisms: 0 = id_0 and 1 = id_1, with no arrow between the objects.
        var category = new FiniteCategory(
            2,
            [0, 1],
            [0, 1],
            [0, 1],
            new[,]
            {
                { 0, -1 },
                { -1, 1 },
            });
        ISimplicialSet nerve = new NerveSimplicialSet(category, 2);

        Assert.True(SimplicialSetLaws.SatisfiesIdentities(nerve));
        Assert.Equal(2, nerve.Count(0));
        Assert.Equal(2, nerve.Count(1));
        Assert.Equal(2, nerve.Count(2));
        Assert.Equal([2, 0, 0], SimplicialSetHomology.BettiNumbers<ModuloTwo>(nerve));
    }

    // The interval is contractible although each of its represented degrees holds degenerate simplices.
    [Fact]
    public void ArrowCategoryNerve_IsContractibleInEveryRepresentedDegree()
    {
        var arrow = new FiniteCategory(2, [0, 1, 0], [0, 1, 1], [0, 1], new[,] { { 0, -1, -1 }, { -1, 1, 2 }, { 2, -1, -1 } });
        ISimplicialSet nerve = new NerveSimplicialSet(arrow, 2);

        Assert.True(SimplicialSetLaws.SatisfiesIdentities(nerve));
        Assert.Equal([1, 0, 0], SimplicialSetHomology.BettiNumbers<ModuloTwo>(nerve));
    }

    // The nerve of the two-element group is infinite projective space with one cell in each dimension, so what its first
    // three degrees generate is projective 3-space.
    [Fact]
    public void TwoElementGroupNerve_ThroughDegreeThree_IsProjectiveThreeSpace()
    {
        var group = new FiniteCategory(1, [0, 0], [0, 0], [0], new[,] { { 0, 1 }, { 1, 0 } });
        ISimplicialSet nerve = new NerveSimplicialSet(group, 3);

        Assert.Equal([1, 1, 1, 1], SimplicialSetHomology.BettiNumbers<ModuloTwo>(nerve));
        Assert.Equal([1, 0, 0, 1], SimplicialSetHomology.BettiNumbers<ModuloThree>(nerve));
    }
}
