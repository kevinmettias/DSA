using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The point-add experiment's loop (program S): each step's addition and then its range query, through the contract,
// generic in the structure. Sums of a thousand values over a thousand steps stay well inside an int.
internal static class PointAddRun
{
    public static int[] Of<TSums>(TSums sums, PointAddWorkload workload)
        where TSums : IPointAddRangeQuery<int>
    {
        var answers = new int[workload.Queries.Length];

        for (var step = 0; step < answers.Length; step++)
        {
            sums.Add(workload.Additions[step].Index, workload.Additions[step].Delta);
            answers[step] = sums.Query(workload.Queries[step].Left, workload.Queries[step].Right);
        }

        return answers;
    }
}
