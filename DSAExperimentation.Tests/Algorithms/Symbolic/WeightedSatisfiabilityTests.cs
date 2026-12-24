using DSAExperimentation.Algorithms.Symbolic;
using DSAExperimentation.Domain.Computing.Circuits;

namespace DSAExperimentation.Tests.Algorithms.Symbolic;

public sealed class WeightedSatisfiabilityTests
{
    // The outer ring, the spokes and the inner star.
    private static readonly (int, int)[] Petersen =
        [.. Enumerable.Range(0, 5).SelectMany(vertex => new[] { (vertex, (vertex + 1) % 5), (vertex, vertex + 5), (vertex + 5, ((vertex + 2) % 5) + 5) })];

    // The Petersen graph has at most 4 independent vertices, and 3 dominate it.
    [Fact]
    public void ThePetersenGraph_HasItsKnownNumbers()
    {
        var (independent, dominating) = (WeightedSatisfiability.IndependentSet(10, Petersen), WeightedSatisfiability.DominatingSet(10, Petersen));

        Assert.Equal((1, 2), (independent.Weft, dominating.Weft));
        Assert.Equal((3, 2), (independent.Depth, dominating.Depth));
        Assert.NotNull(WeightedSatisfiability.Solve(independent, 4));
        Assert.Null(WeightedSatisfiability.Solve(independent, 5));
        Assert.Null(WeightedSatisfiability.Solve(dominating, 2));
        Assert.NotNull(WeightedSatisfiability.Solve(dominating, 3));
    }

    // On a ring of n vertices ⌊n/2⌋ are independent and ⌈n/3⌉ dominate.
    [Theory]
    [InlineData(4)]
    [InlineData(7)]
    [InlineData(9)]
    [InlineData(11)]
    public void ARing_HasItsKnownNumbers(int size)
    {
        (int First, int Second)[] ring = [.. Enumerable.Range(0, size).Select(vertex => (vertex, (vertex + 1) % size))];
        var (independent, dominating) = (WeightedSatisfiability.IndependentSet(size, ring), WeightedSatisfiability.DominatingSet(size, ring));
        var largest = Assert.IsAssignableFrom<IReadOnlyList<int>>(WeightedSatisfiability.Solve(independent, size / 2));
        var smallest = Assert.IsAssignableFrom<IReadOnlyList<int>>(WeightedSatisfiability.Solve(dominating, (size + 2) / 3));

        Assert.Equal(size / 2, largest.Count);
        Assert.DoesNotContain(ring, edge => largest.Contains(edge.First) && largest.Contains(edge.Second));
        Assert.All(Enumerable.Range(0, size), vertex => Assert.Contains(smallest, chosen => (chosen - vertex + size + 1) % size <= 2));
        Assert.Null(WeightedSatisfiability.Solve(independent, (size / 2) + 1));
        Assert.Null(WeightedSatisfiability.Solve(dominating, ((size + 2) / 3) - 1));
    }

    [Fact]
    public void AGraphWithoutEdges_IsIndependentAndDominatesItself()
    {
        Assert.Equal([0, 1, 2], WeightedSatisfiability.Solve(WeightedSatisfiability.IndependentSet(3, []), 3));
        Assert.Equal([0, 1, 2], WeightedSatisfiability.Solve(WeightedSatisfiability.DominatingSet(3, []), 3));
        Assert.Null(WeightedSatisfiability.Solve(WeightedSatisfiability.DominatingSet(3, []), 2));
        Assert.Null(WeightedSatisfiability.Solve(WeightedSatisfiability.IndependentSet(3, []), 4));
    }

    [Fact]
    public void Weft_CountsOnlyLargeGatesOnOneWay()
    {
        // Two large gates side by side feed a small one: the weft is 1. A large one after it makes 2.
        (LogicGate, int[])[] sideBySide = [(LogicGate.Or, [0, 1, 2]), (LogicGate.And, [0, 1, 2]), (LogicGate.And, [3, 4])];

        Assert.Equal((1, 2), (new WeftCircuit(3, sideBySide).Weft, new WeftCircuit(3, sideBySide).Depth));
        Assert.Equal(2, new WeftCircuit(3, [.. sideBySide, (LogicGate.Or, [0, 1, 5])]).Weft);
    }

    [Fact]
    public void AGateThatReadsAhead_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => new WeftCircuit(1, [(LogicGate.Not, [1])]));
        Assert.Throws<ArgumentException>(() => new WeftCircuit(2, [(LogicGate.Not, [0, 1])]));
        Assert.Throws<ArgumentException>(() => new WeftCircuit(2, [(LogicGate.Xor, [0, 1])]));
    }
}
