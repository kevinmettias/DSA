using System.Reflection;
using System.Runtime.CompilerServices;

namespace DSAExperimentation.Benchmarks;

// A structure's retained size (ARCHITECTURE 21.14): the managed heap a prepared benchmark holds through one of its
// fields and through nothing else - what the collector frees once that field lets go. BenchmarkDotNet's allocated bytes
// count what a timed call allocates, its garbage included; this counts what stays. The heap is read after full,
// blocking collections on each side of clearing the field, so a part the field shares with another field, the workload
// or a static counts for neither: a use-only twin's arm field reads what that arm adds to the workload every arm shares.
// The collections must block - GetTotalMemory's own forced collection read the climb's two arrays 600 to 936 bytes
// short, and non-blocking ones freed almost nothing - while compacting as well changed no reading. Clearing is one-way:
// a value read back to restore the field would keep it reachable, so each reading takes an owner prepared for it alone.
// Another thread allocating between the two collections counts as held or freed heap, so the reading is the median of
// several.
internal static class RetainedSize
{
    private const int Readings = 5;

    // Reflection builds a field's accessor over its first few writes; this many happen before the first collection.
    private const int WarmingWrites = 3;

    /// <summary>The median, over several freshly prepared owners, of the bytes the collector frees when one field is cleared.</summary>
    /// <param name="prepare">Makes an owner of the field, prepared as the reading should see it; called once a reading.</param>
    /// <param name="field">An instance field of the owners' type.</param>
    /// <param name="readings">How many owners to read, at least one.</param>
    /// <returns>The median of the readings' freed bytes.</returns>
    public static long ExclusiveBytes(Func<object> prepare, FieldInfo field, int readings = Readings)
    {
        ArgumentNullException.ThrowIfNull(prepare);
        ArgumentNullException.ThrowIfNull(field);
        ArgumentOutOfRangeException.ThrowIfLessThan(readings, 1);
        var freed = new long[readings];

        for (var reading = 0; reading < readings; reading++)
        {
            freed[reading] = FreedOnClearing(prepare(), field);
        }

        Array.Sort(freed);

        return freed[readings / 2];
    }

    // One reading: the heap after blocking collections, then the field cleared and the heap after more. C# evaluates the
    // left operand first, so the first reading precedes the clearing.
    private static long FreedOnClearing(object owner, FieldInfo field)
    {
        var cleared = Readied(owner, field);

        return HeapAfterCollection() - HeapAfterClearing(owner, field, cleared);
    }

    // The value the field clears to, made before the first reading so its box counts on both sides, and the field's
    // setter warmed so whatever reflection caches on its first writes is made before then too.
    private static object? Readied(object owner, FieldInfo field)
    {
        WarmSetter(owner, field);

        return ClearedValueOf(field.FieldType);
    }

    // Writes the field's own value back. Not inlined, so the value read here is unreachable once it returns.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static void WarmSetter(object owner, FieldInfo field)
    {
        for (var write = 0; write < WarmingWrites; write++)
        {
            field.SetValue(owner, field.GetValue(owner));
        }
    }

    // A reference field clears to null, a struct field to its default.
    private static object? ClearedValueOf(Type type)
    {
        if (type.IsValueType)
        {
            return RuntimeHelpers.GetUninitializedObject(type);
        }

        return null;
    }

    // The field cleared, and the heap after blocking collections. The owner stays reachable through the reading, or
    // everything it holds would count as freed, and so does the cleared value's box, made before the first reading.
    private static long HeapAfterClearing(object owner, FieldInfo field, object? cleared)
    {
        field.SetValue(owner, cleared);
        var heap = HeapAfterCollection();
        GC.KeepAlive(owner);
        GC.KeepAlive(cleared);

        return heap;
    }

    // The heap's live bytes after a full, blocking collection, the finalizers it found run, and another.
    private static long HeapAfterCollection()
    {
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
        GC.WaitForPendingFinalizers();
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);

        return GC.GetTotalMemory(forceFullCollection: false);
    }
}
