using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

public sealed class QuantumComplexityTests
{
    [Fact]
    public void QuantumHierarchy_OrdersPThroughPspace()
    {
        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.P, QuantumComplexityClass.Bpp));
        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Bqp, QuantumComplexityClass.Qcma));
        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Qcma, QuantumComplexityClass.Qma));
        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Qma, QuantumComplexityClass.Pp));
        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Pp, QuantumComplexityClass.Pspace));
        Assert.False(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Bqp, QuantumComplexityClass.Bpp));
        Assert.Contains("QIP = PSPACE", QuantumComplexity.Hierarchy);
        Assert.NotEmpty(QuantumComplexity.LocalHamiltonianComplete);
    }

    [Fact]
    public void QmaVerifier_EvaluatesWitnessAcceptanceProbability()
    {
        Complex[][] projectZeroZero =
        [
            [Complex.One, Complex.Zero, Complex.Zero, Complex.Zero],
            [Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero],
            [Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero],
            [Complex.Zero, Complex.Zero, Complex.Zero, Complex.Zero],
        ];
        var root = 1.0 / Math.Sqrt(2);
        Complex[] bell = [new(root, 0), Complex.Zero, Complex.Zero, new(root, 0)];
        Complex[] zeroZero = [Complex.One, Complex.Zero, Complex.Zero, Complex.Zero];

        Assert.Equal(0.5, QmaVerifier.AcceptanceProbability(bell, projectZeroZero), 12);
        Assert.True(QmaVerifier.Accepts(bell, projectZeroZero, 0.5));
        Assert.False(QmaVerifier.Accepts(bell, projectZeroZero));
        Assert.Equal(1, QmaVerifier.AcceptanceProbability(zeroZero, projectZeroZero), 12);
    }

    [Fact]
    public void QuantumInteractiveProof_EvaluatesOneRoundTranscript()
    {
        Complex[] zero = [Complex.One, Complex.Zero];
        Complex[] one = [Complex.Zero, Complex.One];
        Complex[][] projectZero =
        [
            [Complex.One, Complex.Zero],
            [Complex.Zero, Complex.Zero],
        ];

        var accepted = QuantumInteractiveProof.RunOneRound(zero, projectZero);
        var rejected = QuantumInteractiveProof.RunOneRound(one, projectZero);

        Assert.True(accepted.Accepted);
        Assert.Equal(1, accepted.AcceptanceProbability, 12);
        Assert.False(rejected.Accepted);
        Assert.Equal(0, rejected.AcceptanceProbability, 12);
    }

    [Fact]
    public void QuantumQuerySeparations_ContrastClassicalAndQuantumCounts()
    {
        Assert.Equal(1, QuantumQueryComplexity.QuantumDeutschJozsaQueries);
        Assert.Equal(9, QuantumQueryComplexity.DeterministicDeutschJozsaQueries(4));
        Assert.Equal(16, QuantumQueryComplexity.ClassicalSearchQueries(16));
        Assert.Equal(3, QuantumQueryComplexity.GroverIterations(16));
    }
}
