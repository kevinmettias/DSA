using DSAExperimentation.Operations.Modules;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Products.Sequences;
using DSAExperimentation.Relations.Spaces;
using DSAExperimentation.Relations.Spaces.Complexes;
using DSAExperimentation.Relations.Spaces.Incidences;

namespace DSAExperimentation.Tests.Relations.Spaces.Complexes;

// U53: matroids, incidence geometry and betweenness. The vector matroid reduces to the U1 field and
// vector-space arithmetic, the graphic matroid to the graph framework's cycle structure, the affine and
// projective planes to pure incidence, and betweenness to the U8 order witness. Each law suite is also
// held against a deliberately invalid witness so a mutation of the law itself is killed.
public sealed class U53MatroidGeometryTests
{
    [Fact]
    public void VectorMatroid_RankAgreesWithSpanDimensionAndSatisfiesMatroidLaws()
    {
        long[][] vectors =
        [
            [1, 0, 0],
            [0, 1, 0],
            [1, 1, 0],
            [0, 0, 1],
            [0, 0, 0],
        ];
        var matroid = new VectorMatroid<PrimeField<Field3>>(vectors);

        Assert.Equal(3, matroid.Rank([0, 1, 2, 3, 4]));
        Assert.Equal(2, matroid.Rank([0, 1, 2]));
        Assert.Equal(1, matroid.Rank([0, 4]));
        Assert.True(matroid.IsIndependent([0, 1, 3]));
        Assert.False(matroid.IsIndependent([0, 1, 2]));
        Assert.False(matroid.IsIndependent([4]));
        Assert.True(MatroidLaws.SatisfiesAll(matroid));
        Assert.True(MatroidLaws.IsRankSubmodular(matroid));

        // The coordinate witness is a U1 vector space over the same field.
        Assert.True(typeof(IVectorSpace<long[], long>).IsAssignableFrom(typeof(CoordinateVectorSpace<PrimeField<Field3>>)));
        Assert.Equal(new long[] { 2, 2, 0 }, CoordinateVectorSpace<PrimeField<Field3>>.Combine([1, 1, 0], [1, 1, 0]));
        Assert.Equal(new long[] { 2, 0, 0 }, CoordinateVectorSpace<PrimeField<Field3>>.Scale([1, 0, 0], 2));
    }

    [Fact]
    public void VectorMatroid_ExchangeBrokenWitnessIsRejected()
    {
        var invalid = new BrokenExchangeMatroid();

        Assert.True(MatroidLaws.IsHereditary(invalid));
        Assert.False(MatroidLaws.SatisfiesExchange(invalid));
        Assert.False(MatroidLaws.SatisfiesAll(invalid));
    }

    [Fact]
    public void GraphicMatroid_RankAgreesWithSpanningForestAndSatisfiesMatroidLaws()
    {
        int[] vertices = [0, 1, 2, 3];
        GraphEdge<int>[] edges =
        [
            new(0, 1),
            new(1, 2),
            new(2, 3),
            new(3, 0),
            new(0, 2),
            new(0, 1),
            new(2, 2),
        ];
        var matroid = new GraphicMatroid<int>(vertices, edges);

        Assert.Equal(3, matroid.Rank([0, 1, 2, 3, 4]));
        Assert.Equal(2, matroid.Rank([0, 1, 5]));
        Assert.True(matroid.IsIndependent([0, 1, 2]));
        Assert.False(matroid.IsIndependent([0, 1, 2, 3]));
        Assert.False(matroid.IsIndependent([0, 5]));
        Assert.False(matroid.IsIndependent([6]));
        Assert.True(MatroidLaws.SatisfiesAll(matroid));
        Assert.True(MatroidLaws.IsRankSubmodular(matroid));
    }

