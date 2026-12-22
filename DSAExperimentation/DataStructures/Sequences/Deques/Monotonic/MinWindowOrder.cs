using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;

// The window's minimum: a resident is dominated by an arriving key at most as large.
/// <summary>The window-minimum order: an arriving key dominates every resident no smaller than it.</summary>
public readonly struct MinWindowOrder<Key> : IWindowOrder<Key>, ITotalOrder<Key>
    where Key : IComparable<Key>
{
    public static bool IsDominatedBy(Key resident, Key arriving) => arriving.CompareTo(resident) <= 0;

    /// <inheritdoc/>
    public static bool LessThanOrEqual(Key left, Key right) => left.CompareTo(right) <= 0;
}
