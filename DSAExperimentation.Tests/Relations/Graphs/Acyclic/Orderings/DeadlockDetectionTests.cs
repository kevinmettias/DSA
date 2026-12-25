using DSAExperimentation.Relations.Graphs.Acyclic.Orderings;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Orderings;

public sealed class DeadlockDetectionTests
{
    [Fact]
    public void HasDeadlock_InARowOfWaitingProcesses_IsFoundOnlyWhenItCloses()
    {
        const int Processes = 50_000;
        var row = Enumerable.Range(1, Processes - 1).Select(process => (process - 1, process)).ToArray();

        Assert.False(DeadlockDetection.HasDeadlock(Processes, row));
        Assert.True(DeadlockDetection.HasDeadlock(Processes, [.. row, (Processes - 1, Processes / 2)]));
    }

    // A process in a circle can be reached from itself.
    [Fact]
    public void HasDeadlock_OnRandomGraphs_IsThatSomethingWaitsForItself()
    {
        var random = new Random(20261224);

        for (var graph = 0; graph < 500; graph++)
        {
            var nodeCount = random.Next(1, 8);
            var edges = Enumerable.Range(0, random.Next(nodeCount + 3)).Select(_ => (From: random.Next(nodeCount), To: random.Next(nodeCount))).ToArray();
            var ways = edges.ToHashSet();

            for (var round = 0; round < nodeCount; round++)
            {
                ways.UnionWith(ways.SelectMany(way => edges.Where(edge => edge.From == way.To).Select(edge => (way.From, edge.To))).ToArray());
            }

            Assert.Equal(ways.Any(way => way.From == way.To), DeadlockDetection.HasDeadlock(nodeCount, edges));
        }
    }
}
