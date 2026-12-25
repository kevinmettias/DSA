using DSAExperimentation.Relations.Graphs.Acyclic.Forests;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Positional;
using DSAExperimentation.Relations.Graphs.Acyclic.Positional;
using DSAExperimentation.Relations.Graphs.Positional;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Positional;

// The chain from a directed graph to a right-to-left binary tree, counted and compared (Program Y, proof A):
// seven structures, each taking the one before it and adding one condition. Counting every graph on four
// labelled vertices shows what each condition rules out, and the one-step configuration that takes five of them
// together agrees with the chain on every tree they both accept.
public sealed partial class PositionalTreeChainTests
{
    private const int Vertices = 4;
    private const int OrderedPairs = Vertices * (Vertices - 1);

    // Each count is known apart from this code. 2^12 is the graphs themselves: each ordered pair of distinct
    // vertices is an edge or is not. 543 is the number of acyclic directed graphs on four labelled vertices
    // (OEIS A003024; all four counts were also produced by the same enumeration written in Python on
    // 2026-12-24, apart from this code). 125 is
    // (n + 1)^(n - 1) = 5^3, the forests of rooted trees on n labelled vertices. 64 is n^(n - 1) = 4^3, the
    // rooted labelled trees. 60 is 64 less the four stars whose root holds all three other vertices, one for
    // each vertex that can be that root.
    private const int GraphCount = 1 << OrderedPairs;
    private const int AcyclicCount = 543;
    private const int ForestCount = 125;
    private const int RootedTreeCount = 64;
    private const int BinaryTreeCount = 60;

    // Naming the sides rules nothing out above, because a vertex's children are numbered 0, 1, 2 there and no
    // tree that passes the limit of two can hold a position above 1. Placing the same trees' edges at positions
    // drawn from 0, 1 and 2 is what the step answers for. Of the 1,320 placements the graph itself allows - 3^3
    // for each of the 64 trees, less the ones putting two children of a vertex at one position - 1,296 hold no
    // third child, which is 1,320 less the four stars at six placements each, and 336 of those use the two sides
    // alone: 4! x 14, the labelled binary trees on four vertices, 14 being the fourth Catalan number. These
    // three were also produced by a Python enumeration written apart from this code on 2026-12-24.
    private const int PositionedTreeCount = 1320;
    private const int PositionedBinaryCount = 1296;
    private const int SidedCount = 336;
    private const int Positions = 3;

    [Fact]
    public void TheChain_RulesOutOneThingAtEachStep()
    {
        var satisfied = EveryGraphOnFourVertices().Select(StepsSatisfiedBy).ToList();

        Assert.Equal(
            [GraphCount, AcyclicCount, ForestCount, RootedTreeCount, BinaryTreeCount],
            Enumerable.Range(1, 5).Select(step => satisfied.Count(steps => steps >= step)));
    }

    // Keeping the step before it is how a step reaches what it does not check, and reading it is how it answers
    // for the conditions below its own: the root a rooted tree found is the root the last step reports, and the
    // graph the first step was made from is the one the last step reads its slots from.
    [Fact]
    public void EachStep_KeepsAndReadsTheOneBeforeIt()
    {
        var graph = new PositionalGraph(3, [(0, 1, 0), (0, 2, 1)]);
        var dag = new PositionalDag(graph);
        var forest = new PositionalForest(dag);
        var rooted = new PositionalRootedTree(forest);
        var binary = new PositionalBinaryTree(rooted);
        var sided = new PositionalSidedBinaryTree(binary);
        var ordered = new PositionalRightToLeftBinaryTree(sided);

        Assert.Same(dag, forest.Dag);
        Assert.Same(forest, rooted.Forest);
        Assert.Same(rooted, binary.RootedTree);
        Assert.Same(binary, sided.BinaryTree);
        Assert.Same(sided, ordered.Tree);
        Assert.Same(graph, ordered.Tree.Dag.Graph);
        Assert.Equal(rooted.Root, ordered.Root);
        Assert.Equal(0, forest.ParentOf(2));
        Assert.Equal(2, sided.RightOf(0));
    }

    [Fact]
    public void TheChain_AndTheOneStepConfiguration_AgreeOnEveryBinaryTree()
    {
        var trees = EveryGraphOnFourVertices().Where(graph => StepsSatisfiedBy(graph) > 4).ToList();

        Assert.Equal(BinaryTreeCount, trees.Count);

        foreach (var graph in trees)
        {
            var dag = new PositionalDag(graph);
            var chained = new PositionalRightToLeftBinaryTree(new PositionalSidedBinaryTree(
                new PositionalBinaryTree(new PositionalRootedTree(new PositionalForest(dag)))));
            var configured = new PositionalDagAsRightToLeftBinaryTree(dag);

            Assert.Equal(configured.Root, chained.Root);

            for (var vertex = 0; vertex < Vertices; vertex++)
            {
                var theirs = configured.Successors(vertex);
                var ours = chained.Successors(vertex);

                Assert.Equal(
                    Enumerable.Range(0, theirs.Count).Select(theirs.Get),
                    Enumerable.Range(0, ours.Count).Select(ours.Get));
            }
        }
    }

