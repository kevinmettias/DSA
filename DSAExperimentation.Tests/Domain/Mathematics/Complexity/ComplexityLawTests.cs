using DSAExperimentation.Algorithms.Complexity;
using DSAExperimentation.Domain.Mathematics.Complexity;

namespace DSAExperimentation.Tests.Domain.Mathematics.Complexity;

// Evenness reduces to divisibility by six by multiplying by three, verified on positive and negative
// samples; a subset-sum certificate verifier accepts a valid witness and rejects an invalid one; the
// class order contains P<=NP and is reflexive/transitive; and reduction composition is category-like.
public sealed class ComplexityLawTests
{
    [Fact]
    public void EvennessReducesToDivisibilityBySix()
    {
        int[] samples = [-3, -2, -1, 0, 1, 2, 3, 4, 6, 7];
        var valid = ReductionVerification.IsValid(
            new EvenProblem(),
            new DivisibleBySixProblem(),
            new MultiplyReduction(3),
            samples);

        Assert.True(valid);
    }

    [Fact]
    public void InvalidReduction_IsRejected()
    {
        int[] samples = [-3, -2, -1, 0, 1, 2, 3, 4];
        var valid = ReductionVerification.IsValid(
            new EvenProblem(),
            new DivisibleBySixProblem(),
            new MultiplyReduction(2),
            samples);

        Assert.False(valid);
    }

    [Fact]
    public void SubsetSumVerifier_AcceptsValidAndRejectsInvalidCertificate()
    {
        ICertificateVerifier<int[], int[]> verifier = new SubsetSumVerifier([2, 3, 7], 9);

        Assert.True(verifier.Verify([2, 3, 7], [0, 2]));
        Assert.False(verifier.Verify([2, 3, 7], [0, 1]));
        Assert.False(verifier.Verify([2, 3, 7], [5]));
    }

    [Fact]
    public void ComplexityClassOrder_IsPartialOrderContainingPBelowNP()
    {
        var classes = Enum.GetValues<ComplexityClass>();

        foreach (var left in classes)
        {
            Assert.True(ComplexityClassOrder.LessThanOrEqual(left, left));

            foreach (var middle in classes)
            {
                foreach (var right in classes)
                {
                    if (ComplexityClassOrder.LessThanOrEqual(left, middle)
                        && ComplexityClassOrder.LessThanOrEqual(middle, right))
                    {
                        Assert.True(ComplexityClassOrder.LessThanOrEqual(left, right));
                    }
                }
            }
        }

        Assert.True(ComplexityClassOrder.LessThanOrEqual(
            ComplexityClass.PolynomialTime,
            ComplexityClass.NondeterministicPolynomialTime));
    }

    [Fact]
    public void ReductionCategory_IdentityAndCompositionHoldOnSamples()
    {
        var shift = new ProblemReduction(ComplexityClass.PolynomialTime, ComplexityClass.NondeterministicPolynomialTime, instance => [.. instance.Select(value => value + 1)]);
        var doubleAll = new ProblemReduction(ComplexityClass.NondeterministicPolynomialTime, ComplexityClass.PolynomialSpace, instance => [.. instance.Select(value => value * 2)]);
        var identity = ReductionCategory.Identity(ComplexityClass.PolynomialTime);
        var composite = ReductionCategory.Compose(doubleAll, shift);

        Assert.Equal([1, 3, 5], identity.Map([1, 3, 5]));
        Assert.Equal([4, 8, 12], composite.Map([1, 3, 5]));
        Assert.Equal(ComplexityClass.PolynomialTime, ReductionCategory.Source(composite));
        Assert.Equal(ComplexityClass.PolynomialSpace, ReductionCategory.Target(composite));
    }

    private sealed class EvenProblem : IDecisionProblem<int>
    {
        public bool IsYes(int instance) => instance % 2 == 0;
    }

    private sealed class DivisibleBySixProblem : IDecisionProblem<int>
    {
        public bool IsYes(int instance) => instance % 6 == 0;
    }

    private sealed class MultiplyReduction(int factor) : IReduction<int, int>
    {
        public int Reduce(int instance) => instance * factor;
    }

    private sealed class SubsetSumVerifier(int[] numbers, int target) : ICertificateVerifier<int[], int[]>
    {
        public bool Verify(int[] instance, int[] certificate)
        {
            var sum = 0;

            foreach (var index in certificate)
            {
                if (index < 0 || index >= numbers.Length)
                {
                    return false;
                }

                sum += instance[index];
            }

            return sum == target;
        }
    }
}
