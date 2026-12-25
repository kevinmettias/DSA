using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// An operation-count script over a contiguous allocator (the review of 2026-12-09, its §6E), its requests from one to a
// longest length: the most calls any one request, and any one release, made on the counting component injected into it.
internal static class ContiguousSteps
{
    private const int Steps = 20_000;

    public static StepMaxima MostCalls(IContiguousAllocator allocator, CallCounter counter, int seed, int longest)
    {
        var script = new StepScript(seed);
        var maxima = new StepMaxima();

        for (var step = 0; step < Steps; step++)
        {
            var kind = script.KindOfStep();
            var before = counter.Snapshot();
            Take(allocator, script, kind, longest);
            maxima.Record(kind, counter.Since(before));
        }

        return maxima;
    }

    private static void Take(IContiguousAllocator allocator, StepScript script, StepKind kind, int longest)
    {
        if (kind == StepKind.Release)
        {
            var (start, length) = script.TakeHeld();
            allocator.TryRelease(start, length);

            return;
        }

        var requested = script.RequestLength(longest);

        if (allocator.TryAllocate(requested, out var granted))
        {
            script.Hold(granted, requested);
        }
    }
}
