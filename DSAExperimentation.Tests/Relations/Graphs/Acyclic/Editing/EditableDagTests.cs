using DSAExperimentation.Relations.Graphs.Acyclic.Editing;
using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Editing;

public sealed class EditableDagTests
{
    // Several edits at a time, checked against rows kept in plain lists: the children in order, the parents with their
    // slots, and nothing changed by a call that is refused.
    [Fact]
    public void TryEdit_RandomEdits_KeepsTheRowsAndBothEndsOfEveryEdge()
    {
        const int Vertices = 12;
        var random = new Random(20261225);
        var graph = new EditableDag();
        var rows = new List<List<int>>();
        var (made, refused) = (0, 0);

        for (var vertex = 0; vertex < Vertices; vertex++)
        {
            int[] row = vertex == 0 ? [] : [.. Enumerable.Range(0, random.Next(4)).Select(_ => random.Next(vertex))];
            Assert.Equal(vertex, graph.AddVertex(row));
            rows.Add([.. row]);
        }

        for (var round = 0; round < 3_000; round++)
        {
            var vertices = Enumerable.Range(0, Vertices).ToArray();
            random.Shuffle(vertices);
            RowEdit[] edits = [.. vertices.Take(random.Next(1, 4)).Select(vertex => RandomEdit(random, vertex, rows[vertex].Count, Vertices))];
            var after = rows.Select(row => row.ToList()).ToList();

            foreach (var edit in edits)
            {
                after[edit.Vertex].RemoveRange(edit.Start, edit.RemovedCount);
                after[edit.Vertex].InsertRange(edit.Start, edit.Added);
            }

            if (graph.TryEdit(edits))
            {
                rows = after;
                made++;
            }
            else
            {
                Assert.True(HasCycle(after));
                refused++;
            }

            for (var vertex = 0; vertex < Vertices; vertex++)
            {
                Assert.Equal(rows[vertex], graph.RowOf(vertex));
                Assert.Equal(SlotsHolding(rows, vertex), SlotsHolding(graph, vertex));
            }
        }

        Assert.InRange(made, 300, 2_700);
        Assert.InRange(refused, 300, 2_700);
    }

    // The parent and the child change places. Whichever of the two edges is turned first, the other would close a cycle.
    [Fact]
    public void TryEdit_AnExchangeThroughACycle_IsMadeAsOne()
    {
        var graph = new EditableDag();
        var child = graph.AddVertex();
        var parent = graph.AddVertex(child);

        Assert.False(graph.TryReplaceChildren(child, parent));
        Assert.True(graph.TryEdit(new(child, 0, 0, [parent]), new(parent, 0, 1, [])));
        Assert.Equal([parent], graph.RowOf(child));
        Assert.Empty(graph.RowOf(parent));
        Assert.True(graph.PlaceOf(parent) < graph.PlaceOf(child));
    }

    [Fact]
    public void TryReplaceChildren_AVertexUnderItself_IsRefused()
    {
        var graph = new EditableDag();
        var vertex = graph.AddVertex();

        Assert.False(graph.TryReplaceChildren(vertex, vertex));
        Assert.Empty(graph.RowOf(vertex));
        Assert.Equal(0, graph.ParentsOf(vertex).Count);
    }

    // What is told is the part of the row that differs, and nothing is told of a call that is refused.
    [Fact]
    public void Changed_TellsTheRunThatDiffers()
    {
        var graph = new EditableDag();
        int[] leaves = [graph.AddVertex(), graph.AddVertex(), graph.AddVertex(), graph.AddVertex()];
        var root = graph.AddVertex(leaves);
        var heard = new List<RowChange>();
        graph.Changed += heard.Add;

        Assert.True(graph.TryReplaceChildren(root, leaves[0], leaves[2], leaves[2], leaves[3]));
        Assert.False(graph.TryReplaceChildren(leaves[0], root));
        Assert.True(graph.TryReplaceChildren(root, leaves[0], leaves[3]));
        var added = graph.AddVertex(root);

        Assert.Equal(
            [(root, 1, "1", "2"), (root, 1, "2 2", ""), (added, 0, "", $"{root}")],
            heard.Select(change => (change.Vertex, change.Start, string.Join(' ', change.Removed), string.Join(' ', change.Added))));
    }

