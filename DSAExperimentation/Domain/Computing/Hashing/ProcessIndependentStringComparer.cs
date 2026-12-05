namespace DSAExperimentation.Domain.Computing.Hashing;

// A string's equals-and-hash pair whose hash is a written-out function of the text, so it is the same
// in every process: .NET's own string hash is seeded afresh in each process, which makes a hash
// table's bucket layout, and the order a walk over it yields entries, differ between two runs that
// built the same seeded workload (ARCHITECTURE 21.5). Equality is StringComparer.Ordinal's exactly,
// so every lookup answers what the default comparer answers; only the bucket an entry is filed under
// changes, and it changes the same way everywhere. The hash is 32-bit FNV-1a over the string's UTF-16
// code units, stated here rather than delegated to the platform.
/// <summary>An ordinal string comparer whose hash is a specified function of the text, the same in every process.</summary>
public sealed class ProcessIndependentStringComparer : IEqualityComparer<string>
{
    // FNV-1a's 32-bit parameters: the offset basis and the prime, both published with the function.
    private const uint OffsetBasis = 2166136261;
    private const uint Prime = 16777619;

    /// <summary>The one instance, which holds no state; a caller may pass it wherever an equality comparer is taken.</summary>
    public static ProcessIndependentStringComparer Instance { get; } = new();

    private ProcessIndependentStringComparer()
    {
    }

    /// <summary>Compares two strings by their UTF-16 code units, exactly as <see cref="StringComparer.Ordinal"/> does.</summary>
    /// <param name="x">One string, or null.</param>
    /// <param name="y">The other string, or null.</param>
    /// <returns>True when both are null or hold the same code units in the same order; otherwise false.</returns>
    public bool Equals(string? x, string? y) => string.Equals(x, y, StringComparison.Ordinal);

    /// <summary>Hashes a string with 32-bit FNV-1a over its UTF-16 code units.</summary>
    /// <param name="obj">The string to hash.</param>
    /// <returns>The same value in every process and runtime for the same text.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null.</exception>
    public int GetHashCode(string obj)
    {
        ArgumentNullException.ThrowIfNull(obj);

        var hash = OffsetBasis;

        foreach (var unit in obj)
        {
            hash ^= (uint)unit;
            hash *= Prime;
        }

        return unchecked((int)hash);
    }
}
