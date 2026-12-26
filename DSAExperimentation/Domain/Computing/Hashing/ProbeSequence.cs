namespace DSAExperimentation.Domain.Computing.Hashing;

// Double hashing: probe i of an item lands at first + i * step. Two hashes stand for as many as a structure asks for, and a
// Bloom filter loses nothing measurable by it (Kirsch and Mitzenmacher, 2006). The step is odd, so that in a table whose
// length is a power of two no two of an item's probes meet before every place has been visited.
/// <summary>The places that one item hashes to, a place for each probe.</summary>
public readonly struct ProbeSequence
{
    private readonly uint _step;

    private ProbeSequence(uint hash, uint step) => (Hash, _step) = (hash, step);

    /// <summary>The item's own hash, from which every place follows.</summary>
    public uint Hash { get; }

    /// <summary>Finds an item's probe sequence.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="item">The item.</param>
    /// <returns>The sequence, which is the same in every process.</returns>
    public static ProbeSequence Of<T>(T item)
    {
        var hash = StableHash.Of(item);

        return new(hash, StepOf(hash));
    }

    /// <summary>Finds the place of one probe in a table.</summary>
    /// <param name="probe">Which probe, from 0 on.</param>
    /// <param name="places">The number of places in the table, at least 1.</param>
    /// <returns>The place, from 0 to <paramref name="places"/> minus 1.</returns>
    public int At(int probe, int places) => (int)((Hash + ((uint)probe * _step)) % (uint)places);

    private static uint StepOf(uint hash)
    {
        hash ^= hash >> 16;
        hash *= 0x7FEB352D;
        hash ^= hash >> 15;

        return hash | 1u;
    }
}
