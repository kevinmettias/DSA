using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The common-prefix experiment's loop (program S): every pair's longest common prefix, in order, through the
// contract, generic in the queries.
internal static class CommonPrefixRun
{
    public static int[] Of<TQueries>(TQueries queries, CommonPrefixWorkload workload)
        where TQueries : ICommonPrefixQueries
    {
        var answers = new int[workload.Pairs.Length];

        for (var index = 0; index < answers.Length; index++)
        {
            answers[index] = queries.LongestCommonPrefix(workload.Pairs[index].First, workload.Pairs[index].Second);
        }

        return answers;
    }
}
