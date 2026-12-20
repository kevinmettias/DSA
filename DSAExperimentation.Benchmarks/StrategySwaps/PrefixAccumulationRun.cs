using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The fixed-sequence range-query loop (program S): each seeded query through the contract, generic in the range
// structure.
internal static class PrefixAccumulationRun
{
    public static int[] Of<TQuery>(TQuery query, PrefixAccumulationWorkload workload)
        where TQuery : IRangeQuery<int>
    {
        var answers = new int[workload.Queries.Length];

        for (var step = 0; step < answers.Length; step++)
        {
            answers[step] = query.Query(workload.Queries[step].Left, workload.Queries[step].Right);
        }

        return answers;
    }
}
