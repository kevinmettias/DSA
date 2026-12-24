using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

// The two-band Chern number witness: Qi-Wu-Zhang model topological phases.
public sealed class ChernNumberTests
{
    [Fact]
    public void ChernNumber_IsOneInsideTheTopologicalWindowAndZeroOutside()
    {
        static double Dx(double kx, double ky) => Math.Sin(kx);
        static double Dy(double kx, double ky) => Math.Sin(ky);

        var topological = ChernNumber.Of(Dx, Dy, (kx, ky) => 1.0 + Math.Cos(kx) + Math.Cos(ky));
        var trivial = ChernNumber.Of(Dx, Dy, (kx, ky) => 3.0 + Math.Cos(kx) + Math.Cos(ky));

        Assert.Equal(1.0, Math.Abs(topological), 6);
        Assert.Equal(0.0, trivial, 6);
    }

    // Only the direction of d matters, so an energy in joules has the same Chern number as one in units of the hopping.
    [Theory]
    [InlineData(1e-9)]
    [InlineData(1.6e-19)]
    [InlineData(1e-200)]
    [InlineData(1e200)]
    public void ChernNumber_DoesNotDependOnTheUnitOfEnergy(double unit)
    {
        var chern = ChernNumber.Of(
            (kx, _) => unit * Math.Sin(kx),
            (_, ky) => unit * Math.Sin(ky),
            (kx, ky) => unit * (1.0 + Math.Cos(kx) + Math.Cos(ky)));

        Assert.Equal(1.0, Math.Abs(chern), 6);
    }

    [Fact]
    public void ChernNumber_OfBandsThatTouch_IsRefused() =>
        Assert.Throws<ArgumentException>(() => ChernNumber.Of((kx, _) => Math.Sin(kx), (_, _) => 0.0, (_, _) => 0.0));
}
