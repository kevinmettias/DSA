using System.Numerics;
using DSAExperimentation.Transformations.ComplexFunctions;

namespace DSAExperimentation.Tests.Transformations.ComplexFunctions;

public sealed class WindingNumberTests
{
    [Fact]
    public void AroundCircle_CountsZerosAsOftenAsTheirOrder()
    {
        // (z - 1)² (z - 3) (z + 2i)
        static Complex Polynomial(Complex z) => (z - 1) * (z - 1) * (z - 3) * (z + (2 * Complex.ImaginaryOne));

        Assert.Equal(0, WindingNumber.AroundCircle(Polynomial, 0, 0.5));
        Assert.Equal(2, WindingNumber.AroundCircle(Polynomial, 0, 1.5));
        Assert.Equal(3, WindingNumber.AroundCircle(Polynomial, 0, 2.5));
        Assert.Equal(4, WindingNumber.AroundCircle(Polynomial, 0, 10));
    }

    // The tangent is 0 at 0 and ±π and has poles at ±π/2.
    [Fact]
    public void AroundCircle_TakesPolesAway()
    {
        Assert.Equal(1, WindingNumber.AroundCircle(Complex.Tan, 0, 1));
        Assert.Equal(-1, WindingNumber.AroundCircle(Complex.Tan, 0, 2));
        Assert.Equal(1, WindingNumber.AroundCircle(Complex.Tan, 0, 4));
        Assert.Equal(-1, WindingNumber.AroundCircle(Complex.Tan, Math.PI / 2, 0.01));
    }

    // z³⁰ turns thirty times, and a zero a thousandth from the circle turns the value half round in one small place.
    [Fact]
    public void AroundCircle_LooksCloserWhereTheValueTurnsQuickly()
    {
        Assert.Equal(30, WindingNumber.AroundCircle(z => Complex.Pow(z, 30), 0, 1));
        Assert.Equal(200, WindingNumber.AroundCircle(z => Complex.Pow(z, 200), 0, 1, 256));
        Assert.Equal(1, WindingNumber.AroundCircle(z => z - 0.999, 0, 1));
        Assert.Equal(0, WindingNumber.AroundCircle(z => z - 1.001, 0, 1));
    }

    [Fact]
    public void AroundCircle_RefusesAZeroOnTheCircle()
    {
        Assert.Throws<InvalidOperationException>(() => WindingNumber.AroundCircle(z => z - 1, 0, 1));
        Assert.Throws<InvalidOperationException>(() => WindingNumber.AroundCircle(z => z - Complex.FromPolarCoordinates(1, 0.3), 0, 1));
    }
}
