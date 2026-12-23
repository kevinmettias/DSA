using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class SignalFlowGraphTests
{
    [Fact]
    public void MasonGain_MultipliesASimpleChain()
    {
        var graph = new SignalFlowGraph(3);
        graph.AddEdge(0, 1, 2);
        graph.AddEdge(1, 2, 3);

        Assert.Equal(6, graph.MasonGain(0, 2), 12);
    }

    [Fact]
    public void MasonGain_AppliesNegativeFeedbackDenominator()
    {
        var graph = new SignalFlowGraph(3);
        graph.AddEdge(0, 1, 1);
        graph.AddEdge(1, 2, 2);
        graph.AddEdge(2, 1, -0.5);

        Assert.Equal(1, graph.MasonGain(0, 2), 12);
    }

    [Fact]
    public void MasonGain_SumsParallelForwardPaths()
    {
        var graph = new SignalFlowGraph(3);
        graph.AddEdge(0, 2, 1);
        graph.AddEdge(0, 1, 2);
        graph.AddEdge(1, 2, 1);

        Assert.Equal(3, graph.MasonGain(0, 2), 12);
    }

    [Fact]
    public void AddEdge_RejectsADuplicateBranch()
    {
        var graph = new SignalFlowGraph(2);
        graph.AddEdge(0, 1, 1);

        Assert.Throws<ArgumentException>(() => graph.AddEdge(0, 1, 2));
    }
}
