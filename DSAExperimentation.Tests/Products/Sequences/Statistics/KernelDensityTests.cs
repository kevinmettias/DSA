using DSAExperimentation.Products.Sequences.Statistics;
using DSAExperimentation.Transformations.RealFunctions.Quadrature;

namespace DSAExperimentation.Tests.Products.Sequences.Statistics;

public sealed class KernelDensityTests
{
    [Fact]
    public void Density_OfEveryShapeHasWeightOneAndVarianceOne()
    {
        AssertShape<NormalKernel>();
        AssertShape<ParabolicKernel>();

        static void AssertShape<TKernel>()
            where TKernel : struct, IDensityKernel
        {
            Assert.Equal(1, AdaptiveQuadrature.Integrate(TKernel.Density, -10, 10).Value, 9);
            Assert.Equal(1, AdaptiveQuadrature.Integrate(at => at * at * TKernel.Density(at), -10, 10).Value, 9);
        }
    }

    [Fact]
    public void Evaluate_AddsUpToOneAndSpreadsEachSample()
    {
        var density = new KernelDensity<NormalKernel>([0, 0, 3], 0.5);

        Assert.Equal(1, AdaptiveQuadrature.Integrate(density.Evaluate, -10, 13).Value, 9);
        Assert.Equal(((2 * NormalKernel.Density(0)) + NormalKernel.Density(6)) / 1.5, density.Evaluate(0), 13);
        Assert.Equal(0, new KernelDensity<ParabolicKernel>([0, 0, 3], 0.5).Evaluate(1.5));
    }

    // From two thousand draws of a bell curve the density comes within two hundredths of it, whichever shape is used.
    [Fact]
    public void Of_FindsTheDensityTheSamplesCameFrom()
    {
        var random = new Random(12);
        double[] samples = [.. Enumerable.Range(0, 2000).Select(_ => Math.Sqrt(-2 * Math.Log(1 - random.NextDouble())) * Math.Cos(2 * Math.PI * random.NextDouble()))];
        var (normal, parabolic) = (KernelDensity<NormalKernel>.Of(samples), KernelDensity<ParabolicKernel>.Of(samples));

        Assert.InRange(normal.Width, 0.17, 0.22);
        Assert.All(Enumerable.Range(-30, 61).Select(index => index / 10.0), at =>
        {
            Assert.Equal(NormalKernel.Density(at), normal.Evaluate(at), 0.02);
            Assert.Equal(NormalKernel.Density(at), parabolic.Evaluate(at), 0.02);
        });
    }

    [Fact]
    public void Of_RefusesSamplesWithoutSpread()
    {
        Assert.Throws<ArgumentException>(() => KernelDensity<NormalKernel>.Of([2, 2]));
        Assert.Throws<ArgumentException>(() => new KernelDensity<NormalKernel>([], 1));
        Assert.Throws<ArgumentOutOfRangeException>(() => new KernelDensity<NormalKernel>([1], 0));
    }
}
