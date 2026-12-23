using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class SingleQubitSynthesisTests
{
    [Fact]
    public void ZyzDecomposition_RoundTripsArbitrarySingleQubitUnitaries()
    {
        foreach (var angles in new[]
        {
            new EulerAngles(0.3, 0.7, 1.1, 0.2),
            new EulerAngles(-1.2, 2.1, 0.4, -0.5),
            new EulerAngles(0.0, 0.0, 0.8, 0.0),
            new EulerAngles(0.5, Math.PI, 0.0, 0.3),
        })
        {
            var matrix = SingleQubitSynthesis.FromAngles(angles);
            var recovered = SingleQubitSynthesis.Decompose(matrix);
            var reconstructed = SingleQubitSynthesis.FromAngles(recovered);

            Assert.True(SingleQubitSynthesis.Distance(matrix, reconstructed) < 1e-8);
        }
    }

    [Fact]
    public void CliffordTApproximation_FindsExactSmallGateWords()
    {
        var hth = SingleQubitSynthesis.ApplyWord("HTH");
        var (word, distance) = SingleQubitSynthesis.ApproximateCliffordT(hth, maximumLength: 3);
        Assert.True(distance < 1e-9);
        Assert.Contains(word, new[] { "HTH", "THH", "HHT" });

        var tt = SingleQubitSynthesis.ApplyWord("TT");
        var phase = SingleQubitSynthesis.ApplyWord("TTTTTTTT");
        Assert.True(SingleQubitSynthesis.Distance(phase, SingleQubitSynthesis.ApplyWord("")) < 1e-9);
        var result = SingleQubitSynthesis.ApproximateCliffordT(tt, maximumLength: 2);
        Assert.True(result.Distance < 1e-9);
    }
}
