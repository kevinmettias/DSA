using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding;
using DSAExperimentation.Relations.Graphs.Folding;
using DSAExperimentation.Tests.Recursion.Recurrences.Fixtures;

namespace DSAExperimentation.Tests.Recursion.Recurrences;

// A fold run as a recurrence against DagFold's own recursion, over random acyclic graphs whose edges go to lower
// numbers. The algebra writes down what it combined, in order, so a child missed, repeated or out of place shows.
public sealed partial class RecurrenceFoldTests
{
    private const int Seed = 4711;
    private const int GraphCount = 60;
    private const int MostVertices = 9;

    [Fact]
    public void Fold_RandomGraphs_GivesWhatDagFoldGives()
    {
        foreach (var dag in RandomDags())
        {
            var root = dag.Count - 1;

            Assert.Equal(
                DagFold.Fold<Dag, int, ListChildren<int>, Written, string>(dag, root, default),
                RecurrenceFold.Fold<Dag, int, ListChildren<int>, Written, string>(dag, root, default));
        }
    }

    // Every evaluator of recurrences evaluates a fold. The edges go down, so ascending order is enough.
    [Fact]
    public void Replay_UnderEveryEvaluator_GivesWhatDagFoldGives()
    {
        foreach (var dag in RandomDags())
        {
            var fold = new FoldRecurrence<Dag, int, ListChildren<int>, Written, string>(dag, default);
            string[] expected =
            [
                .. Enumerable.Range(0, dag.Count).Select(root => DagFold.Fold<Dag, int, ListChildren<int>, Written, string>(dag, root, default)),
            ];

            Assert.Equal(expected, Tabulation.Fill(dag.Count, fold));
            Assert.Equal(expected[^1], RollingTabulation.Fill(dag.Count, dag.Count, fold));
            Assert.Equal(expected[^1], DenseMemoizer.Memoize(dag.Count - 1, dag.Count, fold));
        }
    }

    [Fact]
    public void Fold_ASharedDescendant_IsCombinedOnce()
    {
        var diamond = new Dag([[], [0], [0], [1, 2]]);
        var counted = new CountedRecurrence<int, string>(new FoldRecurrence<Dag, int, ListChildren<int>, Written, string>(diamond, default));

        var folded = Memoizer.Memoize(3, counted);

        Assert.Equal("3(1(0())2(0()))", folded);
        Assert.Equal(4, counted.Calls);
    }

    private static IEnumerable<Dag> RandomDags()
    {
        var random = new Random(Seed);

        for (var graph = 0; graph < GraphCount; graph++)
        {
            yield return new([
                .. Enumerable.Range(0, random.Next(1, MostVertices)).Select(vertex =>
                    Enumerable.Range(0, vertex).Where(_ => random.Next(3) == 0).OrderBy(_ => random.Next()).ToList()),
            ]);
        }
    }

    private readonly struct Dag(List<int>[] children) : IDagSuccessors<int, ListChildren<int>>
    {
        public int Count => children.Length;

        public ListChildren<int> Successors(int vertex) => new(children[vertex]);
    }

    private readonly struct Written : IFoldAlgebra<int, string>
    {
        public string Empty => string.Empty;

        public string Combine(int node, ReadOnlySpan<string> children) => $"{node}({string.Concat(children)})";
    }
}
