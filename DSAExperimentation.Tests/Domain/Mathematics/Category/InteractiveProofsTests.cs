using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// Circuit/quantum complexity class containments and the interactive colouring proof.
public sealed class InteractiveProofsTests
{
    [Fact]
    public void ComplexityHierarchies_OrderTheirClasses()
    {
        Assert.True(CircuitComplexity.IsContainedIn(CircuitClass.Ac0, CircuitClass.Nc1));
        Assert.True(CircuitComplexity.IsContainedIn(CircuitClass.Nc, CircuitClass.Ac));

        // AC^i is inside NC^(i+1), so the unions over i are one class.
        Assert.True(CircuitComplexity.IsContainedIn(CircuitClass.Ac, CircuitClass.Nc));
        Assert.False(CircuitComplexity.IsContainedIn(CircuitClass.Ac, CircuitClass.Nc1));
        Assert.True(CircuitComplexity.IsContainedIn(CircuitClass.Ac, CircuitClass.PolynomialSize));
        Assert.False(CircuitComplexity.IsContainedIn(CircuitClass.PolynomialSize, CircuitClass.Nc));

        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Bpp, QuantumComplexityClass.Bqp));
        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Bqp, QuantumComplexityClass.Qma));
        Assert.True(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Qma, QuantumComplexityClass.Pspace));
        Assert.False(QuantumComplexity.IsContainedIn(QuantumComplexityClass.Bqp, QuantumComplexityClass.Bpp));
    }

    [Fact]
    public void ColoringInteractiveProof_AcceptsValidAndRejectsInvalidColoring()
    {
        (int First, int Second)[] triangle = [(0, 1), (1, 2), (2, 0)];
        int[] valid = [0, 1, 2];
        int[] invalid = [0, 0, 0];

        Assert.True(ColoringInteractiveProof.Run(valid, triangle, rounds: 12));
        Assert.False(ColoringInteractiveProof.Run(invalid, triangle, rounds: 12));
        Assert.Equal(1, QuantumQueryComplexity.GroverIterations(4));
        Assert.Equal(3, QuantumQueryComplexity.GroverIterations(16));
        Assert.Equal(7, QuantumQueryComplexity.GroverIterations(100));
    }
}
