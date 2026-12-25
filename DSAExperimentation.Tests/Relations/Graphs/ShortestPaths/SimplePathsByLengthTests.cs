using DSAExperimentation.Relations.Graphs.ShortestPaths;

namespace DSAExperimentation.Tests.Relations.Graphs.ShortestPaths;

// Held to the list of every simple path, found by trying every vertex next. The graphs have several edges between two
// vertices, of which the lightest counts.
public sealed class SimplePathsByLengthTests
{
    private const int Seed = 20261225;
    private const int Trials = 400;

    [Fact]
    public void Shortest_RandomGraphs_ListsTheFirstOfAllSimplePathsByLength()
    {
        var random = new Random(Seed);
        var cutShort = 0;

        for (var trial = 0; trial < Trials; trial++)
        {
            var count = random.Next(1, 8);
            var edges = Enumerable.Range(0, random.Next(0, 40))
                .Select(_ => (From: random.Next(count), To: random.Next(count), Weight: random.Next(0, 6)))
                .ToArray();
            var asked = random.Next(0, 9);
            var all = AllPaths(count, edges, 0, count - 1);

            var found = SimplePathsByLength.Shortest(count, edges, 0, count - 1, asked);

            Assert.Equal(all.Values.Order().Take(asked), found.Select(path => path.Length));
            Assert.All(found, path => Assert.Equal(all[string.Join(' ', path.Path)], path.Length));
            Assert.Equal(found.Count, found.Select(path => string.Join(' ', path.Path)).Distinct().Count());
            cutShort += all.Count > asked && asked > 2 ? 1 : 0;
        }

        Assert.InRange(cutShort, Trials / 20, Trials);
    }

    [Fact]
    public void Shortest_ANegativeWeight_IsRefused() =>
        Assert.Throws<ArgumentException>(() => SimplePathsByLength.Shortest(2, [(0, 1, -1)], 0, 1, 1));

    private static Dictionary<string, int> AllPaths(int count, (int From, int To, int Weight)[] edges, int source, int target)
    {
        var all = new Dictionary<string, int>();
        Extend([source], 0);
        return all;

        void Extend(List<int> path, int length)
        {
            if (path[^1] == target)
            {
                all.Add(string.Join(' ', path), length);
                return;
            }

            for (var next = 0; next < count; next++)
            {
                var weights = edges.Where(edge => edge.From == path[^1] && edge.To == next).Select(edge => edge.Weight).ToArray();

                if (weights.Length > 0 && !path.Contains(next))
                {
                    Extend([.. path, next], length + weights.Min());
                }
            }
        }
    }
}
