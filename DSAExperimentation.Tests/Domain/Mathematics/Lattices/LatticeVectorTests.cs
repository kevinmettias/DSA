using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Domain.Mathematics.Lattices;

// Z^n's group laws on examples: a vector plus its negation is zero, addition goes coordinate by
// coordinate, equal coordinates make equal vectors with equal hashes, and vectors of two dimensions do
// not add.
public sealed partial class LatticeVectorTests
{
    [Fact]
    public void Addition_AVectorAndItsNegation_IsZero()
    {
        var vector = new LatticeVector(1, -2, 3);

        Assert.Equal(LatticeVector.Zero(3), vector + -vector);
    }

    [Fact]
    public void Addition_GoesCoordinateByCoordinate() =>
        Assert.Equal(new LatticeVector(4, 0, -1, 7), new LatticeVector(1, 2, 3, 4) + new LatticeVector(3, -2, -4, 3));

    [Fact]
    public void Equality_EqualCoordinates_AreEqualVectorsWithEqualHashes()
    {
        var one = new LatticeVector(2, 5);
        var other = new LatticeVector(2, 5);

        Assert.True(one == other);
        Assert.Equal(one.GetHashCode(), other.GetHashCode());
        Assert.NotEqual(new LatticeVector(5, 2), one);
    }

    [Fact]
    public void Addition_TwoDimensions_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new LatticeVector(1, 2) + new LatticeVector(1, 2, 3));

    [Fact]
    public void Constructor_NoCoordinates_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new LatticeVector([]));
}
