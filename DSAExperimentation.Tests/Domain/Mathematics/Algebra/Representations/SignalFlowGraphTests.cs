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

    // x = 1 + 0.5 x has the solution 2.
    [Fact]
    public void MasonGain_CountsTheLoopsThroughANodeThatIsBothSourceAndSink()
    {
        var graph = new SignalFlowGraph(1);
        graph.AddEdge(0, 0, 0.5);

        Assert.Equal(2, graph.MasonGain(0, 0), 12);
    }

    // The gain from s to t is x_t in the node equations x = A^T x + e_s, solved here by elimination.
    [Fact]
    public void MasonGain_MatchesTheNodeEquationsForEveryPair()
    {
        (int From, int To, double Gain)[] edges =
        [
            (0, 1, 0.5), (1, 2, 0.3), (2, 0, 0.4), (2, 2, 0.2),
            (1, 3, 0.7), (3, 1, -0.6), (3, 3, 0.1), (0, 3, 0.25),
        ];
        var graph = new SignalFlowGraph(4);
        foreach (var (from, to, gain) in edges)
        {
            graph.AddEdge(from, to, gain);
        }

        for (var source = 0; source < 4; source++)
        {
            var expected = SolveNodeEquations(edges, 4, source);
            for (var sink = 0; sink < 4; sink++)
            {
                Assert.Equal(expected[sink], graph.MasonGain(source, sink), 12);
            }
        }
    }

    private static double[] SolveNodeEquations((int From, int To, double Gain)[] edges, int count, int source)
    {
        var rows = new double[count, count + 1];
        for (var node = 0; node < count; node++)
        {
            rows[node, node] = 1;
        }

        rows[source, count] = 1;
        foreach (var (from, to, gain) in edges)
        {
            rows[to, from] -= gain;
        }

        for (var pivot = 0; pivot < count; pivot++)
        {
            for (var row = 0; row < count; row++)
            {
                var factor = row == pivot ? 0 : rows[row, pivot] / rows[pivot, pivot];
                for (var column = 0; column <= count; column++)
                {
                    rows[row, column] -= factor * rows[pivot, column];
                }
            }
        }

        return [.. Enumerable.Range(0, count).Select(node => rows[node, count] / rows[node, node])];
    }
}
