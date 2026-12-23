using DSAExperimentation.Domain.Science.Engineering;

namespace DSAExperimentation.Tests.Domain.Science.Engineering;

// Aerospace, environmental and nuclear engineering relations.
public sealed class AerospaceEnvironmentalNuclearTests
{
    [Fact]
    public void AerospaceEngineering_FactsHold()
    {
        Assert.InRange(AerospaceEngineering.DeltaV(300.0, 2.0, 1.0), 2038.0, 2040.0);
        Assert.Equal(600.0, AerospaceEngineering.Lift(1.2, 10.0, 10.0, 1.0), 12);
        Assert.Equal(1.0, AerospaceEngineering.ThrustToWeight(2.0 * 9.80665, 2.0), 12);
    }

    [Fact]
    public void EnvironmentalAndNuclear_FactsHold()
    {
        Assert.Equal(15.0, EnvironmentalEngineering.MixedConcentration(1.0, 10.0, 1.0, 20.0), 12);
        Assert.Equal(50.0, EnvironmentalEngineering.BodRemaining(100.0, 1.0, Math.Log(2.0)), 9);
        Assert.Equal(0.8, EnvironmentalEngineering.RemovalEfficiency(100.0, 20.0), 12);

        Assert.Equal(50.0, NuclearEngineering.RemainingNuclei(100.0, 10.0, 10.0), 12);
        Assert.Equal(Math.Log(2.0) * 10.0, NuclearEngineering.Activity(100.0, 10.0), 12);
        Assert.Equal(299_792_458.0 * 299_792_458.0, NuclearEngineering.MassEnergy(1.0), 2);
    }
}
