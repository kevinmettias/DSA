using DSAExperimentation.Transitions.Allocation;

namespace DSAExperimentation.Tests.Transitions.Allocation;

// An operation-count script over a smallest-free allocator (the review of 2026-12-09, its §6E): the most calls any one
// allocation, and any one release, made on the counting component injected into it.
internal static class SmallestFreeSteps
{
    private const int Steps = 20_000;

    public static StepMaxima MostCalls(IAllocator<int> allocator, CallCounter counter, int seed)
    {
        var script = new StepScript(seed);
        var maxima = new StepMaxima();

        for (var step = 0; step < Steps; step++)
        {
            var kind = script.KindOfStep();
            var before = counter.Snapshot();
            Take(allocator, script, kind);
            maxima.Record(kind, counter.Since(before));
        }

        return maxima;
    }

    private static void Take(IAllocator<int> allocator, StepScript script, StepKind kind)
    {
        if (kind == StepKind.Release)
        {
            allocator.TryRelease(script.TakeHeld().Start);

            return;
        }

        allocator.TryAllocate(out var number);
        script.Hold(number, 1);
    }
}
