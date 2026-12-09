namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The disjoint-sets experiment's script over word keys (program S): DisjointSetsWorkload's unions and queries with
// each element named by a word, so a keyed partition pays for hashing or comparing keys as a keyed caller does.
// Built while the workload is made, outside any timed call.
internal sealed class KeyedDisjointSetsWorkload(string[] keys, (string First, string Second)[] unions, (string First, string Second)[] queries)
{
    public string[] Keys { get; } = keys;

    public (string First, string Second)[] Unions { get; } = unions;

    public (string First, string Second)[] Queries { get; } = queries;

    public static KeyedDisjointSetsWorkload Build(UnionScript script, int count)
    {
        var elements = DisjointSetsWorkload.Build(script, count);
        string[] keys = [.. Enumerable.Range(0, count).Select(element => $"w{element}")];

        return new(
            keys,
            [.. elements.Unions.Select(union => (keys[union.First], keys[union.Second]))],
            [.. elements.Queries.Select(query => (keys[query.First], keys[query.Second]))]);
    }
}
