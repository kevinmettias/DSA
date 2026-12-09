using DSAExperimentation.DataStructures.Capabilities.Partitions;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The keyed disjoint-sets experiment's one loop (program S): each union followed by its query, the answers kept in
// order, through the contract, generic in the implementation.
internal static class KeyedDisjointSetsRun
{
    public static bool[] Of<TSets>(TSets sets, KeyedDisjointSetsWorkload workload)
        where TSets : IKeyedDisjointSets<string>
    {
        var answers = new bool[workload.Queries.Length];

        for (var step = 0; step < answers.Length; step++)
        {
            sets.TryUnion(workload.Unions[step].First, workload.Unions[step].Second);
            answers[step] = sets.IsConnected(workload.Queries[step].First, workload.Queries[step].Second);
        }

        return answers;
    }
}
