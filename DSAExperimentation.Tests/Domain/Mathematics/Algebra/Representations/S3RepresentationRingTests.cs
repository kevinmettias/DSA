using DSAExperimentation.Domain.Mathematics.Algebra.Grothendieck;
using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.KTheory;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Tests.Domain.Mathematics.Algebra.Homology.Fixtures;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// The S_3 representation ring has standard⊗standard = trivial⊕sign⊕standard; tensor product
// preserves dimension; U16's Grothendieck completion embeds representations and factors maps; and
// K_0 Euler characteristic equals the alternating Betti sum on a finite complex.
public sealed class S3RepresentationRingTests
{
    private static readonly S3Representation Trivial = new(1, 0, 0);
    private static readonly S3Representation Sign = new(0, 1, 0);
    private static readonly S3Representation Standard = new(0, 0, 1);

    [Fact]
    public void TensorProducts_MatchKnownDecompositions()
    {
        Assert.Equal(new S3Representation(1, 1, 1), S3RepresentationRing.TensorProduct(Standard, Standard));
        Assert.Equal(Standard, S3RepresentationRing.TensorProduct(Sign, Standard));
        Assert.Equal(Trivial, S3RepresentationRing.TensorProduct(Sign, Sign));
        Assert.Equal(Standard, S3RepresentationRing.TensorProduct(Trivial, Standard));
    }

    [Fact]
    public void TensorProduct_IsDimensionMultiplicative()
    {
        S3Representation[] reps = [Trivial, Sign, Standard, new(2, 1, 3)];

        foreach (var left in reps)
        {
            foreach (var right in reps)
            {
                var product = S3RepresentationRing.TensorProduct(left, right);
                Assert.Equal(left.Dimension * right.Dimension, product.Dimension);
            }
        }
    }

    [Fact]
    public void GrothendieckCompletion_EmbedsAndMapsRepresentations()
    {
        var embedded = GrothendieckGroup<S3RepresentationMonoid, S3Representation>.Embed(Standard);
        var combined = GrothendieckGroup<S3RepresentationMonoid, S3Representation>.Combine(
            embedded,
            GrothendieckGroup<S3RepresentationMonoid, S3Representation>.Embed(Sign));
        var image = GrothendieckGroup<S3RepresentationMonoid, S3Representation>.Map<int, IntegerAdditiveGroup>(
            combined,
            representation => representation.Dimension);

        Assert.Equal(3, image);
        var inverseImage = GrothendieckGroup<S3RepresentationMonoid, S3Representation>.Map<int, IntegerAdditiveGroup>(
            GrothendieckGroup<S3RepresentationMonoid, S3Representation>.Combine(
                embedded,
                GrothendieckGroup<S3RepresentationMonoid, S3Representation>.Invert(embedded)),
            representation => representation.Dimension);
        Assert.Equal(0, inverseImage);
    }

    [Fact]
    public void KTheory_EulerCharacteristicMatchesHomologyAlternatingSum()
    {
        IChainComplex<ModuloTwo> complex = new RankOnlyComplex();
        var chainEuler = KTheory.ChainEulerCharacteristic(complex);

        Assert.Equal(1, chainEuler);
        Assert.Equal(1, KTheory.HomologyEulerCharacteristic([3, 2]));
        Assert.Equal(0, KTheory.HomologyEulerCharacteristic([1, 1]));
        Assert.Equal(-3, KTheory.FredholmIndex(2, 5));
    }

    private readonly struct IntegerAdditiveGroup : IAbelianGroup<int>
    {
        public static int Identity => 0;

        public static int Combine(int left, int right) => left + right;

        public static int Invert(int value) => -value;
    }

    private sealed class RankOnlyComplex : IChainComplex<ModuloTwo>
    {
        public int DegreeCount => 2;

        public int RankAt(int degree) => degree == 0 ? 3 : 2;

        public long[][] BoundaryAt(int degree) =>
            degree == 0 ? [] : new long[3][];
    }

    // (trivial - sign)^2 = trivial - 2 sign + trivial.
    [Fact]
    public void TensorProductFormal_KeepsTheCrossTermsOfASquare()
    {
        var (positive, negative) = S3RepresentationRing.TensorProductFormal((Trivial, Sign), (Trivial, Sign));

        Assert.Equal(2, positive.Trivial - negative.Trivial);
        Assert.Equal(-2, positive.Sign - negative.Sign);
        Assert.Equal(0, positive.Standard - negative.Standard);
    }

    // A character is a ring homomorphism, so each column of the S_3 character table (identity,
    // transposition, 3-cycle) must multiply over formal differences.
    [Theory]
    [InlineData(1, 1, 2)]
    [InlineData(1, -1, 0)]
    [InlineData(1, 1, -1)]
    public void TensorProductFormal_MultipliesEveryCharacter(int trivial, int sign, int standard)
    {
        S3Representation[] parts = [Trivial, Sign, Standard, new(2, 1, 3)];
        var differences = parts.SelectMany(_ => parts, (positive, negative) => (positive, negative)).ToArray();

        int Character((S3Representation Positive, S3Representation Negative) difference) =>
            (trivial * (difference.Positive.Trivial - difference.Negative.Trivial))
            + (sign * (difference.Positive.Sign - difference.Negative.Sign))
            + (standard * (difference.Positive.Standard - difference.Negative.Standard));

        foreach (var left in differences)
        {
            foreach (var right in differences)
            {
                Assert.Equal(
                    Character(left) * Character(right),
                    Character(S3RepresentationRing.TensorProductFormal(left, right)));
            }
        }
    }
}
