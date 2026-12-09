namespace DSAExperimentation.Benchmarks.StrategySwaps;

// A deterministic script of insertions and removals for the queue and stack experiments (program S): three steps
// in five insert the next value, the others remove, so the structure grows while it churns. A non-negative step is
// the value to insert and -1 a removal. Built while the workload is made, outside any timed call.
internal static class InsertRemoveScript
{
    public const int Removal = -1;

    private const int Seed = 2026;

    public static int[] Build(int length)
    {
        var random = new Random(Seed);

        return [.. Enumerable.Range(0, length).Select(step => random.Next(5) < 3 ? step : Removal)];
    }
}
