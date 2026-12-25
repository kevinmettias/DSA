using DSAExperimentation.DataStructures.Sequences;

namespace DSAExperimentation.Algorithms.Sequences.Searching;

// The one place the question "is this sorted?" is answered (program Y, proof F). It sits beside the search rather
// than beside the types that carry the answer, because it is the search's precondition: every way of obtaining
// the guarantee - checked on every call, checked once and kept, created by sorting, maintained through every
// change - either calls this or establishes the order by construction, and a second definition of sortedness
// would be a second guarantee.
//
// Here the precondition is answered rather than assumed: this file is the check, not a statement that something
// goes unchecked, which is why the precondition guard records it as the one that answers.
//
// Beside the search also because the other place would be a cycle. The sorted types read the search, since the
// search is what they are for; were the search to read them back, the two folders would each depend on the other.
/// <summary>Whether a sequence is in a comparer's order, the precondition a binary search leans on.</summary>
public static class SortedOrder
{
    /// <summary>Whether every element of a sequence is at most its successor under a comparer.</summary>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <typeparam name="TSequence">The sequence.</typeparam>
    /// <param name="sequence">The sequence to read.</param>
    /// <param name="comparer">The order to read it by.</param>
    /// <returns>Whether the sequence is in that order.</returns>
    /// <exception cref="ArgumentNullException">The comparer is null.</exception>
    public static bool IsSorted<Element, TSequence>(TSequence sequence, IComparer<Element> comparer)
        where TSequence : struct, IRandomAccessSequence<Element>
    {
        ArgumentNullException.ThrowIfNull(comparer);

        for (var index = 1; index < sequence.Length; index++)
        {
            if (comparer.Compare(sequence.Get(index - 1), sequence.Get(index)) > 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Whether an array is in a comparer's order.</summary>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <param name="items">The array to read.</param>
    /// <param name="comparer">The order to read it by.</param>
    /// <returns>Whether the array is in that order.</returns>
    /// <exception cref="ArgumentNullException">The array or the comparer is null.</exception>
    public static bool IsSorted<Element>(Element[] items, IComparer<Element> comparer)
    {
        ArgumentNullException.ThrowIfNull(items);

        return IsSorted<Element, ArraySequence<Element>>(new ArraySequence<Element>(items), comparer);
    }
}
