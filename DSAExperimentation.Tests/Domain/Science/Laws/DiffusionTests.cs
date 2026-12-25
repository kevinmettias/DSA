using DSAExperimentation.Domain.Science.Laws;
using DSAExperimentation.Domain.Science.Quantities;
using DSAExperimentation.Values.Quantities;

namespace DSAExperimentation.Tests.Domain.Science.Laws;

public sealed class DiffusionTests
{
    private static readonly Quantity<Diffusivity, double> Fast = Units.SquareMetre / Units.Second;

    [Fact]
    public void Step_OfAPeak_SpreadsItAndLosesNothing()
    {
        double[] concentration = [0, 0, 1, 0, 0];

        var next = Diffusion.Step(concentration, Units.Metre, 0.2 * Units.Second, Fast);

        Assert.Equal(0.2, next[1], 12);
        Assert.Equal(0.2, next[3], 12);
        Assert.Equal(0.6, next[2], 12);
        Assert.Throws<ArgumentException>(() => Diffusion.Step(concentration, Units.Metre, Units.Second, Fast));
    }

    [Fact]
    public void NeutronMultiplication_WithoutLeaks_IsWhatTheMaterialGives()
    {
        var buckling = Diffusion.SlabBuckling(2.0 * Units.Metre);
        var (fission, absorption) = (0.2 / Units.Metre, 0.1 / Units.Metre);

        Assert.Equal(Math.PI / 2, buckling * Units.Metre, 12);
        Assert.Equal(4.0, Diffusion.NeutronMultiplication(2.0, fission, absorption, 0.0 * Units.Metre, buckling), 12);
        Assert.InRange(Diffusion.NeutronMultiplication(2.0, fission, absorption, 0.1 * Units.Metre, buckling), 1.0, 4.0);
    }
}
