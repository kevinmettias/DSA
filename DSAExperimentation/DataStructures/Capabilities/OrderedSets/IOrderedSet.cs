namespace DSAExperimentation.DataStructures.Capabilities.OrderedSets;

// The ordered set as a substitution boundary (program S, S4; ARCHITECTURE 21.9 as revised, reopening B6):
// a set of distinct values under an order, answering membership and its two extremes. The five search
// trees - unbalanced, AVL, left-leaning red-black, treap, order-statistic treap - satisfy it with different
// balance policies, augmentations and node layouts, and are verified under one contract suite against a
// sorted-set model, where B6 had bound their members through delegates for want of it.
//
// Laws, with equality the order's (neither ranks below the other): Insert adds a value no member equals and
// leaves the set unchanged otherwise; Has is true exactly for values equal to a member; TryGetMinimum and
// TryGetMaximum read the least and greatest members, false only on an empty set; Count is the number of
// members.
/// <summary>A set of distinct values under an order: membership and the least and greatest members.</summary>
/// <typeparam name="TValue">The value type.</typeparam>
public interface IOrderedSet<TValue>
{
    /// <summary>Gets the number of members.</summary>
    int Count { get; }

    /// <summary>Adds a value unless a member equals it under the order.</summary>
    /// <param name="value">The value.</param>
    void Insert(TValue value);

    /// <summary>Tells whether a member equals a value under the order.</summary>
    /// <param name="value">The value.</param>
    /// <returns>True when one does.</returns>
    bool Has(TValue value);

    /// <summary>Reads the least member.</summary>
    /// <param name="value">The least member, or the default when the set is empty.</param>
    /// <returns>True unless the set is empty.</returns>
    bool TryGetMinimum(out TValue value);

    /// <summary>Reads the greatest member.</summary>
    /// <param name="value">The greatest member, or the default when the set is empty.</param>
    /// <returns>True unless the set is empty.</returns>
    bool TryGetMaximum(out TValue value);
}
