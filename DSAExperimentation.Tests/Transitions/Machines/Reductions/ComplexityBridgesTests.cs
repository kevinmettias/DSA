using DSAExperimentation.Transitions.Machines.Reductions;

namespace DSAExperimentation.Tests.Transitions.Machines.Reductions;

// Polynomial-hierarchy inclusion order, FPT vertex cover and descriptive 3-colouring.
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
    }

    [Fact]
    public void PolynomialHierarchy_HasOneDeterministicClass()
    {
        PolynomialHierarchyClass[] deterministic =
        [
            PolynomialHierarchyClass.Deterministic, default,
            new(PolynomialKind.Sigma, 0), new(PolynomialKind.Pi, 0), new(PolynomialKind.Delta, 0), new(PolynomialKind.Delta, 1),
        ];

        Assert.All(deterministic, left => Assert.All(deterministic, right =>
        {
            Assert.True(PolynomialHierarchyClass.LessThanOrEqual(left, right));
            Assert.Equal(left, right);
        }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new PolynomialHierarchyClass(PolynomialKind.Pi, -1));
    }

    // A loop joins a vertex to itself, so no colour fits it, and an edge counts whichever triangle it is written in.
    [Fact]
    public void DescriptiveThreeColouring_ReadsLoopsAndBothTriangles()
    {
        bool[][] upperClique =
        [
            [false, true, true, true],
            [false, false, true, true],
            [false, false, false, true],
            [false, false, false, false],
        ];

        Assert.False(DescriptiveColouring.IsThreeColorable([[true]]));
        Assert.False(DescriptiveColouring.IsThreeColorable(upperClique));
    }
}
