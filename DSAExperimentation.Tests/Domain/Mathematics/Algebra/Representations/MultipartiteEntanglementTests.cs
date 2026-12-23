using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class MultipartiteEntanglementTests
{
    [Fact]
    public void GhzAndWStates_HaveExpectedReducedEntropies()
    {
        Assert.Equal(1, MultipartiteEntanglement.QubitEntanglementEntropy(GhzNonlocality.GhzState()), 9);
        Assert.Equal(0.918295834, MultipartiteEntanglement.QubitEntanglementEntropy(MultipartiteEntanglement.WState()), 8);
        Assert.Equal(0, MultipartiteEntanglement.QubitEntanglementEntropy(
            [Complex.One, Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero]), 12);
    }

    [Fact]
    public void Bb84Sifting_KeepsMatchingBasesAndMeasuresErrorRate()
    {
        var (key, positions) = Bb84Qkd.Sift([0, 1, 1, 0], [0, 1, 0, 1], [0, 0, 0, 1]);

        Assert.Equal([0, 1, 0], key);
        Assert.Equal([0, 2, 3], positions);
        Assert.Equal(0, Bb84Qkd.ErrorRate([0, 1], [0, 1]), 12);
        Assert.Equal(0.5, Bb84Qkd.ErrorRate([0, 1], [0, 0]), 12);
    }
}