    [Fact]
    public void FiniteProjectivePlane_SatisfiesIncidenceLaws()
    {
        Assert.True(IncidenceGeometryLaws.SatisfiesProjectivePlane(new FanoProjectivePlane()));
        Assert.True(IncidenceGeometryLaws.SatisfiesProjectivePlane(SpreadProjectivePlane.DesarguesianOrder9()));
        Assert.True(IncidenceGeometryLaws.SatisfiesProjectivePlane(SpreadProjectivePlane.HallOrder9()));
        Assert.Equal(91, SpreadProjectivePlane.HallOrder9().Points.Count);
        Assert.Equal(91, SpreadProjectivePlane.HallOrder9().Lines.Count);
    }

    [Fact]
    public void FiniteProjectivePlane_BrokenLineAxiomIsRejected()
    {
        var broken = new BrokenFanoPlane();

        Assert.False(IncidenceGeometryLaws.SatisfiesProjectivePlane(broken));
    }

    [Fact]
    public void FiniteAffinePlane_SatisfiesAffineLaws()
    {
        Assert.True(IncidenceGeometryLaws.SatisfiesAffinePlane(new AffinePlaneOrder3()));
    }

    [Fact]
    public void Betweenness_SatisfiesTarskiOrderAxioms()
    {
        int[] samples = [-2, -1, 0, 1, 2, 3];

        Assert.True(BetweennessLaws.SatisfiesTarski<int, OrderBetweenness<NaturalIntegerOrder, int>>(samples));
        Assert.True(OrderBetweenness<NaturalIntegerOrder, int>.Between(0, 1, 2));
        Assert.False(OrderBetweenness<NaturalIntegerOrder, int>.Between(0, 2, 1));
    }

    [Fact]
    public void Betweenness_BrokenTransitivityIsRejected()
    {
        int[] samples = [0, 1, 2, 3];

        Assert.True(BetweennessLaws.IsSymmetric<int, BrokenTransitivityBetweenness>(samples));
        Assert.False(BetweennessLaws.IsTransitive<int, BrokenTransitivityBetweenness>(samples));
    }

    [Fact]
    public void OrientedMatroid_ChirotopeIsAlternatingAndSatisfiesPlucker()
    {
        double[][] vectors =
        [
            [1, 0, 0],
            [0, 1, 0],
            [0, 0, 1],
            [1, 1, 0],
            [1, 0, 1],
        ];
        var oriented = new OrientedMatroid(vectors);

        Assert.True(oriented.IsAlternating());
        Assert.True(oriented.SatisfiesGrassmannPlucker());
        Assert.Equal(1, oriented.Chirotope(0, 1, 2));
        Assert.Equal(-1, oriented.Chirotope(1, 0, 2));
        Assert.Equal(0, oriented.Chirotope(0, 1, 3));

        var reoriented = oriented.Reorient(0);
        Assert.Equal(-1, reoriented.Chirotope(0, 1, 2));
        Assert.Equal(1, reoriented.Chirotope(1, 2, 3));
        Assert.True(reoriented.SatisfiesGrassmannPlucker());
    }

    private readonly struct Field3 : IPrimeModulus
    {
        public static long Value => 3;
    }

    private sealed class BrokenExchangeMatroid : IMatroid<int>
    {
        public IReadOnlyList<int> GroundSet { get; } = [0, 1, 2];

        public bool IsIndependent(IReadOnlyList<int> elements)
        {
            if (elements.Count == 1)
            {
                return true;
            }

            if (elements.Count == 0)
            {
                return true;
            }

            if (elements.Count == 2)
            {
                return elements.Contains(0) && elements.Contains(1);
            }

            return false;
        }

        public int Rank(IReadOnlyList<int> elements)
        {
            var best = 0;

            foreach (var subset in Subsequences.Of(GroundSet))
            {
                if (subset.All(elements.Contains) && IsIndependent(subset))
                {
                    best = Math.Max(best, subset.Count);
                }
            }

            return best;
        }
    }

    private sealed class BrokenFanoPlane : IProjectiveSpace<int, int>
    {
        private readonly FanoProjectivePlane _inner = new();

        public IReadOnlyList<int> Points => _inner.Points;

