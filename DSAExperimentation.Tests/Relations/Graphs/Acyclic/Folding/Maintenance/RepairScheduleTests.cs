using DSAExperimentation.Relations.Graphs.Acyclic.Editing;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding.Maintenance;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Folding.Maintenance;

// The law of IRepairSchedule, seen by a settler that repairs nothing and keeps account: a vertex is settled only while it is
// stale and none of its children is, and afterwards nothing below the asked vertex is stale.
public sealed class RepairScheduleTests
{
    [Fact]
    public void PushInOrder_RandomChanges_SettlesEveryStaleVertexAfterItsChildren() => CheckLaw(new PushInOrder(), leavesTheRest: false);

    [Fact]
    public void PullOnDemand_RandomChanges_SettlesWhatIsBelowTheAskedVertexAfterItsChildren() =>
        CheckLaw(new PullOnDemand(), leavesTheRest: true);

    private static void CheckLaw(IRepairSchedule schedule, bool leavesTheRest)
    {
        var random = new Random(20261225);
        var graph = new EditableDag();

        for (var vertex = 0; vertex < 15; vertex++)
        {
            graph.AddVertex([.. Enumerable.Range(0, vertex == 0 ? 0 : random.Next(4)).Select(_ => random.Next(vertex))]);
        }

        var settler = new Account(schedule, graph, random);
        var left = 0;

        for (var round = 0; round < 1_000; round++)
        {
            for (var change = random.Next(4); change > 0; change--)
            {
                settler.MakeStale(random.Next(graph.Count));
            }

            var edited = random.Next(graph.Count);

            if (graph.TryReplaceChildren(edited, [.. Enumerable.Range(0, random.Next(4)).Select(_ => random.Next(graph.Count))]))
            {
                settler.MakeStale(edited);
            }

            var asked = random.Next(graph.Count);
            schedule.Settle(graph, asked, settler);

            Assert.DoesNotContain(Below(graph, asked), settler.Stale.Contains);
            left += settler.Stale.Count;
        }

        Assert.Equal(leavesTheRest, left > 0);
    }

    private static HashSet<int> Below(EditableDag graph, int vertex) =>
        [vertex, .. graph.RowOf(vertex).SelectMany(child => Below(graph, child))];

    private sealed class Account(IRepairSchedule schedule, EditableDag graph, Random random) : IVertexSettler
    {
        public HashSet<int> Stale { get; } = [];

        public void MakeStale(int vertex)
        {
            Stale.Add(vertex);
            schedule.Stale(graph, vertex);
        }

        // Half of the vertices come out different, and their parents are told.
        public void Settle(int vertex)
        {
            Assert.DoesNotContain(Below(graph, vertex).Where(below => below != vertex), Stale.Contains);
            Assert.True(Stale.Remove(vertex));

            if (random.Next(2) == 0)
            {
                return;
            }

            var parents = graph.ParentsOf(vertex);

            for (var index = 0; index < parents.Count; index++)
            {
                MakeStale(parents.Get(index));
            }
        }
    }
}
