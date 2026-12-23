using DSAExperimentation.Domain.Mathematics.Algebra.Representations;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class HolevoBoundTests
{
[Fact]
    public void HolevoBound_IsOneBitForOrthogonalMixAndZeroForIdentical()
    {
        Complex[][] zero = DensityMatrixOperations.PureZero;
        Complex[][] one =
        [
            [Complex.Zero, Complex.Zero],
            [Complex.Zero, Complex.One],
        ];

        Assert.Equal(1.0, HolevoBound.Of([0.5, 0.5], [zero, one]), 12);
        Assert.Equal(0.0, HolevoBound.Of([0.5, 0.5], [zero, zero]), 12);
    }
}
