namespace DSAExperimentation.Tests.Transitions.Allocation;

// The most calls of each operation any one allocation, and any one release, made on a counting test double over an
// operation-count script (the review of 2026-12-09, its §6E).
internal sealed class StepMaxima
{
    public Dictionary<string, int> Allocation { get; } = new(StringComparer.Ordinal);

    public Dictionary<string, int> Release { get; } = new(StringComparer.Ordinal);

    public void Record(StepKind kind, Dictionary<string, int> calls)
    {
        var maxima = kind == StepKind.Release ? Release : Allocation;

        foreach (var (operation, count) in calls)
        {
            maxima[operation] = Math.Max(maxima.GetValueOrDefault(operation), count);
        }
    }
}
