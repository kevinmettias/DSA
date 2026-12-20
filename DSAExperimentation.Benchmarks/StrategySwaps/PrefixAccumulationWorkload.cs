namespace DSAExperimentation.Benchmarks.StrategySwaps;

// A seeded fixed sequence and one seeded range per query (program S), built outside the timed region.
internal sealed class PrefixAccumulationWorkload(int[] values, (int Left, int Right)[] queries)
{
    private const int Seed = 309;
    private const int LargestValue = 1_000;

    public int[] Values { get; } = values;

    public (int Left, int Right)[] Queries { get; } = queries;

    public static PrefixAccumulationWorkload Build(int length)
    {
        var random = new Random(Seed);
        var values = Enumerable.Range(0, length).Select(_ => random.Next(LargestValue)).ToArray();
        var queries = Enumerable.Range(0, length).Select(_ => RangeOf(random, length)).ToArray();

        return new(values, queries);
    }

    private static (int Left, int Right) RangeOf(Random random, int length)
    {
        var (first, second) = (random.Next(length), random.Next(length));

        return (Math.Min(first, second), Math.Max(first, second));
    }
}
