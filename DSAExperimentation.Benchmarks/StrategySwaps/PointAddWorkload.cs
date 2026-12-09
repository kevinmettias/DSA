namespace DSAExperimentation.Benchmarks.StrategySwaps;

// A seeded sequence and one seeded step per position - a point addition, then a range query (program S). Built while
// the workload is made, outside any timed call.
internal sealed class PointAddWorkload(int[] values, (int Index, int Delta)[] additions, (int Left, int Right)[] queries)
{
    private const int Seed = 307;
    private const int LargestValue = 1_000;

    public int[] Values { get; } = values;

    public (int Index, int Delta)[] Additions { get; } = additions;

    public (int Left, int Right)[] Queries { get; } = queries;

    public static PointAddWorkload Build(int length)
    {
        var random = new Random(Seed);
        var values = Enumerable.Range(0, length).Select(_ => random.Next(LargestValue)).ToArray();
        var additions = Enumerable.Range(0, length).Select(_ => (random.Next(length), random.Next(LargestValue))).ToArray();
        var queries = Enumerable.Range(0, length).Select(_ => RangeOf(random, length)).ToArray();

        return new(values, additions, queries);
    }

    // Two seeded positions, ordered.
    private static (int Left, int Right) RangeOf(Random random, int length)
    {
        var (first, second) = (random.Next(length), random.Next(length));

        return (Math.Min(first, second), Math.Max(first, second));
    }
}
