namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One seeded step per position of a sequence of zeros - a range addition, then a range sum (program S). Built while
// the workload is made, outside any timed call.
internal sealed class RangeAddWorkload(int length, (int Left, int Right, long Delta)[] additions, (int Left, int Right)[] queries)
{
    private const int Seed = 370;
    private const int LargestDelta = 1_000;

    public int Length { get; } = length;

    public (int Left, int Right, long Delta)[] Additions { get; } = additions;

    public (int Left, int Right)[] Queries { get; } = queries;

    public static RangeAddWorkload Build(int length)
    {
        var random = new Random(Seed);
        var additions = Enumerable.Range(0, length).Select(_ => RangeOf(random, length)).Select(range => (range.Left, range.Right, (long)random.Next(1, LargestDelta))).ToArray();
        var queries = Enumerable.Range(0, length).Select(_ => RangeOf(random, length)).ToArray();

        return new(length, additions, queries);
    }

    // Two seeded positions, ordered.
    private static (int Left, int Right) RangeOf(Random random, int length)
    {
        var (first, second) = (random.Next(length), random.Next(length));

        return (Math.Min(first, second), Math.Max(first, second));
    }
}
