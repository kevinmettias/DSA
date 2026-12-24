using DSAExperimentation.Domain.Mathematics.Algebra.Grothendieck;
using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Grothendieck;

// The Grothendieck completion laws: formal differences form an abelian group, the universal map
// factors a monoid homomorphism to an abelian group, and Euler characteristic is the alternating rank
// sum of the chain complex.
public sealed class GrothendieckGroupLawTests
{
    private static readonly (int Positive, int Negative)[] Sample =
    [
        (0, 0),
        (1, 0),
        (0, 2),
        (3, 1),
    ];

    [Fact]
    public void FormalDifferences_RepresentTheAbelianGroupLaws()
    {
        foreach (var left in Sample)
        {
            Assert.Equal(Image(left), Image(Combine(left, Identity)));
            Assert.Equal(0, Image(Combine(left, Invert(left))));

            foreach (var right in Sample)
            {
                Assert.Equal(Image(Combine(left, right)), Image(Combine(right, left)));

                foreach (var third in Sample)
                {
                    Assert.Equal(
                        Image(Combine(Combine(left, right), third)),
                        Image(Combine(left, Combine(right, third))));
                }
            }
        }
    }

    [Fact]
    public void UniversalMap_FactorsTheIdentityMonoidHomomorphism()
    {
        foreach (var value in new[] { 0, 1, 2, 5 })
        {
            Assert.Equal(value, Map(Embed(value), x => x));
        }

        var left = (3, 1);
        var right = (2, 4);
        Assert.Equal(
            Map(Combine(left, right), x => x),
            Addition<int>.Combine(Map(left, x => x), Map(right, x => x)));
        Assert.Equal(0, Addition<int>.Combine(Map(Invert(left), x => x), Map(left, x => x)));
    }

    // A pair stands for its class: a - a is the identity though its pair is not (0, 0).
    [Fact]
    public void AreEquivalent_ComparesDifferencesAndNotPairs()
    {
        foreach (var left in Sample)
        {
            Assert.True(GrothendieckGroup<Addition<int>, int>.AreEquivalent(Identity, Combine(left, Invert(left))));

            foreach (var right in Sample)
            {
                Assert.Equal(
                    left.Positive - left.Negative == right.Positive - right.Negative,
                    GrothendieckGroup<Addition<int>, int>.AreEquivalent(left, right));
            }
        }
    }

    // Under maximum the largest element absorbs every other, so the whole completion is one class.
    [Fact]
    public void AreEquivalent_InAMonoidWithoutCancellation_NeedsASummand()
    {
        Assert.False(GrothendieckGroup<SmallMaximum, int>.AreEquivalent((3, 1), (0, 0)));
        Assert.True(GrothendieckGroup<SmallMaximum, int>.AreEquivalent((3, 1), (0, 0), 9));
    }

    [Fact]
    public void EulerCharacteristic_IsTheAlternatingRankSum()
    {
        Assert.Equal(1, EulerCharacteristic.Of(new TriangleComplex()));
        Assert.Equal(0, EulerCharacteristic.Of(new CycleComplex()));
    }

    private static (int Positive, int Negative) Identity =>
        GrothendieckGroup<Addition<int>, int>.Identity;

    private static (int Positive, int Negative) Embed(int value) =>
        GrothendieckGroup<Addition<int>, int>.Embed(value);

    private static (int Positive, int Negative) Combine((int Positive, int Negative) left, (int Positive, int Negative) right) =>
        GrothendieckGroup<Addition<int>, int>.Combine(left, right);

    private static (int Positive, int Negative) Invert((int Positive, int Negative) value) =>
        GrothendieckGroup<Addition<int>, int>.Invert(value);

    private static int Image((int Positive, int Negative) value) =>
        Map(value, x => x);

    private static int Map((int Positive, int Negative) value, Func<int, int> homomorphism) =>
        GrothendieckGroup<Addition<int>, int>.Map<int, Addition<int>>(value, homomorphism);

    private readonly struct SmallMaximum : ICommutativeMonoid<int>
    {
        public static int Identity => 0;

        public static int Combine(int left, int right) => Math.Max(left, right);
    }

    private readonly struct TriangleComplex : IChainComplex<int>
    {
        public int DegreeCount => 3;

        public int RankAt(int degree) => degree == 2 ? 1 : 3;

        public long[][] BoundaryAt(int degree) => [];
    }

    private readonly struct CycleComplex : IChainComplex<int>
    {
        public int DegreeCount => 2;

        public int RankAt(int degree) => 3;

        public long[][] BoundaryAt(int degree) => [];
    }
}
