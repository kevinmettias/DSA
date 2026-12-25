using DSAExperimentation.Domain.Science.Physics.Spacetimes;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;
using static DSAExperimentation.Domain.Science.Quantities.Units;

namespace DSAExperimentation.Tests.Domain.Science.Physics.Spacetimes;

public sealed class SchwarzschildGeometryTests
{
    // The Earth would have to be pressed into a marble of 9 mm radius, and the Sun into a ball of 3 km.
    [Theory]
    [InlineData(5.972e24, 8.870e-3)]
    [InlineData(1.98847e30, 2.953e3)]
    public void SchwarzschildRadius_OfAMass_IsKnown(double kilograms, double metres)
    {
        var radius = SchwarzschildGeometry.SchwarzschildRadius(MeasuredConstants.Gravitation.Quantity * (kilograms * Kilogram));

        Assert.InRange(radius / (metres * Metre), 0.9998, 1.0002);
    }

    [Fact]
    public void Clock_AtTwiceTheRadius_RunsSlowerAndItsLightIsStretched()
    {
        Assert.Equal(Math.Sqrt(0.5), SchwarzschildGeometry.GravitationalTimeDilationFactor(2.0 * Metre, Metre), 12);
        Assert.Equal(Math.Sqrt(2.0), SchwarzschildGeometry.GravitationalRedshift(2.0 * Metre, Metre), 12);
    }

    [Fact]
    public void Clock_AtTheRadius_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SchwarzschildGeometry.GravitationalTimeDilationFactor(Metre, Metre));
}
