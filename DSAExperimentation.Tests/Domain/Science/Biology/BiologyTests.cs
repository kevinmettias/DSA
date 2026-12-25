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
        var (aa, ab, bb) = PopulationGenetics.HardyWeinberg(new(0.3));

        Assert.Equal(0.09, aa, 12);
        Assert.Equal(0.42, ab, 12);
        Assert.Equal(0.49, bb, 12);
        Assert.Equal(1.0, aa + ab + bb, 12);
    }

    [Fact]
    public void AfterSelection_WhenCarriersDoBetter_RaisesTheFrequency()
    {
        Assert.Equal(0.5, PopulationGenetics.AfterSelection(new(0.5), (1.0, 1.0, 1.0)), 12);
        Assert.Equal(2.0 / 3.0, PopulationGenetics.AfterSelection(new(0.5), (1.0, 1.0, 0.0)), 12);
        Assert.Throws<ArgumentOutOfRangeException>(() => PopulationGenetics.AfterSelection(new(0.5), (0.0, 0.0, 0.0)));
    }
}
