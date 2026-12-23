using DSAExperimentation.Domain.Science.Engineering;

namespace DSAExperimentation.Tests.Domain.Science.Engineering;

public sealed class AppliedEngineeringModelsTests
{
    [Fact]
    public void ProcessModels_ComputePfrAndCstrConversions()
    {
        Assert.Equal(Math.Exp(-2), ProcessModels.PlugFlowConcentration(1, 1, 2), 12);
        Assert.Equal(0.5, ProcessModels.CstrConversion(1, 1), 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => ProcessModels.PlugFlowConcentration(1, -1, 1));
    }

    [Fact]
    public void MechanicalModels_ComputeOscillatorAndFlowRelations()
    {
        Assert.Equal(2, MechanicalModels.NaturalFrequency(4, 1), 12);
        Assert.Equal(0.25, MechanicalModels.DampingRatio(1, 4, 1), 12);
        Assert.Equal(-3, MechanicalModels.Acceleration(1, 2, 4, 1, 2), 12);
        Assert.Equal(50, MechanicalModels.DynamicPressure(1, 10), 12);
        Assert.Equal(1000, MechanicalModels.ReynoldsNumber(1, 10, 1, 0.01), 12);
    }

    [Fact]
    public void EnvironmentalNuclearAndBiomedicalModels_HoldFiniteRelations()
    {
        var ground = EnvironmentalModels.CenterlineConcentration(1, 1, 1, 1, 0);
        var elevated = EnvironmentalModels.CenterlineConcentration(1, 1, 1, 1, 1);
        Assert.True(ground > elevated);
        Assert.Equal(2.5, EnvironmentalModels.HazardQuotient(5, 2), 12);

        var buckling = NuclearModels.SlabBuckling(2);
        Assert.Equal(Math.PI / 2, buckling, 12);
        var factor = NuclearModels.MultiplicationFactor(2, 0.2, 0.1, 0.1, buckling);
        Assert.True(factor > 1);

        Assert.Equal(Math.Exp(-1), BiomedicalModels.BeerLambertIntensity(1, 1, 1), 12);
        Assert.Equal(2.0, BiomedicalModels.OneCompartmentStep(1, 1, 1, 2, 1), 12);
    }
}
