using DSAExperimentation.Domain.Science.Physics.GaugeFields;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Tests.Domain.Science.Physics.GaugeFields;

// F=dA equals B for the uniform magnetic connection and is gauge invariant.
public sealed class U1FieldStrengthTests
{
    [Fact]
    public void U1FieldStrength_FieldTensorIsGaugeInvariant()
    {
        var connection = U1FieldStrength.UniformMagnetic(1.5);
        var shifted = connection.GaugeShift(default(Phase));

        Assert.Equal(1.5, U1FieldStrength.FieldTensor(connection, 0.3, 0.7));
        Assert.Equal(1.5, U1FieldStrength.FieldTensor(shifted, 0.3, 0.7), 14);
        Assert.Equal(-0.525 + (0.7 * Math.Cos(0.21)) + Math.Exp(0.3), shifted.Component(0).ValueAt(0.3, 0.7), 14);
        Assert.Equal(0.225 + (0.3 * Math.Cos(0.21)), shifted.Component(1).ValueAt(0.3, 0.7), 14);
        Assert.Throws<ArgumentOutOfRangeException>(() => connection.Component(2));
    }

    // sin(xy) + e^x.
    private readonly struct Phase : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => TNumber.Sin(point[0] * point[1]) + TNumber.Exp(point[0]);
    }
}
