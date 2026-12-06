using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using BipartiteCheckOperations = DSAExperimentation.Algorithms.Graphs.Bipartiteness.BipartiteCheck;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Bipartiteness;

// The review's equivalence/constraint posture on the bipartite question: on seeded undirected graphs -
// up to seven nodes, random edges, disconnected components - the coloring check must agree with an
// exhaustive search over every two-coloring. The reference shares no traversal with the checker: it
// tries all 2^n colorings of the adjacency matrix and asks whether any one colors both ends of every
// edge differently.
public sealed partial class BipartiteCheckDifferentialTests
{
    private const int TrialCount = 200;

    [Fact]
    public void IsBipartite_AgreesWithTheExhaustiveColouring()
    {
        var random = new Random(246810);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var graph = RandomGraph(random);

            Assert.Equal(
                IsBipartiteByExhaustion(graph.Adjacency, graph.Nodes.Length),
                BipartiteCheckOperations.IsBipartite<TestNode, TestTopology, ListChildren<TestNode>>(graph.Nodes));
        }
    }

    private static Graph RandomGraph(Random random)
    {
        var nodes = new TestNode[random.Next(0, 8)];
        var adjacency = new bool[nodes.Length, nodes.Length];

        for (var node = 0; node < nodes.Length; node++)
        {
            nodes[node] = new TestNode(node.ToString());
        }

        for (var first = 0; first < nodes.Length; first++)
        {
            for (var second = first + 1; second < nodes.Length; second++)
            {
                if (random.Next(3) == 0)
                {
                    nodes[first].Children.Add(nodes[second]);
                    nodes[second].Children.Add(nodes[first]);
                    adjacency[first, second] = true;
                }
            }
        }

        return new Graph(nodes, adjacency);
    }

    private static bool IsBipartiteByExhaustion(bool[,] adjacency, int nodeCount)
    {
        for (var coloring = 0; coloring < 1 << nodeCount; coloring++)
        {
            if (IsColoringValid(coloring, adjacency, nodeCount))
            {
                return true;
            }
        }

        return nodeCount == 0;
    }

    private static bool IsColoringValid(int coloring, bool[,] adjacency, int nodeCount)
    {
        for (var first = 0; first < nodeCount; first++)
        {
            for (var second = first + 1; second < nodeCount; second++)
            {
                if (adjacency[first, second] && ((coloring >> first) & 1) == ((coloring >> second) & 1))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private sealed record Graph(TestNode[] Nodes, bool[,] Adjacency);
}
