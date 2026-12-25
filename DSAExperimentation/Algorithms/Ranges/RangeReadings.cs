using DSAExperimentation.DataStructures.Capabilities.RangeQueries;

namespace DSAExperimentation.Algorithms.Ranges;

// The consumer the range-query contract is written for (program Y, proof C; the shape PrefixReadings has for
// prefix sets): readings that use what IRangeQuery promises and nothing more, written once and run unchanged
// over every version of the family - the folded range, the prefix sums, the sparse table, the segment trees, the
// Fenwick trees, the blocks. What each keeps is invisible here, which is the point: a reading that names one of
// them has chosen a retention it did not need to choose.
//
// Neither reading names the algebra. The combined value of a window arrives from Query already combined, so a
// reading never calls Combine and never needs a monoid of its own - the fold is the structure's, and what it
// folds is the structure's element type. That is the separation proof C asks for, seen from the reading's side.
/// <summary>Readings of a range query that rely on its contract alone.</summary>
public static class RangeReadings
{
    private const string WindowLengthMessage = "The window length must be at least one and at most the sequence's length.";

    /// <summary>Combines each window of a fixed length, from the leftmost to the rightmost.</summary>
    /// <typeparam name="TRange">The range query.</typeparam>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <param name="sequence">The sequence.</param>
    /// <param name="length">The window length, from one through the sequence's length.</param>
    /// <returns>One combined value per window, in order of the window's left end.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The length is not a window of this sequence.</exception>
    public static Element[] OverWindows<TRange, Element>(TRange sequence, int length)
        where TRange : IRangeQuery<Element>
    {
        var windows = new Element[RequireWindow<TRange, Element>(sequence, length)];

        OverWindows<TRange, Element>(sequence, length, windows);

        return windows;
    }

    /// <summary>Combines each window of a fixed length into a workspace the caller owns.</summary>
    /// <typeparam name="TRange">The range query.</typeparam>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <param name="sequence">The sequence.</param>
    /// <param name="length">The window length, from one through the sequence's length.</param>
    /// <param name="windows">Receives one combined value per window, in order of the window's left end.</param>
    /// <exception cref="ArgumentOutOfRangeException">The length is not a window of this sequence.</exception>
    /// <exception cref="ArgumentException">The workspace does not hold exactly one value per window.</exception>
    public static void OverWindows<TRange, Element>(TRange sequence, int length, Span<Element> windows)
        where TRange : IRangeQuery<Element>
    {
        var count = RequireWindow<TRange, Element>(sequence, length);

        if (windows.Length != count)
        {
            throw new ArgumentException(
                $"The workspace must hold {count} values, one for each window of {length}.", nameof(windows));
        }

        for (var left = 0; left < count; left++)
        {
            windows[left] = sequence.Query(left, left + length - 1);
        }
    }

    /// <summary>Finds the leftmost window of a fixed length whose combined value satisfies a condition.</summary>
    /// <typeparam name="TRange">The range query.</typeparam>
    /// <typeparam name="Element">The element type.</typeparam>
    /// <param name="sequence">The sequence.</param>
    /// <param name="length">The window length, from one through the sequence's length.</param>
    /// <param name="satisfies">The condition the window's combined value must satisfy.</param>
    /// <returns>The left end of the leftmost such window, or -1 when no window satisfies the condition.</returns>
    /// <exception cref="ArgumentNullException">The condition is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The length is not a window of this sequence.</exception>
    public static int FirstWindowWhere<TRange, Element>(TRange sequence, int length, Func<Element, bool> satisfies)
        where TRange : IRangeQuery<Element>
    {
        ArgumentNullException.ThrowIfNull(satisfies);

        var count = RequireWindow<TRange, Element>(sequence, length);

        for (var left = 0; left < count; left++)
        {
            if (satisfies(sequence.Query(left, left + length - 1)))
            {
                return left;
            }
        }

        return -1;
    }

    // How many windows of this length the sequence holds, and a refusal when it holds none.
    private static int RequireWindow<TRange, Element>(TRange sequence, int length)
        where TRange : IRangeQuery<Element>
    {
        if (length < 1 || length > sequence.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(length), length, WindowLengthMessage);
        }

        return sequence.Count - length + 1;
    }
}
