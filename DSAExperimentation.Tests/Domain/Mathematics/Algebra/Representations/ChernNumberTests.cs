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
}
