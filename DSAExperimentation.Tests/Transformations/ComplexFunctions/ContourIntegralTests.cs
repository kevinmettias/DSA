using System.Numerics;
using DSAExperimentation.Transformations.ComplexFunctions;

namespace DSAExperimentation.Tests.Transformations.ComplexFunctions;

public sealed class ContourIntegralTests
{
    private static readonly Complex I = Complex.ImaginaryOne;

    [Fact]
    public void AroundCircle_IsTwoPiITimesWhatThePolesInsideLeave()
    {
        AssertNear(2 * Math.PI * I, ContourIntegral.AroundCircle(z => Complex.Exp(z) / z, 0, 1));
        AssertNear(0, ContourIntegral.AroundCircle(Complex.Cos, new(3, -2), 2));

        // 1/(z² + 1) leaves -i/2 at i and i/2 at -i, which cancel when the circle holds both.
        AssertNear(Math.PI, ContourIntegral.AroundCircle(z => 1 / ((z * z) + 1), I, 1));
        AssertNear(0, ContourIntegral.AroundCircle(z => 1 / ((z * z) + 1), 0, 2));
    }

    // The nearer the pole to the circle, the more points it takes, and with one on it no number is enough.
    [Fact]
    public void AroundCircle_LooksAsOftenAsThePolesAreNear()
    {
        var far = ContourIntegral.AroundCircle(z => 1 / (z - 10), 0, 1);
        var near = ContourIntegral.AroundCircle(z => 1 / (z - 1.01), 0, 1);
        var on = ContourIntegral.AroundCircle(z => 1 / (z - Complex.FromPolarCoordinates(1, 0.1)), 0, 1);

        Assert.InRange(far.Evaluations, 16, 64);
        Assert.InRange(near.Evaluations, 1000, 10_000);
        Assert.True(near.HasConverged);
        Assert.False(on.HasConverged);
    }

    [Fact]
    public void Along_ASquareAgreesWithACircle()
    {
        Complex[] square = [new(1, -1), new(1, 1), new(-1, 1), new(-1, -1), new(1, -1)];

        AssertNear(2 * Math.PI * I, ContourIntegral.Along(z => 1 / z, square));

        // Round any path the conjugate gives 2i times the area: it is nowhere differentiable, and Cauchy's theorem is not for it.
        AssertNear(8 * I, ContourIntegral.Along(Complex.Conjugate, square));
        AssertNear(Complex.Exp(new(1, 1)) - 1, ContourIntegral.Along(Complex.Exp, [0, new(1, 1)]));
    }

    // Γ has the residue (-1)ⁿ/n! at -n. Here it is made from its reciprocal's reflection, with sines: 1/sin(πz) leaves
    // (-1)ⁿ/π at n.
    [Theory]
    [InlineData(0)]
    [InlineData(3)]
    [InlineData(-4)]
    public void Residue_AtEveryPoleOfAReciprocalSine(int pole)
    {
        var residue = ContourIntegral.Residue(z => 1 / Complex.Sin(Math.PI * z), pole, 0.5);

        AssertNear((pole % 2 == 0 ? 1 : -1) / Math.PI, residue);
    }

    private static void AssertNear(Complex expected, ComplexIntegral actual)
    {
        Assert.True(actual.HasConverged, actual.ToString());
        Assert.True((expected - actual.Value).Magnitude < 1e-11, $"{expected} and {actual.Value}");
    }
}
