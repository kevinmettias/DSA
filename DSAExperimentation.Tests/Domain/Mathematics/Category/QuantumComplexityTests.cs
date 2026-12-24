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
        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Pspace, QuantumComplexityClass.Qip));
        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Qip, QuantumComplexityClass.Pspace));
        Assert.False(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Bqp, QuantumComplexityClass.Bpp));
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

    // Orthogonal states are told apart for certain and equal ones only by guessing. For |0> and |+> the overlap squared
    // is 1/2, so the best chance is 1/2 + √(1/2)/2.
    [Fact]
    public void QuantumInteractiveProof_IsAsGoodAsTheStatesAreFarApart()
    {
        var root = 1.0 / Math.Sqrt(2);
        Complex[] zero = [Complex.One, Complex.Zero];
        Complex[] one = [Complex.Zero, Complex.One];
        Complex[] plus = [new(root, 0), new(root, 0)];
        Complex[] turned = [new(root, 0), new(0, root)];

        AssertBest(1.0, zero, one);
        AssertBest(0.5, plus, plus);
        AssertBest(0.8535533905932737, zero, plus);
        AssertBest(0.8535533905932737, plus, turned);
    }

    // No measurement along any of these axes beats the bound, and guessing alone gives one half.
    [Fact]
    public void QuantumInteractiveProof_NoOtherMeasurementDoesBetter()
    {
        Complex[] first = [new(0.6, 0), new(0, 0.8)];
        Complex[] second = [new(0.8, 0), new(0.6, 0)];
        var best = QuantumInteractiveProof.BestAcceptance(first, second);

        Assert.Equal(0.5, QuantumInteractiveProof.AcceptanceProbability(
            first, second, [[Complex.Zero, Complex.Zero], [Complex.Zero, Complex.Zero]]), 12);

        for (var tilt = 0; tilt <= 40; tilt++)
        {
            for (var phase = 0; phase < 40; phase++)
            {
                var cosine = Math.Cos(tilt * Math.PI / 80);
                var sine = Math.Sin(tilt * Math.PI / 80);
                var turn = new Complex(Math.Cos(phase * Math.PI / 20), Math.Sin(phase * Math.PI / 20));
                Complex[][] projector =
                [
                    [new(cosine * cosine, 0), cosine * sine * Complex.Conjugate(turn)],
                    [cosine * sine * turn, new(sine * sine, 0)],
                ];

                Assert.True(QuantumInteractiveProof.AcceptanceProbability(first, second, projector) <= best + 1e-12);
            }
        }
    }

    private static void AssertBest(double expected, Complex[] first, Complex[] second)
    {
        Assert.Equal(expected, QuantumInteractiveProof.BestAcceptance(first, second), 12);
        Assert.Equal(
            expected,
            QuantumInteractiveProof.AcceptanceProbability(
                first, second, QuantumInteractiveProof.BestMeasurement(first, second)),
            12);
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
