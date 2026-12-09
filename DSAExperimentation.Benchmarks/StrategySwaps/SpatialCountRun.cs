using DSAExperimentation.DataStructures.Capabilities.Spatial;

namespace DSAExperimentation.Benchmarks.StrategySwaps;

// The range-counting experiment's loop (program S): each point added and then its step's rectangle counted, through
// the contract, generic in the counter.
internal static class SpatialCountRun
{
    public static int[] Of<TPoints>(TPoints counts, SpatialCountWorkload workload)
        where TPoints : IPointRectangleCounts
    {
        var answers = new int[workload.Points.Length];

        for (var step = 0; step < answers.Length; step++)
        {
            counts.Add(workload.Points[step].X, workload.Points[step].Y);
            var (minX, minY, maxX, maxY) = workload.Rectangles[step];
            answers[step] = counts.CountIn(minX, minY, maxX, maxY);
        }

        return answers;
    }
}
