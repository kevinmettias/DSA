using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class HornFillingTests
{
    private static readonly FiniteCategory Arrow = new(2, [0, 1, 0], [0, 1, 1], [0, 1], new[,] { { 0, -1, -1 }, { -1, 1, 2 }, { 2, -1, -1 } });

    // Two objects with an arrow each way that undo each other: 0 and 1 are the identities, 2 goes there and 3 back.
    private static readonly FiniteCategory Isomorphism = new(
        2, [0, 1, 0, 1], [0, 1, 1, 0], [0, 1], new[,] { { 0, -1, -1, 3 }, { -1, 1, 2, -1 }, { 2, -1, -1, 1 }, { -1, 3, 0, -1 } });

    private static readonly FiniteCategory Idempotent = new(1, [0, 0], [0, 0], [0], new[,] { { 0, 1 }, { 1, 1 } });

    private static readonly FiniteCategory TwoElementGroup = new(1, [0, 0], [0, 0], [0], new[,] { { 0, 1 }, { 1, 0 } });

    // Two arrows in a row have one composite, and three in a row associate, so all inner horns have one filler. The outer ones
    // ask to divide by an arrow, which works just when all have inverses.
    [Fact]
    public void Nerve_IsAKanComplexExactlyForAGroupoid()
    {
        foreach (var (category, isGroupoid) in new[] { (Arrow, false), (Idempotent, false), (Isomorphism, true), (TwoElementGroup, true) })
        {
            var nerve = new NerveSimplicialSet(category, 3);

            Assert.True(SimplicialSetLaws.SatisfiesIdentities(nerve));
            Assert.True(HornFilling.HasUniqueInnerFillers(nerve));
            Assert.True(HornFilling.HasInnerFillers(nerve));
            Assert.Equal(isGroupoid, HornFilling.IsKan(nerve));
        }
    }

    // From object 0 the arrow and the identity form a horn without its face 0: that face would be an arrow back.
    [Fact]
    public void ArrowNerve_HasAnOuterHornThatNothingFills()
    {
        var nerve = new NerveSimplicialSet(Arrow, 2);
        var horns = HornFilling.Horns(nerve, 2, 0).ToArray();
        var empty = horns.Where(horn => HornFilling.Fillers(nerve, horn).Count == 0).ToArray();

        Assert.All(horns, horn => Assert.Equal(-1, horn[0]));
        Assert.Single(empty);
        Assert.Equal((2, 0), (SourceArrow(nerve, empty[0][2]), SourceArrow(nerve, empty[0][1])));
    }

    // For every category with one object and three arrows: a table that associates gives a nerve with unique inner fillers.
    [Fact]
    public void Nerve_OfEveryMonoidOfThreeElements_IsKanExactlyWhenItIsAGroup()
    {
        var (monoids, groups) = (0, 0);

        for (var code = 0; code < 81; code++)
        {
            int[] entries = [code % 3, code / 3 % 3, code / 9 % 3, code / 27];
            var table = new[,] { { 0, 1, 2 }, { 1, entries[0], entries[1] }, { 2, entries[2], entries[3] } };
            int[] all = [0, 1, 2];

            if (!all.All(a => all.All(b => all.All(c => table[table[a, b], c] == table[a, table[b, c]]))))
            {
                continue;
            }

            var nerve = new NerveSimplicialSet(new(1, [0, 0, 0], [0, 0, 0], [0], table), 3);
            var isGroup = all.All(a => all.Any(b => table[a, b] == 0));
            monoids++;
            groups += isGroup ? 1 : 0;
            Assert.True(HornFilling.HasUniqueInnerFillers(nerve));
            Assert.Equal(isGroup, HornFilling.IsKan(nerve));
        }

        // Of the monoids on three named elements with a given identity, one is a group.
        Assert.Equal(1, groups);
        Assert.Equal(11, monoids);
    }

    // The edges of a triangle are no category: nothing is the composite of 01 and 12. With the inside there is one.
    [Fact]
    public void OrderedComplex_HasInnerFillersOnlyWithTheTriangle()
    {
        var hollow = new OrderedComplexSimplicialSet(FiniteSimplicialComplex.FromMaximalFaces([[0, 1], [1, 2], [0, 2]]), 2);
        var solid = new OrderedComplexSimplicialSet(FiniteSimplicialComplex.FromMaximalFaces([[0, 1, 2]]), 3);

        Assert.True(SimplicialSetLaws.SatisfiesIdentities(hollow));
        Assert.True(SimplicialSetLaws.SatisfiesIdentities(solid));
        Assert.False(HornFilling.HasInnerFillers(hollow));
        Assert.True(HornFilling.HasUniqueInnerFillers(solid));
        Assert.False(HornFilling.IsKan(solid));
    }

    // Leaving the degenerate simplices in does not change the homology, as long as no degree above the top one is asked for.
    [Fact]
    public void OrderedComplex_HasTheHomologyOfTheComplex()
    {
        var projectivePlane = FiniteSimplicialComplex.FromMaximalFaces(
            [[0, 1, 2], [0, 2, 3], [0, 3, 4], [0, 4, 5], [0, 1, 5], [1, 2, 4], [2, 3, 5], [1, 3, 4], [2, 4, 5], [1, 3, 5]]);
        var set = new OrderedComplexSimplicialSet(projectivePlane, 2);

        Assert.Equal(SimplicialHomology.BettiNumbers<ModuloTwo>(projectivePlane), SimplicialSetHomology.BettiNumbers<ModuloTwo>(set));
        Assert.Equal(SimplicialHomology.BettiNumbers<ModuloThree>(projectivePlane), SimplicialSetHomology.BettiNumbers<ModuloThree>(set));
    }

    // The arrows of a nerve are its simplices of dimension 1, in the order of their sources and then of the category.
    private static int SourceArrow(NerveSimplicialSet nerve, int simplex) =>
        Enumerable.Range(0, 3).Where(arrow => Arrow.Source(arrow) == nerve.Face(1, simplex, 1) && Arrow.Target(arrow) == nerve.Face(1, simplex, 0)).Single();
}
