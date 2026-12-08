namespace DSAExperimentation.DataStructures.Capabilities.OrderedSets;

// An ordered set that answers by rank (S4): the order-statistic treap's augmentation, a refinement that adds
// the law relating a member's rank to the order - Select(RankOf(v)) is v for a member v, and RankOf(v) counts
// the members below v.
/// <summary>A removable ordered set that answers rank and selection queries.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
public interface IOrderStatisticSet<TValue> : IRemovableOrderedSet<TValue>
{
    /// <summary>Finds the member of a given rank.</summary>
    /// <param name="rank">The rank, from 0 for the least member, below <see cref="IOrderedSet{TValue}.Count"/>.</param>
    /// <returns>The member of that rank.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The rank is not a member's.</exception>
    TValue Select(int rank);

    /// <summary>Counts the members below a value.</summary>
    /// <param name="value">The value.</param>
    /// <returns>How many members rank below it.</returns>
    int RankOf(TValue value);
}
