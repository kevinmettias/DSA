using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

public sealed partial class SignedIncidenceTests
{
    [Fact]
    public void Of_CountsHeadLessTailOncePerOccurrence()
    {
        // 2a -> b, then b + c -> b + d: b takes part and is restored, so its entry is 0.
        var incidence = SignedIncidence.Of(4, [([0, 0], [1]), ([1, 2], [1, 3])]);

        Assert.Equal(new[,] { { -2, 0 }, { 1, 0 }, { 0, -1 }, { 0, 1 } }, incidence);
    }

    [Fact]
    public void Of_ADirectedGraph_HasColumnsThatSumToZero()
    {
        var incidence = SignedIncidence.Of(3, [([0], [1]), ([1], [2]), ([2], [0])]);

        Assert.All(Enumerable.Range(0, 3), edge => Assert.Equal(0, Enumerable.Range(0, 3).Sum(vertex => incidence[vertex, edge])));
        Assert.Equal((-1, 1, 0), (incidence[0, 0], incidence[1, 0], incidence[2, 0]));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 2)]
    [InlineData(2, -1)]
    public void Of_NoVerticesOrAVertexOutsideThem_Throws(int vertexCount, int vertex) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => SignedIncidence.Of(vertexCount, [([vertex], [])]));
}
