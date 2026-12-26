using System.Numerics;
using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Relations.Spaces.Curves;
using DSAExperimentation.Tests.Relations.Spaces.Fixtures;
using Laurent = DSAExperimentation.Operations.Modules.Free.GroupAlgebra<int, System.Numerics.BigInteger,
    DSAExperimentation.Operations.Monoids.Groups.Addition<int>,
    DSAExperimentation.Operations.Semirings.Rings.CheckedInteger<System.Numerics.BigInteger>>;
using LaurentTerms = DSAExperimentation.Operations.Modules.Free.FreeModule<int, System.Numerics.BigInteger,
    DSAExperimentation.Operations.Semirings.Rings.CheckedInteger<System.Numerics.BigInteger>>;

namespace DSAExperimentation.Tests.Relations.Spaces.Curves;

public sealed class JonesPolynomialTests
{
    // The skein relation V(+)/t − t·V(−) = (√t − 1/√t)·V(0), for links that are equal but for one crossing, which has sign 1,
    // has sign −1 or is left out. Jones proved that it and the value 1 for the unknot leave no choice for any other link.
    [Fact]
    public void ThreeLinksThatDifferAtOneCrossing_KeepTheSkeinRelation() =>
        Assert.All(Enumerable.Range(0, 60), seed =>
        {
            var random = new Random(seed);
            var strands = random.Next(2, 5);
            var (before, after) = (Word(random, strands), Word(random, strands));
            var crossing = random.Next(1, strands);

            var positive = Braid(strands, [.. before, crossing, .. after]);
            var negative = Braid(strands, [.. before, -crossing, .. after]);
            var without = Braid(strands, [.. before, .. after]);

            Assert.Equal(
                Times(LaurentTerms.Sum((1, 1), (-1, -1)), without),
                Laurent.Combine(Times(LaurentTerms.Sum((1, -2)), positive), Times(LaurentTerms.Sum((-1, 2)), negative)));
        });

    // The closed curve climbs from its first corner to its last and goes straight back, so it has one top and one bottom,
    // and all such curves are the unknot, however tangled the drawing is.
    [Fact]
    public void ACurveWithOneTop_IsTheUnknot() =>
        Assert.All(Enumerable.Range(0, 25), seed =>
        {
            var random = new Random(seed);
            var corners = Enumerable.Range(0, 9).Select(height => (random.Next(100), random.Next(100), 10 * height)).ToArray();

            Assert.Equal(Laurent.One, JonesPolynomial.Of(new SpaceCurves([.. corners, corners[0]])));
        });

    // Jones's formula for the right-handed torus knot: (1 − t²)·V = t^((p−1)(q−1)/2)·(1 − t^(p+1) − t^(q+1) + t^(p+q)).
    [Theory]
    [InlineData(2, 3)]
    [InlineData(3, 2)]
    [InlineData(2, 5)]
    [InlineData(2, 7)]
    [InlineData(3, 4)]
    [InlineData(3, 5)]
    [InlineData(1, 4)]
    public void ATorusKnot_HasTheValueOfTheFormula(int p, int q)
    {
        var knot = new SpaceCurves(SpacePolygons.TorusKnot(p, q));
        var least = (p - 1) * (q - 1);

        Assert.Equal(
            LaurentTerms.Sum((1, least), (-1, least + (2 * p) + 2), (-1, least + (2 * q) + 2), (1, least + (2 * (p + q)))),
            Times(LaurentTerms.Sum((1, 0), (-1, 4)), JonesPolynomial.Of(knot)));
        Assert.Equal(p > 1, JonesPolynomial.ShowsChirality(knot, areDirected: false));
    }

    // The braid that lets three strands turn by a third of a turn, twenty times over, closes to the torus knot (3, 20). Its 40
    // crossings can be opened in 2⁴⁰ ways, but no more than a few pairings of loose ends occur on the way.
    [Fact]
    public void ALongNarrowDrawing_IsNoHarder() =>
        Assert.Equal(
            InT((1, 19), (-1, 23), (-1, 40), (1, 42)),
            Times(InT((1, 0), (-1, 2)), Braid(3, [.. Enumerable.Repeat(new[] { 1, 2 }, 20).SelectMany(turn => turn)])));

    // From the table of knots: the trefoil is chiral, the figure eight is its own mirror image, and 9₄₂ is chiral although its
    // polynomial is that of its mirror image. The Borromean rings are not linked in pairs.
    [Fact]
    public void KnotsOfTheTable_HaveTheirPolynomials()
    {
        Assert.Equal(InT((1, 1), (1, 3), (-1, 4)), Braid(2, 1, 1, 1));
        Assert.Equal(InT((1, -2), (-1, -1), (1, 0), (-1, 1), (1, 2)), Braid(3, 1, -2, 1, -2));
        Assert.Equal(InT((1, -3), (-1, -2), (1, -1), (-1, 0), (1, 1), (-1, 2), (1, 3)), Braid(4, 1, 1, 1, -2, -1, -1, 3, -2, 3));
        Assert.Equal(InT((-1, -3), (3, -2), (-2, -1), (4, 0), (-2, 1), (3, 2), (-1, 3)), Braid(3, 1, -2, 1, -2, 1, -2));

        Assert.True(JonesPolynomial.ShowsChirality(Closed(2, 1, 1, 1), areDirected: true));
        Assert.False(JonesPolynomial.ShowsChirality(Closed(3, 1, -2, 1, -2), areDirected: true));
        Assert.False(JonesPolynomial.ShowsChirality(Closed(4, 1, 1, 1, -2, -1, -1, 3, -2, 3), areDirected: true));
    }

