using DSAExperimentation.Domain.Science.Biochemistry;
using DSAExperimentation.Domain.Science.Biology;

namespace DSAExperimentation.Tests.Domain.Science.Biology;

// Central dogma, population genetics and enzyme kinetics.
public sealed class BiologyTests
{
    [Fact]
    public void MolecularBiology_ReverseComplementsTranscribesAndTranslates()
    {
        Assert.Equal("TTAG", MolecularBiology.ReverseComplement("CTAA"));
        Assert.Equal("AUGGGUUAA", MolecularBiology.Transcribe("ATGGGTTAA"));
        Assert.Equal("MG", MolecularBiology.Translate("AUGGGUUAA"));
        Assert.Equal("", MolecularBiology.Translate("UAA"));
    }

    [Fact]
    public void PopulationGenetics_HardyWeinbergSumsToOne()
    {
        var (aa, ab, bb) = PopulationGenetics.HardyWeinberg(0.3);

        Assert.Equal(0.09, aa, 12);
        Assert.Equal(0.42, ab, 12);
        Assert.Equal(0.49, bb, 12);
        Assert.Equal(1.0, aa + ab + bb, 12);
    }

    [Fact]
    public void EnzymeKinetics_ReachesHalfMaximumAndCompetitiveInhibition()
    {
        Assert.Equal(5.0, EnzymeKinetics.Velocity(10.0, 2.0, 2.0), 12);
        Assert.Equal(4.0, EnzymeKinetics.CompetitiveApparentKm(2.0, 1.0, 1.0), 12);
        Assert.Equal(6.0, EnzymeKinetics.Velocity(10.0, 2.0, 3.0), 12);
        Assert.Equal(500.0, Pharmacokinetics.Concentration(1000.0, 2.0, 2.0), 12);
        Assert.Equal(500.0, Pharmacokinetics.OxygenConsumption(5.0, 200.0, 100.0), 12);
    }
}
