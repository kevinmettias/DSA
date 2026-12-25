using DSAExperimentation.Relations.Graphs.Reachability;

namespace DSAExperimentation.Tests.Relations.Graphs.Reachability;

public sealed class ReachingDefinitionsTests
{
    // The example of the chapter on reaching definitions in Aho, Lam, Sethi and Ullman's Compilers. The first block sets i, j
    // and a (definitions 1, 2 and 3), the second i and j (4 and 5), the third a (6) and the last i (7); the second goes to the
    // third or past it to the last, which goes back to the second. Each definition ends the others of its variable.
    [Fact]
    public void Analyze_OfTheTextbookLoop_GivesItsSets()
    {
        (int, int)[] edges = [(0, 1), (1, 2), (1, 3), (2, 3), (3, 1)];

        var leaving = ReachingDefinitions.Analyze(
            4, edges, [[1, 2, 3], [4, 5], [6], [7]], [[4, 5, 6, 7], [1, 2, 7], [3], [1, 4]]);

        Assert.Equal([1, 2, 3], leaving[0].Order());
        Assert.Equal([3, 4, 5, 6], leaving[1].Order());
        Assert.Equal([4, 5, 6], leaving[2].Order());
        Assert.Equal([3, 5, 6, 7], leaving[3].Order());
    }

    // A definition reaches the end of a node when some way leads there from where it was made past no node that kills it.
    [Fact]
    public void Analyze_OnRandomGraphs_FollowsEveryWay()
    {
        var random = new Random(20261224);

        for (var graph = 0; graph < 300; graph++)
        {
            var nodeCount = random.Next(1, 8);
            var edges = Enumerable.Range(0, random.Next(2 * nodeCount)).Select(_ => (From: random.Next(nodeCount), To: random.Next(nodeCount))).ToArray();
            var made = Enumerable.Range(0, nodeCount).Select(node => new[] { 100 + node }).ToArray();
            var killed = Enumerable.Range(0, nodeCount)
                .Select(node => Enumerable.Range(100, nodeCount).Where(definition => definition != 100 + node && random.Next(3) == 0).ToArray())
                .ToArray();

            var leaving = ReachingDefinitions.Analyze(nodeCount, edges, made, killed);

            for (var start = 0; start < nodeCount; start++)
            {
                var definition = 100 + start;
                var reached = new HashSet<int> { start };

                for (var round = 0; round < nodeCount; round++)
                {
                    reached.UnionWith(
                        edges.Where(edge => reached.Contains(edge.From) && !killed[edge.To].Contains(definition)).Select(edge => edge.To).ToArray());
                }

                Assert.Equal(reached.Order(), Enumerable.Range(0, nodeCount).Where(node => leaving[node].Contains(definition)));
            }
        }
    }
}