    // The step from a forest to a rooted tree takes a parent step, so a counting one can stand in for a forest:
    // what the step needs is one parent or none for each of the vertices, and this one has no graph behind it at
    // all, so a question about an edge or a position could not be answered. It is asked once per vertex.
    [Fact]
    public void TheRootedTreeStep_AsksEachVertexForItsParentOnce()
    {
        var parents = new CountingParents([-1, 0, 0, 1]);

        Assert.Equal(0, TreeShapeCheck.RootOfParents(Vertices, parents, nameof(parents)));
        Assert.Equal([1, 1, 1, 1], parents.Questions);
    }

    [Fact]
    public void NamingTheSides_RulesOutEveryPositionNoSideHas()
    {
        var satisfied = EveryPositionedTreeOnFourVertices().Select(StepsSatisfiedBy).ToList();

        Assert.Equal(PositionedTreeCount, satisfied.Count);
        Assert.Equal(
            [PositionedBinaryCount, SidedCount],
            Enumerable.Range(5, 2).Select(step => satisfied.Count(steps => steps >= step)));
    }

    // Every loop-free directed graph on four labelled vertices: each of the twelve ordered pairs of distinct
    // vertices is an edge or is not. A vertex's out-edges are numbered 0, 1, 2 in the order of their targets, so
    // every graph is a legal positional graph and no count below the named sides depends on the numbering.
    private static IEnumerable<PositionalGraph> EveryGraphOnFourVertices() => EveryEdgeSetOnFourVertices().Select(GraphOf);

    // Every rooted tree on four labelled vertices, its three edges placed at positions drawn from 0, 1 and 2 in
    // every way: 3^3 placements each, of which the graph refuses the ones that put two children of one vertex at
    // the same position, since a position is a child's place among its siblings.
    private static IEnumerable<PositionalGraph> EveryPositionedTreeOnFourVertices()
    {
        var trees = EveryEdgeSetOnFourVertices().Where(edges => StepsSatisfiedBy(GraphOf(edges)) > 3).ToList();

        foreach (var edges in trees)
        {
            var placements = Enumerable.Repeat(Positions, edges.Count).Aggregate(1, (all, each) => all * each);

            for (var placement = 0; placement < placements; placement++)
            {
                var placed = PlacedOrNull(edges, placement);

                if (placed is not null)
                {
                    yield return placed;
                }
            }
        }
    }

    // One placement of a tree's edges, read off the digits of a number in base three, or null where it puts two
    // children of one vertex at the same position, which the graph itself refuses.
    private static PositionalGraph? PlacedOrNull(List<(int Parent, int Child)> edges, int placement)
    {
        var digits = new int[edges.Count];
        var rest = placement;

        for (var index = 0; index < digits.Length; index++)
        {
            digits[index] = rest % Positions;
            rest /= Positions;
        }

        try
        {
            return new PositionalGraph(Vertices, [.. edges.Select((edge, index) => (edge.Parent, edge.Child, digits[index]))]);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    // Every subset of the twelve ordered pairs of distinct vertices, as the edges it holds.
    private static IEnumerable<List<(int Parent, int Child)>> EveryEdgeSetOnFourVertices()
    {
        var pairs = (from parent in Enumerable.Range(0, Vertices)
                     from child in Enumerable.Range(0, Vertices)
                     where parent != child
                     select (Parent: parent, Child: child)).ToList();

        for (var subset = 0; subset < GraphCount; subset++)
        {
            yield return pairs.Where((pair, index) => (subset & (1 << index)) != 0).ToList();
        }
    }

    // The edges as a positional graph, each vertex's children numbered in the order of their targets.
    private static PositionalGraph GraphOf(List<(int Parent, int Child)> edges) =>
        new(Vertices, [.. edges.Select(edge => (edge.Parent, edge.Child, edges.Count(other => other.Parent == edge.Parent && other.Child < edge.Child)))]);

    // How many steps of the chain a graph satisfies, from one for being a graph at all. Each step answers a
    // refusal by throwing, which is the only answer it has, so the count is read by catching it.
    private static int StepsSatisfiedBy(PositionalGraph graph)
    {
        var steps = 1;

        try
        {
            var dag = new PositionalDag(graph);
            steps++;

            var forest = new PositionalForest(dag);
            steps++;

            var rooted = new PositionalRootedTree(forest);
            steps++;

            var binary = new PositionalBinaryTree(rooted);
            steps++;

            _ = new PositionalSidedBinaryTree(binary);
            steps++;
        }
        catch (ArgumentException)
        {
            // The step that refused is the one this graph does not reach; the count above says which.
        }

        return steps;
    }

    // A parent step over a plain array of parents, counting what it is asked for. -1 is a vertex no edge reaches,
    // which the step reads as the end of a chain.
    private sealed class CountingParents(int[] parentOf) : IParentStep<int>
    {
        public int[] Questions { get; } = new int[parentOf.Length];

        public bool TryNext(int vertex, out int next)
        {
            Questions[vertex]++;
            next = parentOf[vertex];

            return next >= 0;
        }
    }
}
