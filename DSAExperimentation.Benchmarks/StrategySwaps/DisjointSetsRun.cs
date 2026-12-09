using DSAExperimentation.DataStructures.Capabilities.Partitions;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Forests;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The disjoint-sets experiment's one loop (program S): each union followed by its query, the answers kept in
// order. Of runs it through the contract, generic in the implementation; Direct runs the same loop written against
// DisjointSet itself, so the two rows over DisjointSet differ only by the contract's dispatch.
internal static class DisjointSetsRun
{
    public static bool[] Of<TSets>(TSets sets, DisjointSetsWorkload workload)
        where TSets : IDisjointSets
    {
        var answers = new bool[workload.Queries.Length];

        for (var step = 0; step < answers.Length; step++)
        {
            sets.Union(workload.Unions[step].First, workload.Unions[step].Second);
            answers[step] = sets.IsConnected(workload.Queries[step].First, workload.Queries[step].Second);
        }

        return answers;
    }

    public static bool[] Direct(DisjointSet sets, DisjointSetsWorkload workload)
    {
        var answers = new bool[workload.Queries.Length];

        for (var step = 0; step < answers.Length; step++)
        {
            sets.Union(workload.Unions[step].First, workload.Unions[step].Second);
            answers[step] = sets.IsConnected(workload.Queries[step].First, workload.Queries[step].Second);
        }

        return answers;
    }
}
