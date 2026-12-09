using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The dynamic rectangle experiment's loop (program S): each step adds its delta and then totals its rectangle,
// through the contract, generic in the query.
internal static class RectangleQueryRun
{
    public static int[] Of<TQuery>(TQuery totals, RectangleQueryWorkload workload)
        where TQuery : IPointAddRectangleQuery<int>
    {
        var answers = new int[workload.Rectangles.Length];

        for (var step = 0; step < answers.Length; step++)
        {
            var (row, column, delta) = workload.Deltas[step];
            totals.Add(row, column, delta);
            var (top, left, bottom, right) = workload.Rectangles[step];
            answers[step] = totals.Query(top, left, bottom, right);
        }

        return answers;
    }
}