    // Two rings linked once are the link S(2, 1) of Schubert's list and rings linked twice are S(4, 1). S(p, q) is its own
    // mirror image without directions when q² + 1 is divisible by p, so for p = 2 and not for p = 4.
    [Fact]
    public void TwoRings_AreChiralWhenDirectedOrLinkedTwice()
    {
        var (once, twice) = (Closed(2, 1, 1), Closed(2, 1, 1, 1, 1));

        Assert.Equal(LaurentTerms.Sum((-1, 1), (-1, 5)), JonesPolynomial.Of(once));
        Assert.Equal(LaurentTerms.Sum((-1, 3), (-1, 7), (1, 9), (-1, 11)), JonesPolynomial.Of(twice));
        Assert.True(JonesPolynomial.ShowsChirality(once, areDirected: true));
        Assert.False(JonesPolynomial.ShowsChirality(once, areDirected: false));
        Assert.True(JonesPolynomial.ShowsChirality(twice, areDirected: true));
        Assert.True(JonesPolynomial.ShowsChirality(twice, areDirected: false));
    }

    [Fact]
    public void RingsApart_CountOneLoopEach()
    {
        (int, int, int)[] ring = [(0, 0, 0), (4, 0, 0), (0, 4, 0), (0, 0, 0)];
        var rings = new SpaceCurves(ring, [.. ring.Select(point => (point.Item1 + 9, point.Item2, 0))], [.. ring.Select(point => (point.Item1, point.Item2 + 9, 0))]);

        Assert.Equal(LaurentTerms.Sum((1, 2), (2, 0), (1, -2)), JonesPolynomial.Of(rings));

        // A trefoil with a ring beside it.
        Assert.Equal(Times(LaurentTerms.Sum((-1, 1), (-1, -1)), Braid(2, 1, 1, 1)), Braid(3, 1, 1, 1));
    }

    [Fact]
    public void ThePolynomial_BelongsToTheLinkAndNotToTheDrawing() =>
        Assert.All(Enumerable.Range(0, 30), seed =>
        {
            var random = new Random(seed);
            var curves = SpacePolygons.ClosedBraid(3, [.. Word(random, 3), .. Word(random, 3)]);
            var (link, moved) = (new SpaceCurves(curves), new SpaceCurves(SpacePolygons.Moved(curves, random)));
            var polynomial = JonesPolynomial.Of(link);

            Assert.Equal(polynomial, JonesPolynomial.Of(moved));
            Assert.Equal(Laurent.Antipode(polynomial), JonesPolynomial.Of(moved.Mirrored()));

            // Reversing one curve multiplies the polynomial by t^(−3λ), where λ is how often the others are linked with it.
            var signs = link.Crossings.Where(crossing => (crossing.Over.Curve == 0) != (crossing.Under.Curve == 0)).Sum(crossing => crossing.Sign);
            Assert.Equal(Times(LaurentTerms.Sum((1, -3 * signs)), polynomial), JonesPolynomial.Of(moved.Reversed(curve => curve == 0)));
        });

    [Fact]
    public void AnOpenCurve_IsNoLink()
    {
        Assert.Throws<ArgumentException>(() => JonesPolynomial.Of(new SpaceCurves([(0, 0, 0), (1, 0, 0)])));
        Assert.Throws<ArgumentException>(() => JonesPolynomial.Of(new SpaceCurves()));
    }

    private static int[] Word(Random random, int strands) =>
        [.. Enumerable.Range(0, random.Next(6)).Select(_ => random.Next(1, strands) * (random.Next(2) == 0 ? 1 : -1))];

    private static SpaceCurves Closed(int strands, params int[] word) => new(SpacePolygons.ClosedBraid(strands, word));

    private static FormalSum<int, BigInteger> Braid(int strands, params int[] word) => JonesPolynomial.Of(Closed(strands, word));

    private static FormalSum<int, BigInteger> InT(params (int Coefficient, int Exponent)[] terms) =>
        LaurentTerms.Sum(terms.Select(term => ((BigInteger)term.Coefficient, 2 * term.Exponent)));

    private static FormalSum<int, BigInteger> Times(FormalSum<int, BigInteger> left, FormalSum<int, BigInteger> right) => Laurent.Multiply(left, right);
}
