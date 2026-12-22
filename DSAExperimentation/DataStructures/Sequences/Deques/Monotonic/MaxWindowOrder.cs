using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.DataStructures.Sequences.Deques.Monotonic;

// The window's maximum: a resident is dominated by an arriving key at least as large.
/// <summary>The window-maximum order: an arriving key dominates every resident no larger than it.</summary>
public readonly struct MaxWindowOrder<Key> : IWindowOrder<Key>, ITotalOrder<Key>
    where Key : IComparable<Key>
{
    public static bool IsDominatedBy(Key resident, Key arriving) => arriving.CompareTo(resident) >= 0;

    /// <inheritdoc/>
    public static bool LessThanOrEqual(Key left, Key right) => left.CompareTo(right) <= 0;
}
