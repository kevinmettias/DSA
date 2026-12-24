using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// S3's three irreducibles, over the elements e, (01), (12), (02), (012), (021).
public sealed partial class RealCharacterTests
{
    private static readonly double[] Trivial = [1, 1, 1, 1, 1, 1];
    private static readonly double[] Sign = [1, -1, -1, -1, 1, 1];
    private static readonly double[] Standard = [2, 0, 0, 0, -1, -1];
    private static readonly int[] SquareOf = [0, 0, 0, 0, 5, 4];

    [Fact]
    public void Pairing_IrreduciblesAreOrthonormal()
    {
        double[][] irreducibles = [Trivial, Sign, Standard];

        Assert.All(irreducibles.Index(), left => Assert.All(irreducibles.Index(), right =>
            Assert.Equal(left.Index == right.Index ? 1 : 0, RealCharacter.Pairing(left.Item, right.Item), 12)));
    }

    // The regular representation holds each irreducible as often as its dimension.
    [Fact]
    public void Pairing_WithTheRegularCharacter_IsTheDimension()
    {
        double[] regular = [6, 0, 0, 0, 0, 0];

        Assert.Equal((1.0, 1.0, 2.0), (RealCharacter.Pairing(regular, Trivial), RealCharacter.Pairing(regular, Sign), RealCharacter.Pairing(regular, Standard)));
    }

    [Fact]
    public void SymmetricSquare_OfEachIrreducible()
    {
        Assert.Equal(Trivial, RealCharacter.SymmetricSquare(Trivial, SquareOf));
        Assert.Equal(Trivial, RealCharacter.SymmetricSquare(Sign, SquareOf));
        Assert.Equal([3, 1, 1, 1, 0, 0], RealCharacter.SymmetricSquare(Standard, SquareOf));
    }

    [Fact]
    public void PairingAndSymmetricSquare_ListsOfDifferentLengthOrNone_Throw()
    {
        Assert.Throws<ArgumentException>(() => RealCharacter.Pairing(Trivial, [1]));
        Assert.Throws<ArgumentException>(() => RealCharacter.Pairing([], []));
        Assert.Throws<ArgumentException>(() => RealCharacter.SymmetricSquare(Trivial, [0]));
        Assert.Throws<ArgumentException>(() => RealCharacter.SymmetricSquare([], []));
    }
}
