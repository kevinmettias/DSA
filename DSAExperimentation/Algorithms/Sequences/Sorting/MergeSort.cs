using DSAExperimentation.DataStructures;
using DSAExperimentation.DataStructures.Sequences;

namespace DSAExperimentation.Algorithms.Sequences.Sorting;

// Sort is O(n log n) - a claim that depends on TSequence's Get and Set both being O(1) (see
// IMutableRandomAccessSequence.cs) and on the scratch buffer being allocated exactly once per Sort call and
// reused across every merge step: reallocating per merge call would stay correct but silently add
// allocation/GC pressure that erodes the claim in practice, the same "no compiler error, no
// failing test" failure mode ARCHITECTURE.md §8 describes for a slower Representation, just
// self-inflicted by this type rather than inherited from one.
//
// No precondition law analogous to BinarySearch's sortedness: sortedness is this algorithm's
// postcondition, not an assumed input. The comparer stays a plain IComparer<Element> parameter for the
// same reason BinarySearch's does (ARCHITECTURE.md §9.2) - any Element, any total order, is a valid
// comparer, an open-ended space no witness could usefully close over.
//
// The Element[] overloads pick ArrayIndexedSequence for the caller, as Reduce's natural-child-order
// overloads pick NaturalChildOrder: the merge never sees the array, only the witness, so the
// instantiation that runs is the one a caller spelling it out would get. An array satisfies
// IMutableRandomAccessSequence's aliasing law because it is a reference type. No call can reach the
// overload it did not mean: an Element[] fails TSequence's struct constraint, and no sequence witness converts to an
// Element[].
//
// SortedCopy is the in-place Sort run on a fresh copy, for a caller whose items are not its to reorder.
// A solution's input is a benchmark's [GlobalSetup] workload, reused by every invocation, so sorting it
// in place would hand each later invocation input that is already sorted. Thirty solutions' composed
// arms wrote that copy and sort by hand, six of them as a helper of their own. It takes a span, so an
// array, a slice or a stackalloc'd buffer all reach it.
/// <summary>A stable O(n log n) merge sort that sorts an array or an indexed sequence in place.</summary>
public static class MergeSort
{
    /// <summary>
    /// Copies the items into a new array in ascending order, keeping equal elements in their original order.
    /// </summary>
    /// <param name="items">The items to copy, which are left as they are.</param>
    /// <returns>A new array holding the items in ascending order.</returns>
    public static Element[] SortedCopy<Element>(ReadOnlySpan<Element> items)
        where Element : IComparable<Element>
    {
        var copy = items.ToArray();
        Sort(copy);

        return copy;
    }

    /// <summary>
    /// Copies the items into a new array in the order <paramref name="comparer"/> gives, keeping equal
    /// elements in their original order.
    /// </summary>
    /// <param name="items">The items to copy, which are left as they are.</param>
    /// <param name="comparer">The total order to sort by.</param>
    /// <returns>A new array holding the items in the comparer's order.</returns>
    public static Element[] SortedCopy<Element>(ReadOnlySpan<Element> items, IComparer<Element> comparer)
    {
        var copy = items.ToArray();
        Sort(copy, comparer);

        return copy;
    }

    /// <summary>
    /// Sorts the array in place into ascending order, keeping equal elements in their original order.
    /// </summary>
    /// <param name="items">The array to sort.</param>
    public static void Sort<Element>(Element[] items)
        where Element : IComparable<Element>
        => Sort<Element, ArrayIndexedSequence<Element>>(new ArrayIndexedSequence<Element>(items));

    /// <summary>
    /// Sorts the array in place into the order <paramref name="comparer"/> gives, keeping equal elements in
    /// their original order.
    /// </summary>
    /// <param name="items">The array to sort.</param>
    /// <param name="comparer">The total order to sort by.</param>
    public static void Sort<Element>(Element[] items, IComparer<Element> comparer)
        => Sort<Element, ArrayIndexedSequence<Element>>(new ArrayIndexedSequence<Element>(items), comparer);

