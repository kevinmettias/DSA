using DSAExperimentation.Relations.Graphs.Acyclic.Editing;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Folding.Maintenance;

// The law of IMaintainedFold: whatever has happened to the graph, a result is what folding it afresh gives. The answers
// expected here are worked out from plain lists, so that the fold which folds afresh is under test as well.
public abstract class MaintainedFoldContractTests<TFold>
    where TFold : IMaintainedFold<long>
{
    private const int Rounds = 1_500;
    private const int FirstVertices = 6;
    private const int LargestOwnValue = 5;

    // Edits of one or several rows, new vertices and new values of a vertex come in any order, and between two questions
    // there may be any number of them. Each question asks for one vertex, so a schedule that repairs only what it needs
    // is left with the rest.
    [Fact]
    public void ResultAt_AfterAnyChanges_IsWhatTheGraphGivesNow()
    {
        var random = new Random(20261225);
        var graph = new EditableDag();
        var ownValues = new List<long>();
        var edited = 0;

        for (var vertex = 0; vertex < FirstVertices; vertex++)
        {
            AddVertex(random, graph, ownValues);
        }

        var fold = Create(graph, vertex => ownValues[vertex]);

        for (var round = 0; round < Rounds; round++)
        {
            switch (random.Next(8))
            {
                case 0 when graph.Count < 24:
                    AddVertex(random, graph, ownValues);
                    break;
                case 1 or 2:
                    var changed = random.Next(graph.Count);
                    ownValues[changed] = random.Next(-LargestOwnValue, LargestOwnValue + 1);
                    fold.Refresh(changed);
                    break;
                case 3 or 4 or 5:
                    edited += graph.TryEdit(RandomEdits(random, graph)) ? 1 : 0;
                    break;
                default:
                    var asked = random.Next(graph.Count);
                    Assert.Equal(Afresh(graph, ownValues, asked), fold.ResultAt(asked));
                    break;
            }
        }

        Assert.InRange(edited, Rounds / 10, Rounds);
        Assert.All(Enumerable.Range(0, graph.Count), vertex => Assert.Equal(Afresh(graph, ownValues, vertex), fold.ResultAt(vertex)));
    }

    // A result that depended on a slot being empty has to change when something comes to stand there.
    [Fact]
    public void ResultAt_AfterAnEmptyRowIsFilled_CountsWhatStandsThereNow()
    {
        var graph = new EditableDag();
        var (leaf, middle) = (graph.AddVertex(), graph.AddVertex());
        var root = graph.AddVertex(middle);
        var fold = Create(graph, _ => 1);

        Assert.Equal(2, fold.ResultAt(root));
        Assert.True(graph.TryReplaceChildren(middle, leaf));
        Assert.Equal(3, fold.ResultAt(root));
        Assert.True(graph.TryReplaceChildren(middle));
        Assert.Equal(2, fold.ResultAt(root));
    }

    // The new child has the result the old one had, so the parent comes out the same. It must be the new one that it listens
    // to from then on, and no longer the old one.
    [Fact]
    public void ResultAt_AfterAChildIsReplacedByAnEqualOne_FollowsTheNewChild()
    {
        long[] ownValues = [4, 4, 10];
        var graph = new EditableDag();
        var (old, successor) = (graph.AddVertex(), graph.AddVertex());
        var parent = graph.AddVertex(old);
        var fold = Create(graph, vertex => ownValues[vertex]);

        Assert.Equal(14, fold.ResultAt(parent));
        Assert.True(graph.TryEdit(RowEdit.Set(parent, 0, successor)));
        Assert.Equal(14, fold.ResultAt(parent));

        ownValues[successor] = 5;
        fold.Refresh(successor);
        Assert.Equal(15, fold.ResultAt(parent));

        ownValues[old] = 100;
        fold.Refresh(old);
        Assert.Equal(15, fold.ResultAt(parent));
    }

    // Parent and child change places. Each edge alone would close a cycle with the other, so there is no moment between the
    // two at which the results could be brought up to date.
    [Fact]
    public void ResultAt_AfterTwoVerticesChangePlaces_FollowsTheNewOrder()
    {
        long[] ownValues = [1, 10, 100];
        var graph = new EditableDag();
        var bottom = graph.AddVertex();
        var lower = graph.AddVertex(bottom);
        var upper = graph.AddVertex(lower);
        var fold = Create(graph, vertex => ownValues[vertex]);

        Assert.Equal([1, 11, 111], new[] { bottom, lower, upper }.Select(fold.ResultAt));
        Assert.True(graph.TryEdit(RowEdit.Set(lower, 0, upper), RowEdit.Set(upper, 0, bottom)));
        Assert.Equal([1, 111, 101], new[] { bottom, lower, upper }.Select(fold.ResultAt));
    }

    [Fact]
    public void ResultAt_AChildInSeveralSlots_CountsForEach()
    {
        long[] ownValues = [3, 0];
        var graph = new EditableDag();
        var child = graph.AddVertex();
        var parent = graph.AddVertex(child, child, child);
        var fold = Create(graph, vertex => ownValues[vertex]);

        Assert.Equal(9, fold.ResultAt(parent));
        ownValues[child] = 5;
        fold.Refresh(child);
        Assert.Equal(15, fold.ResultAt(parent));
        Assert.True(graph.TryEdit(RowEdit.Remove(parent, 1)));
        Assert.Equal(10, fold.ResultAt(parent));
    }

    // Whoever is told of one row can already ask for a result that all rows of the call have a part in, whether they began to
    // listen before the fold did or after it.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ResultAt_AskedWhileAnEditIsTold_IsWhatTheGraphGivesNow(bool listensFirst)
    {
        var graph = new EditableDag();
        int[] vertices = [graph.AddVertex(), graph.AddVertex(), graph.AddVertex()];
        var (leaf, middle, root) = (vertices[0], vertices[1], vertices[2]);
        var heard = new List<string>();
        TFold? fold = default;

        if (listensFirst)
        {
            graph.Changed += Ask;
        }

        fold = Create(graph, _ => 1);
        Assert.Equal([1, 1, 1], vertices.Select(fold.ResultAt));

        if (!listensFirst)
        {
            graph.Changed += Ask;
        }

        Assert.True(graph.TryEdit(RowEdit.Insert(middle, 0, leaf), RowEdit.Insert(root, 0, middle)));
        Assert.Equal([$"{middle}: 1 2 3", $"{root}: 1 2 3"], heard);
        Assert.Equal([1, 2, 3], vertices.Select(fold.ResultAt));

        void Ask(RowChange change) => heard.Add($"{change.Vertex}: {string.Join(' ', vertices.Select(fold!.ResultAt))}");
    }

    // An edit made by whoever is told of the last one is a call of its own, and the fold follows both.
    [Fact]
    public void ResultAt_AfterAnEditMadeWhileOneIsTold_FollowsBoth()
    {
        var graph = new EditableDag();
        var (leaf, middle, root) = (graph.AddVertex(), graph.AddVertex(), graph.AddVertex());
        var fold = Create(graph, _ => 1);
        Assert.Equal(1, fold.ResultAt(root));
        graph.Changed += change =>
        {
            if (change.Vertex == middle)
            {
                Assert.True(graph.TryEdit(RowEdit.Insert(root, 0, middle)));
                Assert.Equal(3, fold.ResultAt(root));
            }
        };

        Assert.True(graph.TryEdit(RowEdit.Insert(middle, 0, leaf)));
        Assert.Equal(3, fold.ResultAt(root));
    }

    protected abstract TFold Create(EditableDag graph, Func<int, long> ownValue);

    private static void AddVertex(Random random, EditableDag graph, List<long> ownValues)
    {
        ownValues.Add(random.Next(-LargestOwnValue, LargestOwnValue + 1));
        graph.AddVertex([.. Enumerable.Range(0, graph.Count == 0 ? 0 : random.Next(4)).Select(_ => random.Next(graph.Count))]);
    }

    private static RowEdit[] RandomEdits(Random random, EditableDag graph) =>
    [
        .. Enumerable.Range(0, random.Next(1, 3)).Select(_ => random.Next(graph.Count)).Distinct().Select(vertex =>
        {
            var start = random.Next(graph.RowOf(vertex).Count + 1);
            var removed = random.Next(graph.RowOf(vertex).Count - start + 1);

            return new RowEdit(vertex, start, removed, [.. Enumerable.Range(0, random.Next(3)).Select(_ => random.Next(graph.Count))]);
        }),
    ];

    private static long Afresh(EditableDag graph, List<long> ownValues, int vertex) =>
        ownValues[vertex] + graph.RowOf(vertex).Sum(child => Afresh(graph, ownValues, child));
}
