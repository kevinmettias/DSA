using DSAExperimentation.DataStructures.Sequences;

namespace DSAExperimentation.Algorithms.Sequences.Searching;

// Sortedness checked on every call (program Y, proof F): the arm that trusts nothing and pays O(n) for it, where
// the run pays O(n) once and the caller's promise pays nothing. It is a different price for the same guarantee,
// not a different search - the bisection underneath is BinarySearch's, reached with the caller's own array as
// every other arm reaches it.
//
// It refuses rather than returning "not found" when the input is unsorted. A search of an unsorted sequence has
// no answer to give: the element may be there and the bisection may still walk away from it, so reporting its
// absence would be a wrong answer dressed as a right one.
/// <summary>Binary search that verifies its input is sorted before each search.</summary>
public static class CheckedSearch
{
    /// <summary>Finds an index of a target, checking first that the array is sorted.</summary>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <param name="items">The array to search.</param>
    /// <param name="target">The value to look for.</param>
    /// <returns>An index whose element compares equal to the target; null when none does.</returns>
    /// <exception cref="ArgumentNullException">The array is null.</exception>
    /// <exception cref="ArgumentException">The array is not sorted.</exception>
    public static int? Find<Element>(Element[] items, Element target)
        where Element : IComparable<Element> =>
        Find(items, target, Comparer<Element>.Default);

    /// <summary>Finds an index of a target, checking first that the array is sorted by the comparer.</summary>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <param name="items">The array to search.</param>
    /// <param name="target">The value to look for.</param>
    /// <param name="comparer">The order the array must be in.</param>
    /// <returns>An index whose element compares equal to the target; null when none does.</returns>
    /// <exception cref="ArgumentNullException">The array or the comparer is null.</exception>
    /// <exception cref="ArgumentException">The array is not sorted by the comparer.</exception>
    public static int? Find<Element>(Element[] items, Element target, IComparer<Element> comparer)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(comparer);

        var sequence = new ArraySequence<Element>(items);

        if (!SortedOrder.IsSorted<Element, ArraySequence<Element>>(sequence, comparer))
        {
            throw new ArgumentException(
                "The array is not in the comparer's order, so a binary search of it has no answer.", nameof(items));
        }

        return BinarySearch.Find<Element, ArraySequence<Element>>(sequence, target, comparer);
    }
}
