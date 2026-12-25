using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Editing;
using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Orderings;

// The law of IOnlineOrder, for the order that sorts afresh and for the one that moves only what it has to: every child
// comes before its parents after each edit, and an edit is refused exactly when a sort of the whole graph would fail.
public sealed class OnlineOrderTests
{
    private const int Vertices = 14;
    private const int Edits = 1_500;

    public static TheoryData<string> Orders => ["sorted afresh", "shifted"];

    [Theory]
    [MemberData(nameof(Orders))]
    public void TryRestore_RandomEdges_KeepsChildrenFirstAndRefusesExactlyTheCycles(string name)
    {
        var random = new Random(20261225);
        var graph = Unconnected(Make(name), Vertices);
        var edges = new List<int>[Vertices];
        var refused = 0;

        for (var vertex = 0; vertex < Vertices; vertex++)
        {
            edges[vertex] = [];
        }

        for (var edit = 0; edit < Edits; edit++)
        {
            int[] edited = random.GetItems(Enumerable.Range(0, Vertices).ToArray(), random.Next(1, 4)).Distinct().ToArray();
            var before = edges.ToArray();
            RowEdit[] edits = [.. edited.Select(vertex => new RowEdit(vertex, 0, before[vertex].Count, [.. RandomRow(random)]))];

            foreach (var row in edits)
            {
                edges[row.Vertex] = [.. row.Added];
            }

            var places = Enumerable.Range(0, Vertices).Select(graph.PlaceOf).ToArray();
            var isAcyclic = TopologicalSort.TrySort<ListedRows, DenseRangeVertices, int, ListChildren<int>>(
                new(edges), new(Vertices), out _);

            Assert.Equal(isAcyclic, graph.TryEdit(edits));

            if (!isAcyclic)
            {
                refused++;
                edges = before;
                Assert.Equal(places, Enumerable.Range(0, Vertices).Select(graph.PlaceOf));
            }

            Assert.Equal(Enumerable.Range(0, Vertices), Enumerable.Range(0, Vertices).Select(graph.PlaceOf).Order());
            Assert.All(Enumerable.Range(0, Vertices), parent =>
                Assert.All(edges[parent], child => Assert.True(graph.PlaceOf(child) < graph.PlaceOf(parent))));
        }

        Assert.InRange(refused, Edits / 10, Edits - (Edits / 10));
    }

    // Vertices 0 to 9 hold one another in a line, 0 at the bottom. The new edge makes 3 the parent of 6, which it was above:
    // the line is cut between them first, so only the places from 3 to 6 are concerned.
    [Fact]
    public void ShiftedOrder_AnEdgeTheWrongWay_MovesOnlyWhatStandsBetweenItsEnds()
    {
        var graph = Unconnected(new ShiftedOrder(), 10);

        foreach (var vertex in new[] { 1, 2, 3, 5, 6, 7, 8, 9 })
        {
            Assert.True(graph.TryReplaceChildren(vertex, vertex - 1));
        }

        Assert.True(graph.TryEdit(RowEdit.Insert(3, 1, 6)));

        // 6 with what it holds, 5 and 4, goes below 3; of what is above 3 nothing stood under 6 but 3 itself.
        Assert.Equal([0, 1, 2, 6, 3, 4, 5, 7, 8, 9], Enumerable.Range(0, 10).Select(graph.PlaceOf));
    }

    // 0 gets the child 1 and 1 the child 3 in one call, while 2 is above 0 already. When the first of the two edges is dealt
    // with, 3 still stands after 1, on the wrong side. Moving it along at that point would hand its place to 0, past 2.
    [Fact]
    public void ShiftedOrder_EdgesThatArriveTogether_AreTakenOneAfterTheOther()
    {
        var graph = Unconnected(new ShiftedOrder(), 4);

        Assert.True(graph.TryReplaceChildren(2, 0));
        Assert.True(graph.TryEdit(RowEdit.Insert(0, 0, 1), RowEdit.Insert(1, 0, 3)));

        Assert.Equal([3, 1, 0, 2], Enumerable.Range(0, 4).OrderBy(graph.PlaceOf));
    }

    [Theory]
    [MemberData(nameof(Orders))]
    public void Append_GivesTheLastPlace(string name)
    {
        IOnlineOrder order = Make(name);

        for (var vertex = 0; vertex < 5; vertex++)
        {
            order.Append();
            Assert.Equal(vertex + 1, order.Count);
            Assert.Equal(vertex, order.PlaceOf(vertex));
        }
    }

    private static IOnlineOrder Make(string name) => name == "shifted" ? new ShiftedOrder() : new ResortedOrder();

    private static EditableDag Unconnected(IOnlineOrder order, int count)
    {
        var graph = new EditableDag(order);

        for (var vertex = 0; vertex < count; vertex++)
        {
            graph.AddVertex();
        }

        return graph;
    }

    private static List<int> RandomRow(Random random) =>
        [.. Enumerable.Range(0, random.Next(4)).Select(_ => random.Next(Vertices))];

    private readonly struct ListedRows(List<int>[] rows) : ISuccessors<int, ListChildren<int>>
    {
        public ListChildren<int> Successors(int vertex) => new(rows[vertex]);
    }
}