    /// <summary>
    /// Sorts the sequence in place into ascending order, keeping equal elements in their original order.
    /// </summary>
    /// <param name="sequence">The sequence to sort.</param>
    public static void Sort<Element, TSequence>(TSequence sequence)
        where TSequence : struct, IMutableRandomAccessSequence<Element>
        where Element : IComparable<Element>
        => Sort<Element, TSequence>(sequence, Comparer<Element>.Default);

    /// <summary>
    /// Sorts the sequence in place into the order <paramref name="comparer"/> gives, keeping equal elements
    /// in their original order.
    /// </summary>
    /// <param name="sequence">The sequence to sort.</param>
    /// <param name="comparer">The total order to sort by.</param>
    public static void Sort<Element, TSequence>(TSequence sequence, IComparer<Element> comparer)
        where TSequence : struct, IMutableRandomAccessSequence<Element>
    {
        if (sequence.Length <= 1)
        {
            return;
        }

        var buffer = new Element[sequence.Length];
        SortRange(sequence, comparer, buffer, new SortBounds(0, sequence.Length - 1));
    }

    private static void SortRange<Element, TSequence>(TSequence sequence, IComparer<Element> comparer, Element[] buffer, SortBounds bounds)
        where TSequence : struct, IMutableRandomAccessSequence<Element>
    {
        if (bounds.Low >= bounds.High)
        {
            return;
        }

        var mid = Midpoint(bounds);

        SortRange(sequence, comparer, buffer, new SortBounds(bounds.Low, mid));
        SortRange(sequence, comparer, buffer, new SortBounds(mid + 1, bounds.High));
        Merge(sequence, comparer, buffer, bounds);
    }

    private static int Midpoint(SortBounds bounds) => bounds.Low + ((bounds.High - bounds.Low) / AlgorithmConstants.HalvingFactor);

    // Merges the two already-sorted halves [Low, mid] and [mid+1, High] into buffer, then copies
    // the merged result back into sequence. mid is recomputed rather than threaded through as a
    // parameter: it's a pure function of bounds, always identical to the split point SortRange
    // used to produce these same two halves.
    private static void Merge<Element, TSequence>(TSequence sequence, IComparer<Element> comparer, Element[] buffer, SortBounds bounds)
        where TSequence : struct, IMutableRandomAccessSequence<Element>
    {
        MergeRunsIntoBuffer(sequence, comparer, buffer, bounds);
        CopyBufferIntoSequence(sequence, buffer, bounds);
    }

    // A single counted loop rather than the usual textbook "merge-while-both-remain, then drain
    // whichever run is left" three loops: right > bounds.High short-circuits the comparison once
    // the right run is exhausted, so the left run drains through the same branch that compares
    // during normal merging, and left <= mid guards the symmetric case once the left run is
    // exhausted. Exactly bounds.High - bounds.Low + 1 elements exist across both runs, so the two
    // cursors always finish exactly as next reaches bounds.High - neither can be read past its run.
    private static void MergeRunsIntoBuffer<Element, TSequence>(TSequence sequence, IComparer<Element> comparer, Element[] buffer, SortBounds bounds)
        where TSequence : struct, IMutableRandomAccessSequence<Element>
    {
        var mid = Midpoint(bounds);
        var left = bounds.Low;
        var right = mid + 1;

        for (var next = bounds.Low; next <= bounds.High; next++)
        {
            var takeLeft = left <= mid && (right > bounds.High || comparer.Compare(sequence.Get(left), sequence.Get(right)) <= 0);
            buffer[next] = takeLeft ? sequence.Get(left++) : sequence.Get(right++);
        }
    }

    private static void CopyBufferIntoSequence<Element, TSequence>(TSequence sequence, Element[] buffer, SortBounds bounds)
        where TSequence : struct, IMutableRandomAccessSequence<Element>
    {
        for (var i = bounds.Low; i <= bounds.High; i++)
        {
            sequence.Set(i, buffer[i]);
        }
    }
}