        public IReadOnlyList<int> Lines => _inner.Lines;

        public bool IsIncident(int point, int line) => line != 0 && _inner.IsIncident(point, line);
    }

    private readonly struct BrokenTransitivityBetweenness : IBetweenness<int>
    {
        public static bool Between(int first, int middle, int last)
        {
            if (middle == 1 && ((first == 0 && last == 3) || (first == 3 && last == 0)))
            {
                return false;
            }

            return OrderBetweenness<NaturalIntegerOrder, int>.Between(first, middle, last);
        }
    }

    // Five vectors in general position: each relation has two terms of one sign and one of the other, and their sum is not 0.
    [Fact]
    public void OrientedMatroid_InGeneralPositionSatisfiesPluckerInSigns()
    {
        double[][] vectors = [.. Enumerable.Range(0, 5).Select(point => new[] { 1.0, point, point * point })];
        var oriented = new OrientedMatroid(vectors);

        Assert.True(oriented.SatisfiesGrassmannPlucker());
        Assert.True(oriented.Reorient(2).SatisfiesGrassmannPlucker());
    }

    [Theory]
    [InlineData(5e-4)]
    [InlineData(1e-60)]
    [InlineData(1e60)]
    public void OrientedMatroid_DoesNotDependOnTheLengthOfItsVectors(double length)
    {
        double[][] vectors = [[length, 0.0, 0.0], [0.0, length, 0.0], [0.0, 0.0, length], [length, length, 0.0]];
        var oriented = new OrientedMatroid(vectors);

        Assert.Equal(1, oriented.Chirotope(0, 1, 2));
        Assert.Equal(-1, oriented.Chirotope(1, 0, 2));
        Assert.Equal(0, oriented.Chirotope(0, 1, 3));
    }

    // The plane over the field of two elements: four points, and each of the six pairs is a line.
    [Fact]
    public void SmallestAffinePlane_SatisfiesAffineLaws()
    {
        Assert.True(IncidenceGeometryLaws.SatisfiesAffinePlane(new PairsAsLines(4)));
        Assert.False(IncidenceGeometryLaws.SatisfiesAffinePlane(new PairsAsLines(5)));
    }

    private sealed class PairsAsLines(int points) : IAffinePlane<int, (int First, int Second)>
    {
        public IReadOnlyList<int> Points { get; } = [.. Enumerable.Range(0, points)];

        public IReadOnlyList<(int First, int Second)> Lines { get; } =
            [.. from first in Enumerable.Range(0, points) from second in Enumerable.Range(first + 1, points - first - 1) select (first, second)];

        public bool IsIncident(int point, (int First, int Second) line) => point == line.First || point == line.Second;
    }

    // Turning only the triple 0, 2, 4 of five points in convex position leaves three products of one sign, which cannot
    // add up to 0. Turning 0, 1, 2 moves a corner over the line of its neighbors, which five other points could do.
    [Fact]
    public void OrientedMatroid_SignsOfNoVectorsAreRefused()
    {
        double[][] vectors = [.. Enumerable.Range(0, 5).Select(point => new[] { 1.0, point, point * point })];
        var oriented = new OrientedMatroid(vectors);
        int Turned(int[] triple, int first, int second, int third) =>
            oriented.Chirotope(first, second, third) * (triple.Contains(first) && triple.Contains(second) && triple.Contains(third) ? -1 : 1);

        Assert.True(OrientedMatroid.IsAlternating(5, (first, second, third) => Turned([0, 2, 4], first, second, third)));
        Assert.False(OrientedMatroid.SatisfiesGrassmannPlucker(5, (first, second, third) => Turned([0, 2, 4], first, second, third)));
        Assert.True(OrientedMatroid.SatisfiesGrassmannPlucker(5, (first, second, third) => Turned([0, 1, 2], first, second, third)));
        Assert.False(OrientedMatroid.IsAlternating(3, (_, _, _) => 1));
    }
}
