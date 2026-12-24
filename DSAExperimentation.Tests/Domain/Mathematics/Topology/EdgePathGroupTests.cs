using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Modules;
using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

public sealed class EdgePathGroupTests
{
    private static readonly FiniteSimplicialComplex Circle = FiniteSimplicialComplex.FromMaximalFaces([[0, 1], [1, 2], [0, 2]]);

    private static readonly FiniteSimplicialComplex Sphere =
        FiniteSimplicialComplex.FromMaximalFaces([[0, 1, 2], [0, 1, 3], [0, 2, 3], [1, 2, 3]]);

    // The icosahedron with opposite points made one.
    private static readonly FiniteSimplicialComplex ProjectivePlane = FiniteSimplicialComplex.FromMaximalFaces(
        [[0, 1, 2], [0, 2, 3], [0, 3, 4], [0, 4, 5], [0, 1, 5], [1, 2, 4], [2, 3, 5], [1, 3, 4], [2, 4, 5], [1, 3, 5]]);

    // Möbius's torus with the fewest vertices, seven.
    private static readonly FiniteSimplicialComplex Torus = FiniteSimplicialComplex.FromMaximalFaces(
        [.. Enumerable.Range(0, 7).SelectMany(i => new int[][] { [i, (i + 1) % 7, (i + 3) % 7], [i, (i + 2) % 7, (i + 3) % 7] })]);

    private static readonly FiniteSimplicialComplex KleinBottle = FiniteSimplicialComplex.FromMaximalFaces(
        [.. from x in Enumerable.Range(0, 4)
            from y in Enumerable.Range(0, 4)
            from triangle in new int[][]
            {
                [Turned(x, y), Turned(x + 1, y), Turned(x + 1, y + 1)], [Turned(x, y), Turned(x, y + 1), Turned(x + 1, y + 1)],
            }
            select triangle]);

    public static TheoryData<FiniteSimplicialComplex, AbelianInvariants[]> IntegerHomology => new()
    {
        { Circle, [new(1, []), new(1, [])] },
        { Sphere, [new(1, []), new(0, []), new(1, [])] },
        { ProjectivePlane, [new(1, []), new(0, [2]), new(0, [])] },
        { Torus, [new(1, []), new(2, []), new(1, [])] },
        { KleinBottle, [new(1, []), new(1, [2]), new(0, [])] },
    };

    // Hurewicz: the first homology group is the fundamental group made abelian. One side comes from loops and triangles, the
    // other from the boundary matrices.
    [Theory]
    [MemberData(nameof(IntegerHomology))]
    public void Abelianization_IsTheFirstHomologyGroup(FiniteSimplicialComplex complex, AbelianInvariants[] groups)
    {
        ArgumentNullException.ThrowIfNull(groups);

        Assert.Equal(groups, SimplicialHomology.IntegerGroups(complex));
        Assert.Equal(groups[1], EdgePathGroup.Of(complex, 0).Abelianization());
        Assert.Equal(groups[1], EdgePathGroup.Of(complex, 2).Abelianization());
    }

    // With the residues modulo a prime as coefficients there is one more dimension in degree d for each part of the integer
    // groups in degrees d and d - 1 whose order the prime divides.
    [Theory]
    [MemberData(nameof(IntegerHomology))]
    public void IntegerGroups_GiveTheHomologyModuloAPrime(FiniteSimplicialComplex complex, AbelianInvariants[] groups)
    {
        ArgumentNullException.ThrowIfNull(groups);
        int[] Expected(int prime) => [.. groups.Select((group, degree) => group.Rank + group.Torsion.Count(order => order % prime == 0)
            + (degree == 0 ? 0 : groups[degree - 1].Torsion.Count(order => order % prime == 0)))];

        Assert.Equal(Expected(2), SimplicialHomology.BettiNumbers<ModuloTwo>(complex));
        Assert.Equal(Expected(3), SimplicialHomology.BettiNumbers<ModuloThree>(complex));
    }

    [Fact]
    public void Of_ASimplyConnectedOrProjectiveSurface_IsFinite()
    {
        Assert.Equal(1, EdgePathGroup.Of(Sphere, 0).Order(100));
        Assert.Equal(2, EdgePathGroup.Of(ProjectivePlane, 0).Order(100));
        Assert.Null(EdgePathGroup.Of(Torus, 0).Order(500));
        Assert.Equal(new AbelianInvariants(0, []), EdgePathGroup.Of(FiniteSimplicialComplex.FromMaximalFaces([[0, 1, 2, 3, 4]]), 3).Abelianization());
    }

    // A graph has a free group, with a generator for each edge that a tree does not need.
    [Fact]
    public void Of_AGraph_IsFreeOfTheRankThatEulersFormulaGives()
    {
        var graph = FiniteSimplicialComplex.FromMaximalFaces([[0, 1], [1, 2], [0, 2], [2, 3], [3, 4], [2, 4], [1, 4], [5, 6]]);
        var group = EdgePathGroup.Of(graph, 0);

        Assert.Empty(group.Relators);
        Assert.Equal(HomotopyGroups.FirstHomotopyRank(vertices: 5, edges: 7, components: 1), group.GeneratorCount);
        Assert.Equal(0, EdgePathGroup.Of(graph, 5).GeneratorCount);
        Assert.Throws<ArgumentException>(() => EdgePathGroup.Of(graph, 9));
    }

    private static int Turned(int x, int y) => y < 4 ? (y * 4) + (x % 4) : ((8 - x) % 4);
}
