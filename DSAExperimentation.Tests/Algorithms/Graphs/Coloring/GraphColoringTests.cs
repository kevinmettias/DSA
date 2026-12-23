using DSAExperimentation.Algorithms.Graphs.Coloring;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Coloring;

public sealed class GraphColoringTests
{
    private static readonly (int, int)[] Triangle = [(0, 1), (1, 2), (2, 0)];

    [Fact]
    public void Greedy_ColorsTriangleWithThreeColors()
    {
        var colors = GraphColoring.Greedy(3, Triangle);

        Assert.Equal(3, colors.Distinct().Count());
    }

    [Fact]
    public void AllocateRegisters_AssignsThreeRegistersToTriangle()
    {
        var registers = GraphColoring.AllocateRegisters(3, Triangle, 3);

        Assert.NotNull(registers);
        Assert.NotEqual(registers[0], registers[1]);
        Assert.NotEqual(registers[1], registers[2]);
        Assert.NotEqual(registers[2], registers[0]);
    }

    [Fact]
    public void AllocateRegisters_ReturnsNullWhenTriangleCannotFitTwoRegisters()
    {
        Assert.Null(GraphColoring.AllocateRegisters(3, Triangle, 2));
    }

    [Fact]
    public void AllocateRegisters_ReusesRegistersAcrossIndependentVertices()
    {
        var registers = GraphColoring.AllocateRegisters(3, [(0, 1)], 2);

        Assert.NotNull(registers);
        Assert.NotEqual(registers[0], registers[1]);
        Assert.Contains(registers[2], new[] { registers[0], registers[1] });
    }
}
