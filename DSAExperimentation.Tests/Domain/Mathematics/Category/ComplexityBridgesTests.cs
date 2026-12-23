using DSAExperimentation.Domain.Mathematics.Category;

namespace DSAExperimentation.Tests.Domain.Mathematics.Category;

// Polynomial-hierarchy inclusion order, FPT vertex cover, descriptive 3-colouring and documented laws.
public sealed class ComplexityBridgesTests
{
    [Fact]
    public void PolynomialHierarchy_OrdersKnownInclusions()
    {
        Assert.True(PolynomialHierarchyClass.LessThanOrEqual(
            PolynomialHierarchyClass.Deterministic, PolynomialHierarchyClass.Nondeterministic));
        Assert.True(PolynomialHierarchyClass.LessThanOrEqual(
            PolynomialHierarchyClass.Nondeterministic, new PolynomialHierarchyClass(PolynomialKind.Delta, 2)));
        Assert.False(PolynomialHierarchyClass.LessThanOrEqual(
            PolynomialHierarchyClass.Nondeterministic, PolynomialHierarchyClass.CoNondeterministic));
        Assert.True(PolynomialHierarchyClass.LessThanOrEqual(
            PolynomialHierarchyClass.CoNondeterministic, new PolynomialHierarchyClass(PolynomialKind.Sigma, 2)));
    }

    [Fact]
    public void FptVertexCover_BranchesOnTheParameter()
    {
        (int First, int Second)[] triangle = [(0, 1), (1, 2), (0, 2)];

        Assert.True(FptVertexCover.HasCover(triangle, 2));
        Assert.False(FptVertexCover.HasCover(triangle, 1));
    }

    [Fact]
    public void DescriptiveThreeColouring_IsTheFaginWitness()
    {
        bool[][] triangle = [[false, true, true], [true, false, true], [true, true, false]];
        bool[][] clique4 =
        [
            [false, true, true, true],
            [true, false, true, true],
            [true, true, false, true],
            [true, true, true, false],
        ];

        Assert.True(DescriptiveColouring.IsThreeColorable(triangle));
        Assert.False(DescriptiveColouring.IsThreeColorable(clique4));
        Assert.NotEmpty(ComplexityBridges.Fagin);
        Assert.NotEmpty(ComplexityBridges.InteractiveAndRandomized);
    }
}
