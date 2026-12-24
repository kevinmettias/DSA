using DSAExperimentation.Mechanisms.ChangePropagation;

namespace DSAExperimentation.Tests.Mechanisms.ChangePropagation;

public sealed class ComputationGraphTests
{
    [Fact]
    public void SetInput_BeforeAChainAsLongAsTheGraph_ReachesItsEnd()
    {
        const int Last = 50_000;
        var graph = new ComputationGraph();
        graph.AddNode(0, [], _ => 0);

        for (var node = 1; node <= Last; node++)
        {
            graph.AddNode(node, [node - 1], inputs => inputs[0] + 1);
        }

        graph.RecomputeDirty();
        Assert.Equal(Last, graph.ValueOf(Last));

        graph.SetInput(0, 5);
        graph.RecomputeDirty();

        Assert.Equal(Last + 5, graph.ValueOf(Last));
        Assert.Equal(2, graph.EvaluationCount(Last));
    }

    // Against the values computed afresh, and with no node computed that nothing changed below.
    [Fact]
    public void RecomputeDirty_AfterRandomChanges_ComputesTheChangedNodesOnly()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 200; round++)
        {
            const int Inputs = 3;
            const int Nodes = 12;
            var graph = new ComputationGraph();
            var below = new int[Nodes][];
            var inputs = new double[Inputs];

            for (var node = 0; node < Nodes; node++)
            {
                below[node] = node < Inputs ? [] : [random.Next(node), random.Next(node)];
                graph.AddNode(node, below[node], values => values.Count == 0 ? 0 : values[0] + (2 * values[1]));
            }

            graph.RecomputeDirty();

            for (var change = 0; change < 5; change++)
            {
                var input = random.Next(Inputs);
                inputs[input] = random.Next(100);
                graph.SetInput(input, inputs[input]);
                graph.RecomputeDirty();

                var (values, changed) = (new double[Nodes], new bool[Nodes]);

                for (var node = 0; node < Nodes; node++)
                {
                    values[node] = node < Inputs ? inputs[node] : values[below[node][0]] + (2 * values[below[node][1]]);
                    changed[node] = node == input || below[node].Any(other => changed[other]);
                    Assert.Equal(values[node], graph.ValueOf(node));
                }

                Assert.Equal(Enumerable.Range(0, Nodes).Where(node => changed[node]), graph.LastEvaluationOrder.Order());
            }
        }
    }

    [Fact]
    public void AddNode_AfterARecomputation_IsComputedInTheNext()
    {
        var graph = new ComputationGraph();
        graph.AddNode(1, [], _ => 7);
        graph.RecomputeDirty();
        graph.AddNode(2, [1], inputs => inputs[0] * 2);
        graph.RecomputeDirty();

        Assert.Equal(14, graph.ValueOf(2));
        Assert.Equal([2], graph.LastEvaluationOrder);
    }

    [Fact]
    public void Graph_RefusesTwoNodesOfOneNameAMissingNodeAndACycle()
    {
        var graph = new ComputationGraph();
        graph.AddNode(1, [2], inputs => inputs[0]);

        Assert.Throws<ArgumentException>(() => graph.AddNode(1, [], _ => 0));
        Assert.Contains("never added", Assert.Throws<InvalidOperationException>(graph.RecomputeDirty).Message, StringComparison.Ordinal);

        graph.AddNode(2, [1], inputs => inputs[0]);

        Assert.Contains("cycle", Assert.Throws<InvalidOperationException>(graph.RecomputeDirty).Message, StringComparison.Ordinal);
    }
}
