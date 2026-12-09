namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One script of unions, each followed by one connectivity query, deterministic from its parameters (program S).
// Built while the workload is made, outside any timed call.
internal sealed class DisjointSetsWorkload(int count, (int First, int Second)[] unions, (int First, int Second)[] queries)
{
    private const int Seed = 2026;

    public int Count { get; } = count;

    public (int First, int Second)[] Unions { get; } = unions;

    public (int First, int Second)[] Queries { get; } = queries;

    public static DisjointSetsWorkload Build(UnionScript script, int count)
    {
        if (script == UnionScript.Chain)
        {
            return new(count, [.. Enumerable.Range(0, count - 1).Select(e => (e + 1, e))], [.. Enumerable.Range(1, count - 1).Select(e => (0, e))]);
        }

        var random = new Random(Seed);
        var unions = Enumerable.Range(0, count - 1).Select(_ => (random.Next(count), random.Next(count))).ToArray();
        var queries = Enumerable.Range(0, count - 1).Select(_ => (random.Next(count), random.Next(count))).ToArray();

        return new(count, unions, queries);
    }
}
