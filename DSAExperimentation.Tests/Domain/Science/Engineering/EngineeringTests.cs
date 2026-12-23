using DSAExperimentation.Domain.Science.Engineering;

namespace DSAExperimentation.Tests.Domain.Science.Engineering;

// Mechanical, civil, chemical, electrical, biomedical and operations-research facts.
public sealed class EngineeringTests
{
    [Fact]
    public void MechanicalAndCivil_FactsHold()
    {
        Assert.Equal(1.0, MechanicalEngineering.SeriesSprings(2.0, 2.0), 12);
        Assert.Equal(4.0, MechanicalEngineering.ParallelSprings(2.0, 2.0), 12);
        var (left, right) = MechanicalEngineering.SimplySupportedBeamReactions(10.0, 4.0, 2.0);
        Assert.Equal(5.0, left, 12);
        Assert.Equal(5.0, right, 12);
        Assert.Equal(10.0, left + right, 12);
    }

    [Fact]
    public void ChemicalAndElectrical_FactsHold()
    {
        Assert.Equal(0.5, ChemicalEngineering.CstrConversion(1.0, 1.0), 12);
        Assert.Equal(2.0, ChemicalEngineering.ResidenceTime(10.0, 5.0), 12);

        var impedance = ElectricalEngineering.SeriesRlcImpedance(10.0, 0.0, 0.5, 2.0);
        Assert.Equal(10.0, impedance.Real, 12);
        Assert.Equal(-1.0, impedance.Imaginary, 12);
        Assert.Equal(1.0, ElectricalEngineering.SeriesResonance(1.0, 1.0), 12);
    }

    [Fact]
    public void BiomedicalAndOperationsResearch_FactsHold()
    {
        Assert.Equal(0.007184 * Math.Pow(180.0, 0.725) * Math.Pow(75.0, 0.425), BiomedicalEngineering.BodySurfaceArea(180.0, 75.0), 9);
        Assert.Equal(10.0, BiomedicalEngineering.Clearance(2.0, 5.0), 12);
        Assert.Equal(20.0, OperationsResearch.EconomicOrderQuantity(1000.0, 2.0, 10.0), 12);
        Assert.Equal(1.0, OperationsResearch.QueueLength(1.0, 2.0), 12);
        Assert.Equal(2.0, OperationsResearch.LittlesLaw(2.0, 1.0), 12);
    }
}
