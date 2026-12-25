namespace DSAExperimentation.Transitions.Allocation.Arenas;

// The consumer generational arenas are measured under (program S): an entity store's churn - entities spawned and
// despawned, one live entity read and rewritten every step through its handle - written once against IGenerationalArena
// and run unchanged over the arena with each slot allocator, the dense arena and the free-list arena. The answer is a
// checksum of every value read, which the arms must agree on because handles name values, not slots.
/// <summary>Readings of an entity churn script that rely on the arena contract alone.</summary>
public static class ArenaReadings
{
    /// <summary>The sum of every value read, the script replayed in order.</summary>
    /// <typeparam name="TArena">The arena, empty, which the script runs against.</typeparam>
    /// <param name="arena">The arena.</param>
    /// <param name="script">
    /// Each step: a value to spawn, or no value to despawn the live entity the pick names; then the live entity the pick
    /// names is read and its value advanced by one.
    /// </param>
    /// <returns>The sum of the values read.</returns>
    public static long ChecksumOf<TArena>(TArena arena, IReadOnlyList<(int? Value, int Pick)> script)
        where TArena : IGenerationalArena<int>
    {
        ArgumentNullException.ThrowIfNull(script);
        var live = new List<ArenaHandle>();
        var checksum = 0L;

        foreach (var (value, pick) in script)
        {
            Step(arena, live, value, pick);

            if (live.Count > 0)
            {
                checksum += Touch(arena, live[pick % live.Count]);
            }
        }

        return checksum;
    }

    // Spawns the value, or despawns the picked entity by swapping the last handle into its place.
    private static void Step<TArena>(TArena arena, List<ArenaHandle> live, int? value, int pick)
        where TArena : IGenerationalArena<int>
    {
        if (value is { } spawned)
        {
            arena.TryInsert(spawned, out var handle);
            live.Add(handle);
            return;
        }

        if (live.Count == 0)
        {
            return;
        }

        var victim = pick % live.Count;
        arena.Remove(live[victim]);
        live[victim] = live[^1];
        live.RemoveAt(live.Count - 1);
    }

    // Reads the entity's value and writes it back one larger.
    private static int Touch<TArena>(TArena arena, ArenaHandle handle)
        where TArena : IGenerationalArena<int>
    {
        arena.TryGet(handle, out var value);
        arena.TrySet(handle, value + 1);
        return value;
    }
}
