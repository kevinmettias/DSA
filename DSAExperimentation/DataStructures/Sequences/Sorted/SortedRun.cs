using DSAExperimentation.Algorithms.Sequences.Searching;

namespace DSAExperimentation.DataStructures.Sequences.Sorted;

// Sortedness carried in a type rather than in a comment (program Y, proof F). Binary search needs its input
// sorted, and the guarantee can be obtained five ways: checked on every call, checked once and kept, created by
// sorting, maintained through every change, or promised by the caller. This is the type the middle three put it
// in, and one search reads all five.
//
// There is no public constructor, so a sequence becomes a run only by passing the check or by being sorted. What
// a struct cannot refuse is default(SortedRun<Element>), whose array is null - a struct's field initializers do
// not run there - so the default is read as the empty run. An empty sequence is sorted under every order, so the
// default forges no claim; and a struct it must be, because the search takes its sequence as one.
//
// A run is searched by the order it was checked against: Find and LowerBound read it, so no caller can search a
// run by an order it was never checked for. That is the reason the comparer travels with the elements.
//
// The run copies what it is given. A view over the caller's array would be a claim about an array the caller can
// still write to, and the claim would not survive the write - which is the half of the guarantee a type alone
// cannot keep.
/// <summary>A sequence in sorted order, which only a passed check or a sort produces.</summary>
/// <typeparam name="Element">The element type.</typeparam>
public readonly struct SortedRun<Element> : IRandomAccessSequence<Element>
{
    private const string NotSortedMessage = "The elements are not in the comparer's order, so they are no sorted run.";

    private readonly Element[]? _elements;
    private readonly IComparer<Element>? _comparer;

    private SortedRun(Element[] elements, IComparer<Element> comparer)
    {
        _elements = elements;
        _comparer = comparer;
    }

    /// <inheritdoc/>
    public int Length => _elements is null ? 0 : _elements.Length;

    /// <summary>The order the elements are in, which a search of this run must read them by.</summary>
    public IComparer<Element> Order => _comparer ?? Comparer<Element>.Default;

    /// <inheritdoc/>
    public Element Get(int index) => (_elements ?? [])[index];

    /// <summary>Finds an index of a target, read by the order this run was checked against.</summary>
    /// <param name="target">The value to look for.</param>
    /// <returns>An index whose element compares equal to the target; null when none does.</returns>
    public int? Find(Element target) => BinarySearch.Find<Element, SortedRun<Element>>(this, target, Order);

    /// <summary>The leftmost index at which a target could be placed, read by this run's order.</summary>
    /// <param name="target">The value to place.</param>
    /// <returns>The first index whose element is not less than the target; the length when every element is less.</returns>
    public int LowerBound(Element target) => BinarySearch.LowerBound<Element, SortedRun<Element>>(this, target, Order);

    /// <summary>Takes a copy of elements already in order, refusing any that are not.</summary>
    /// <param name="elements">The elements, in the comparer's order.</param>
    /// <param name="comparer">The order they are in.</param>
    /// <returns>The run.</returns>
    /// <exception cref="ArgumentNullException">The elements or the comparer are null.</exception>
    /// <exception cref="ArgumentException">The elements are not in the comparer's order.</exception>
    public static SortedRun<Element> Of(IReadOnlyList<Element> elements, IComparer<Element> comparer) =>
        TryOf(elements, comparer, out var run) ? run : throw new ArgumentException(NotSortedMessage, nameof(elements));

    /// <summary>Takes a copy of elements already in order, reporting rather than throwing when they are not.</summary>
    /// <param name="elements">The elements, in the comparer's order.</param>
    /// <param name="comparer">The order they are in.</param>
    /// <param name="run">The run, or the empty run when the elements are not in order.</param>
    /// <returns>Whether the elements were in the comparer's order.</returns>
    /// <exception cref="ArgumentNullException">The elements or the comparer are null.</exception>
    public static bool TryOf(IReadOnlyList<Element> elements, IComparer<Element> comparer, out SortedRun<Element> run)
    {
        ArgumentNullException.ThrowIfNull(elements);
        ArgumentNullException.ThrowIfNull(comparer);

        Element[] copied = [.. elements];

        if (!SortedOrder.IsSorted(copied, comparer))
        {
            run = default;
            return false;
        }

        run = new SortedRun<Element>(copied, comparer);
        return true;
    }

    /// <summary>Sorts a copy of the elements into a run, whatever order they arrive in.</summary>
    /// <param name="elements">The elements.</param>
    /// <param name="comparer">The order to sort them into.</param>
    /// <returns>The run.</returns>
    /// <exception cref="ArgumentNullException">The elements or the comparer are null.</exception>
    public static SortedRun<Element> BySorting(IReadOnlyList<Element> elements, IComparer<Element> comparer)
    {
        ArgumentNullException.ThrowIfNull(elements);
        ArgumentNullException.ThrowIfNull(comparer);

        Element[] sorted = [.. elements];

        Array.Sort(sorted, comparer);

        return new SortedRun<Element>(sorted, comparer);
    }
}
