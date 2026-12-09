using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The range-add experiment's loop (program S): each step's addition and then its sum, through the contract, generic
// in the structure.
internal static class RangeAddRun
{
    public static long[] Of<TRanges>(TRanges ranges, RangeAddWorkload workload)
        where TRanges : IRangeAddRangeQuery<long>
    {
        var answers = new long[workload.Queries.Length];

        for (var step = 0; step < answers.Length; step++)
        {
            var (left, right, delta) = workload.Additions[step];
            ranges.RangeAdd(left, right, delta);
            answers[step] = ranges.Query(workload.Queries[step].Left, workload.Queries[step].Right);
        }

        return answers;
    }
}
