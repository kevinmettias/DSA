using DSAExperimentation.Domain.Mathematics.Algebra.Modules;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Modules;

// The SI dimension vectors as an integer module: the additive group, the integer scalar action as
// exponent scaling, and the known derived dimensions of velocity and force.
public sealed class DimensionVectorTests
{
    private static readonly DimensionVector[] Samples =
    [
        DimensionVector.Identity,
        DimensionVector.LengthUnit,
        DimensionVector.TimeUnit,
        new(1, -2, 3, 0, 0, 0, 0),
        new(0, 1, -1, 1, 0, 0, 0),
    ];

    private static readonly long[] Scalars = [-2, -1, 0, 1, 2, 3];

    [Fact]
    public void DimensionVectors_HoldTheModuleLaws()
    {
        foreach (var value in Samples)
        {
            Assert.Equal(value, DimensionVector.Combine(value, DimensionVector.Identity));
            Assert.Equal(DimensionVector.Identity, DimensionVector.Combine(value, DimensionVector.Invert(value)));
            Assert.Equal(value, DimensionVector.Scale(value, 1));
            Assert.Equal(DimensionVector.Identity, DimensionVector.Scale(value, 0));

            foreach (var other in Samples)
            {
                Assert.Equal(
                    DimensionVector.Combine(value, other),
                    DimensionVector.Combine(other, value));

                foreach (var scalar in Scalars)
                {
                    Assert.Equal(
                        DimensionVector.Scale(DimensionVector.Combine(value, other), scalar),
                        DimensionVector.Combine(DimensionVector.Scale(value, scalar), DimensionVector.Scale(other, scalar)));
                }

                foreach (var firstScalar in Scalars)
                {
                    foreach (var secondScalar in Scalars)
                    {
                        Assert.Equal(
                            DimensionVector.Scale(value, firstScalar + secondScalar),
                            DimensionVector.Combine(
                                DimensionVector.Scale(value, firstScalar),
                                DimensionVector.Scale(value, secondScalar)));
                        Assert.Equal(
                            DimensionVector.Scale(DimensionVector.Scale(value, firstScalar), secondScalar),
                            DimensionVector.Scale(value, firstScalar * secondScalar));
                    }
                }
            }
        }
    }

    [Fact]
    public void DerivedDimensions_HaveTheirKnownExponents()
    {
        Assert.Equal(new DimensionVector(1, 0, -1, 0, 0, 0, 0), DimensionVector.Velocity);
        Assert.Equal(new DimensionVector(1, 1, -2, 0, 0, 0, 0), DimensionVector.Force);
        Assert.Equal(DimensionVector.Identity, DimensionVector.Velocity * DimensionVector.TimeUnit / DimensionVector.LengthUnit);
        Assert.Equal(DimensionVector.Identity, DimensionVector.LengthUnit / DimensionVector.LengthUnit);
    }
}