    // First all rows to whoever keeps results, and only then the first of them to anyone else.
    [Fact]
    public void Noted_ComesForEveryRow_BeforeChangedComesForAny()
    {
        var graph = new EditableDag();
        var (leaf, middle, root) = (graph.AddVertex(), graph.AddVertex(), graph.AddVertex());
        var heard = new List<string>();
        graph.Changed += change => heard.Add($"changed {change.Vertex}");
        graph.Noted += change => heard.Add($"noted {change.Vertex}");

        Assert.True(graph.TryEdit(RowEdit.Insert(middle, 0, leaf), RowEdit.Insert(root, 0, middle)));
        Assert.False(graph.TryEdit(RowEdit.Insert(leaf, 0, root)));

        Assert.Equal([$"noted {middle}", $"noted {root}", $"changed {middle}", $"changed {root}"], heard);
    }

    // In a row of equal children, the part that is the same at the front must not be counted again from the back.
    [Fact]
    public void TryReplaceChildren_ARepeatedChildComesAndGoes_IsOneSlotEachTime()
    {
        var graph = new EditableDag();
        var leaf = graph.AddVertex();
        var root = graph.AddVertex(leaf, leaf);

        Assert.True(graph.TryReplaceChildren(root, leaf));
        Assert.Equal([leaf], graph.RowOf(root));
        Assert.True(graph.TryReplaceChildren(root, leaf, leaf, leaf));
        Assert.Equal([leaf, leaf, leaf], graph.RowOf(root));
        Assert.Equal(3, graph.ParentsOf(leaf).Count);
    }

    // The first edit is a good one, and it is not made either.
    [Fact]
    public void TryEdit_OneOfTheEditsGoesPastItsRow_MakesNoneOfThem()
    {
        var graph = new EditableDag();
        var leaf = graph.AddVertex();
        var root = graph.AddVertex(leaf);
        var other = graph.AddVertex(leaf);

        Assert.Throws<ArgumentException>(() => graph.TryEdit(RowEdit.Insert(other, 1, root), RowEdit.Remove(root, 1)));
        Assert.Equal([leaf], graph.RowOf(other));
        Assert.Equal([leaf], graph.RowOf(root));
    }

    [Fact]
    public void Edits_ThatMakeNoSense_AreRefusedWithAnException()
    {
        var graph = new EditableDag();
        var leaf = graph.AddVertex();
        var root = graph.AddVertex(leaf);

        Assert.Throws<ArgumentOutOfRangeException>(() => graph.AddVertex(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => graph.TryReplaceChildren(root, -1));
        Assert.Throws<ArgumentOutOfRangeException>(() => graph.TryReplaceChildren(5));
        Assert.Throws<ArgumentException>(() => graph.TryEdit(RowEdit.Set(root, 0, leaf), RowEdit.Remove(root, 0)));
        Assert.Throws<ArgumentException>(() => graph.TryEdit(RowEdit.Set(root, 1, leaf)));
        Assert.Throws<ArgumentException>(() => graph.TryEdit(new RowEdit(root, -1, 1, [])));
        Assert.Equal(2, graph.Count);
        Assert.Equal([leaf], graph.RowOf(root));

        var used = new ShiftedOrder();
        used.Append();
        Assert.Throws<ArgumentException>(() => new EditableDag(used));
    }

    private static RowEdit RandomEdit(Random random, int vertex, int rowLength, int vertices)
    {
        var start = random.Next(rowLength + 1);
        var removed = random.Next(rowLength - start + 1);

        return new(vertex, start, removed, [.. Enumerable.Range(0, random.Next(3)).Select(_ => random.Next(vertices))]);
    }

    private static bool HasCycle(List<List<int>> rows)
    {
        var done = new HashSet<int>();

        while (Enumerable.Range(0, rows.Count).Where(vertex => !done.Contains(vertex) && rows[vertex].All(done.Contains)).ToArray()
            is { Length: > 0 } free)
        {
            done.UnionWith(free);
        }

        return done.Count < rows.Count;
    }

    private static (int Vertex, int Slot)[] SlotsHolding(List<List<int>> rows, int child) =>
    [
        .. rows.SelectMany((row, vertex) => row.Select((held, slot) => (Held: held, Vertex: vertex, Slot: slot)))
            .Where(entry => entry.Held == child).Select(entry => (entry.Vertex, entry.Slot)).Order(),
    ];

    private static (int Vertex, int Slot)[] SlotsHolding(EditableDag graph, int child)
    {
        var parents = graph.ParentsOf(child);

        return [.. Enumerable.Range(0, parents.Count).Select(parents.At).Order()];
    }
}
