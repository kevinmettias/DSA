using DSAExperimentation.Domain.Science.Materials;

namespace DSAExperimentation.Tests.Domain.Science.Materials;

public sealed class MaterialsTransportTests
{
    [Fact]
    public void FickDiffusion_SpreadsAPeakWhileConservingInteriorMass()
    {
        double[] concentration = [0, 0, 1, 0, 0];
        var next = FickDiffusion.ExplicitStep(concentration, dx: 1, dt: 0.2, diffusivity: 1);

        Assert.True(next[2] < concentration[2]);
        Assert.Equal(0.2, next[1], 12);
        Assert.Equal(0.2, next[3], 12);
        Assert.Equal(0.6, next[2], 12);
        Assert.Throws<ArgumentException>(() =>
            FickDiffusion.ExplicitStep(concentration, dx: 1, dt: 1, diffusivity: 1));
    }

    [Fact]
    public void LeverRule_ComputesComplementaryPhaseFractions()
    {
        var (liquid, solid) = LeverRule.Fractions(0.4, 0.2, 0.6);

        Assert.Equal(0.5, liquid, 12);
        Assert.Equal(0.5, solid, 12);
        Assert.Equal(1, liquid + solid, 12);
    }
}
