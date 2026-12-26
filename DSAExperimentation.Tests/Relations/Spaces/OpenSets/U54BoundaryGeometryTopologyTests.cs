using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Relations.Spaces.Manifolds;
using DSAExperimentation.Relations.Spaces.OpenSets;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Tests.Relations.Spaces.OpenSets;

// U54: sheaves, locales, Finsler and conformal geometry, synthetic differential geometry and tropical
// geometry. The tests hold each witness to its law suite and also feed deliberately broken witnesses
// so mutation of the law code is killed.
public sealed class U54BoundaryGeometryTopologyTests
{
    [Fact]
    public void Sheaf_GluesUniqueSectionsOnTheSmallCovering()
    {
        var sheaf = new FiniteBitSheaf();

        for (var open = 0; open <= 3; open++)
        {
            Assert.True(SheafAndLocaleLaws.HasUniqueGluing(sheaf, open));
        }

        Assert.False(SheafAndLocaleLaws.HasUniqueGluing(new BrokenGluingSheaf(), 3));
    }

    [Fact]
    public void Locale_FrameDistributesAndPointsAreCompletelyPrimeFilters()
    {
        int[] samples = Enumerable.Range(0, 8).ToArray();

        Assert.True(FrameLaws.SatisfiesFrameLaws<PowerSetFrame, int>(samples));

        for (var point = 0; point < 3; point++)
        {
            var bit = 1 << point;
            Assert.True(SheafAndLocaleLaws.IsFramePoint<PowerSetFrame, int>(value => (value & bit) != 0, samples));
        }

        Assert.False(SheafAndLocaleLaws.IsFramePoint<PowerSetFrame, int>(value => value != 0, samples));
        Assert.False(FrameLaws.SatisfiesFrameLaws<BrokenDistributiveFrame, int>([0, 1, 2, 3, 4]));
    }

    [Fact]
    public void Finsler_RiemannianAndRandersNormsSatisfyTriangleAndHomogeneity()
    {
        var points = new[] { 0.5, 0.25 };
        double[][] directions =
        [
            [1.0, 0.0],
            [0.0, 1.0],
            [1.0, 1.0],
            [-1.0, 2.0],
        ];
        double[] scales = [0.0, 0.5, 2.0, 3.0];
        var riemannian = new RiemannianFinslerMetric(new FlatMetric(2));
        var randers = new RandersFinslerMetric();

        Assert.True(FinslerNormLaws.SatisfiesNormLaws(riemannian, points, directions, scales));
        Assert.True(FinslerNormLaws.SatisfiesNormLaws(randers, points, directions, scales));
        Assert.NotEqual(randers.Norm(points, [1.0, 0.0]), randers.Norm(points, [-1.0, 0.0]));
        Assert.False(FinslerNormLaws.SatisfiesTriangleInequality(new NonTriangleNorm(), points, directions));
    }

    [Fact]
    public void ConformalMetrics_PreserveAnglesAndRejectAnisotropicScaling()
    {
        var euclidean = new FlatMetric(2);
        var scaled = new ConformalScaledMetric(
            euclidean, new SmoothFormula(SmoothFormula.Constant(2).Expression + SmoothFormula.Variable(0).Expression));
        var point = new[] { 0.5, 0.25 };
        double[] left = [1.0, 0.0];
        double[] right = [1.0, 1.0];

        Assert.True(ConformalEquivalence.IsConformal(euclidean, scaled, point));
        Assert.Equal(
            ConformalEquivalence.Angle(euclidean, point, left, right),
            ConformalEquivalence.Angle(scaled, point, left, right),
            9);
        Assert.False(ConformalEquivalence.IsConformal(euclidean, new AnisotropicMetric(), point));
    }

    [Fact]
    public void SyntheticDifferential_InfinitesimalSquaresToZeroAndComputesDerivative()
    {
        Assert.True(NilpotentInfinitesimal.SatisfiesNilpotentAxiom);
        Assert.True(NilpotentInfinitesimal.IsNilpotent(DualNumber<RealNumber>.Epsilon));
        Assert.False(NilpotentInfinitesimal.IsNilpotent(DualNumber<RealNumber>.One));

        var evaluated = NilpotentInfinitesimal.Evaluate(value => value * value, 3.0);
        Assert.Equal(9.0, evaluated.Real.Value);
        Assert.Equal(6.0, evaluated.Infinitesimal.Value);
        Assert.Equal(6.0, NilpotentInfinitesimal.Derivative(value => value * value, 3.0));
    }

    [Fact]
    public void Tropical_EvaluatesPolynomialAndTropicalLineIsAMetricGraph()
    {
        var value = TropicalPolynomial.EvaluatePolynomial<MinPlus<long>, long>([3L, 2L, 1L], 4L);
        Assert.Equal(3L, value);

        var line = TropicalCurve.TropicalLine(2.0);
        Assert.Equal(4, line.VertexCount);
        Assert.Equal(4.0, line.ShortestDistance(1, 2), 9);
        Assert.Equal(2.0, line.ShortestDistance(0, 1), 9);
        Assert.True(line.SatisfiesMetricAxioms());
    }

