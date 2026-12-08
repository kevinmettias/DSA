namespace DSAExperimentation.Tests.DataStructures.Sequences.Linked.Fixtures;

// What one object takes on the heap, read off the thread's allocation count: the least of a few
// passes, so the first can JIT the factory and noise charged to one pass - plausibly a recompilation -
// cannot inflate the answer, the way SegmentTreeTests reads its arenas.
internal static class Allocations
{
    private const int Passes = 3;

    public static long BytesOf(Func<object> make)
    {
        var allocated = long.MaxValue;

        for (var pass = 0; pass < Passes; pass++)
        {
            var before = GC.GetAllocatedBytesForCurrentThread();
            var made = make();
            allocated = Math.Min(allocated, GC.GetAllocatedBytesForCurrentThread() - before);
            GC.KeepAlive(made);
        }

        return allocated;
    }
}
