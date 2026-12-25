using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One seeded rooted tree laid out as a pre-order tour, and one node pair per node, drawn after the tree from the same
// generator (program S): the workload the lowest-common-ancestor experiment and its use-only twin share. Built while
// the workload is made, outside any timed call.
internal sealed class AncestryWorkload(PreOrderTour tour, (int First, int Second)[] pairs)
{
    private const int Seed = 1483;

    public PreOrderTour Tour { get; } = tour;

    public (int First, int Second)[] Pairs { get; } = pairs;

    public static AncestryWorkload Build(RootedTreeShape shape, int nodes)
    {
        var random = new Random(Seed);
        int[] parents = [-1, .. Enumerable.Range(1, nodes - 1).Select(node => ParentOf(shape, node, random))];
        var tree = ParentArrayTree.Build(parents);
        var tour = PreOrderTour.Build(tree[0], tree.Length);
        (int First, int Second)[] pairs = [.. Enumerable.Range(0, nodes).Select(_ => (random.Next(nodes), random.Next(nodes)))];

        return new(tour, pairs);
    }

    // A node's parent: the node before it on a chain, a uniformly drawn earlier node otherwise.
    private static int ParentOf(RootedTreeShape shape, int node, Random random)
    {
        if (shape == RootedTreeShape.Chain)
        {
            return node - 1;
        }

        return random.Next(node);
    }
}