    private sealed class BrokenGluingSheaf : ISheaf<int, int>
    {
        private readonly FiniteBitSheaf _inner = new();

        public IReadOnlyList<int> Sections(int open) => open == 3 ? [0, 1, 2] : _inner.Sections(open);

        public int Restrict(int from, int to, int section) => _inner.Restrict(from, to, section);

        public IReadOnlyList<int> Cover(int open) => _inner.Cover(open);

        public int Overlap(int left, int right) => _inner.Overlap(left, right);
    }

    private readonly struct BrokenDistributiveFrame : IFrame<int>
    {
        public static int Top => 1;

        public static int Bottom => 0;

        public static int Meet(int left, int right)
        {
            if (left == right)
            {
                return left;
            }

            if (left == 1)
            {
                return right;
            }

            if (right == 1)
            {
                return left;
            }

            return 0;
        }

        public static int Join(int left, int right)
        {
            if (left == right)
            {
                return left;
            }

            if (left == 0)
            {
                return right;
            }

            if (right == 0)
            {
                return left;
            }

            return 1;
        }

        public static int JoinAll(IReadOnlyList<int> elements)
        {
            var result = 0;

            foreach (var element in elements)
            {
                result = Join(result, element);
            }

            return result;
        }
    }

    private readonly struct NonTriangleNorm : IFinslerMetric
    {
        public double Norm(double[] point, double[] direction) =>
            Math.Pow(Math.Abs(direction[0]) + Math.Abs(direction[1]), 2.0);
    }

    private readonly struct AnisotropicMetric : IRiemannianMetric
    {
        public int Dimension => 2;

        public TNumber Component<TNumber>(int first, int second, ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => first == second ? first == 0 ? 1.0 : 2.0 : 0.0;
    }

    // A frame whose join of a family is always the bottom keeps the distributive law, 0 = 0, but joins nothing.
    [Fact]
    public void Frame_JoinOfAFamilyIsTheJoinOfItsMembers()
    {
        Assert.False(FrameLaws.SatisfiesFrameLaws<ForgetfulFrame, int>([.. Enumerable.Range(0, 8)]));
    }

    // The empty family covers the empty open, and its only matching family is the empty one, so it has exactly one section.
    [Fact]
    public void Sheaf_HasOneSectionOverTheEmptyOpen()
    {
        Assert.True(SheafAndLocaleLaws.HasUniqueGluing(new EmptyCoverSheaf([0]), 0));
        Assert.False(SheafAndLocaleLaws.HasUniqueGluing(new EmptyCoverSheaf([0, 1]), 0));
        Assert.False(SheafAndLocaleLaws.HasUniqueGluing(new EmptyCoverSheaf([]), 0));
    }

    [Fact]
    public void Finsler_RefusesANormThatIsZeroInSomeDirection()
    {
        Assert.False(FinslerNormLaws.IsPositivelyHomogeneous(new FirstCoordinateNorm(), [0.0, 0.0], [[0.0, 1.0]], [2.0]));
        Assert.True(FinslerNormLaws.IsPositivelyHomogeneous(new FirstCoordinateNorm(), [0.0, 0.0], [[1.0, 1.0], [0.0, 0.0]], [2.0]));
    }

    [Fact]
    public void TropicalCurve_IsAMetricSpaceOnlyWhenConnectedWithEdgesOfPositiveLength()
    {
        Assert.False(new TropicalCurve.MetricGraph(2, []).SatisfiesMetricAxioms());
        Assert.ThrowsAny<ArgumentException>(() => new TropicalCurve.MetricGraph(2, [new TropicalCurve.MetricEdge(0, 1, 0.0)]));
        Assert.ThrowsAny<ArgumentException>(() => new TropicalCurve.MetricGraph(2, [new TropicalCurve.MetricEdge(0, 1, double.NaN)]));
        Assert.True(TropicalCurve.TropicalLine(1e9).SatisfiesMetricAxioms());
    }

    private readonly struct ForgetfulFrame : IFrame<int>
    {
        public static int Top => PowerSetFrame.Top;

        public static int Bottom => PowerSetFrame.Bottom;

        public static int Meet(int left, int right) => PowerSetFrame.Meet(left, right);

        public static int Join(int left, int right) => PowerSetFrame.Join(left, right);

        public static int JoinAll(IReadOnlyList<int> elements) => PowerSetFrame.Bottom;
    }

    private sealed class EmptyCoverSheaf(IReadOnlyList<int> sections) : ISheaf<int, int>
    {
        public IReadOnlyList<int> Sections(int open) => sections;

        public int Restrict(int from, int to, int section) => section;

        public IReadOnlyList<int> Cover(int open) => [];

        public int Overlap(int left, int right) => 0;
    }

    private readonly struct FirstCoordinateNorm : IFinslerMetric
    {
        public double Norm(double[] point, double[] direction) => Math.Abs(direction[0]);
    }
}
