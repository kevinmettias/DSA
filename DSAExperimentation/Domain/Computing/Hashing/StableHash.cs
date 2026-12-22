using System.Globalization;

namespace DSAExperimentation.Domain.Computing.Hashing;

/// <summary>Process-independent FNV-1a hashing for probabilistic structures.</summary>
public static class StableHash
{
    /// <summary>Hashes any value by its invariant text with the process-independent FNV-1a comparer.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value to hash.</param>
    /// <returns>A deterministic 32-bit hash.</returns>
    public static uint Of<T>(T value)
    {
        var text = value is IFormattable formattable
            ? formattable.ToString(null, CultureInfo.InvariantCulture) ?? string.Empty
            : value?.ToString() ?? string.Empty;
        var hash = unchecked((uint)ProcessIndependentStringComparer.Instance.GetHashCode(text));
        hash ^= hash >> 16;
        hash *= 0x7FEB352D;
        hash ^= hash >> 15;
        hash *= 0x846CA68B;
        hash ^= hash >> 16;
        return hash;
    }

    /// <summary>A second deterministic hash derived by mixing the first, always odd.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="value">The value to hash.</param>
    /// <returns>An odd 32-bit secondary hash.</returns>
    public static uint Secondary<T>(T value)
    {
        var hash = Of(value);
        hash ^= hash >> 16;
        hash *= 0x7FEB352D;
        hash ^= hash >> 15;
        return hash | 1u;
    }
}
