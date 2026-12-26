using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.Operations.Aggregation;

// Prefix scans over a monoid: the running combination of a sequence, kept at every position. A scan
// needs only associativity and an identity, so any monoid serves - sums, maxima, products, and
// non-commutative ones such as concatenation, whose order the scan preserves. The exclusive forms write
// one more total than there are values (the identity first, the whole sequence last), the layout
// PrefixSums keeps; the right-to-left form gives the suffix totals the left-to-right one cannot.
//
// The review's algebra discussion asks for scans as their own computation rather than a loop each
// structure rewrites: PrefixSums builds its table with Exclusive, and ExceptSelf combines one prefix and
// one suffix scan. It lives beside the monoids because a running combination is a fact about the
// algebra, and the algebra is what defines it (N149).
//
// The laws may hold up to rounding. A total then differs from the same values grouped another way, a scan from the
// other end among them, by at most the bound IRoundedMonoid states.
//
// Each scan reads a value before it writes the total that goes there, so the totals may replace the values
// they are made from. Spans that overlap so that a total would replace a value not read yet are refused.
/// <summary>Running combinations of a sequence under a monoid, from either end.</summary>
public static class Scan
{
    private const string LengthMessage = "The destination's length does not fit the scan.";
    private const string OverlapMessage = "A total would replace a value that is not read yet.";

    // Reading from left to right needs no law, so an operation that is not associative has a total too: the one from the left.
    /// <summary>Combines a sequence from left to right.</summary>
    /// <param name="values">The sequence.</param>
    /// <returns>The combination of all of it; the identity when there is nothing.</returns>
    public static Element Total<TOperation, Element>(ReadOnlySpan<Element> values)
        where TOperation : struct, IUnitalMagma<Element>
    {
        var total = TOperation.Identity;

        foreach (var value in values)
        {
            total = TOperation.Combine(total, value);
        }

        return total;
    }

    /// <summary>Writes the combination of each prefix that ends at and includes each position.</summary>
    /// <param name="values">The sequence scanned.</param>
    /// <param name="totals">
    /// Receives, at each index i, the combination of values[0..i]; as long as <paramref name="values"/>, and possibly the same span.
    /// </param>
    /// <exception cref="ArgumentException">
    /// <paramref name="totals"/> is not as long as <paramref name="values"/>, or overlaps it and starts later.
    /// </exception>
    public static void Inclusive<TMonoid, Element>(ReadOnlySpan<Element> values, Span<Element> totals)
        where TMonoid : struct, IRoundedMonoid<Element>
    {
        if (totals.Length != values.Length)
        {
            throw new ArgumentException(LengthMessage, nameof(totals));
        }

        if (values.Overlaps(totals, out var offset) && offset > 0)
        {
            throw new ArgumentException(OverlapMessage, nameof(totals));
        }

        var running = TMonoid.Identity;

        for (var index = 0; index < values.Length; index++)
        {
            running = TMonoid.Combine(running, values[index]);
            totals[index] = running;
        }
    }

    /// <summary>Writes the combination of each prefix that ends before each position, and of the whole sequence.</summary>
    /// <param name="values">The sequence scanned.</param>
    /// <param name="totals">
    /// Receives, at each index i, the combination of values[0..i) - the identity at 0, the whole sequence at the
    /// end; one longer than <paramref name="values"/>, and possibly starting at the same place.
    /// </param>
    /// <exception cref="ArgumentException">
    /// <paramref name="totals"/> is not one longer than <paramref name="values"/>, or overlaps it and starts later.
    /// </exception>
    public static void Exclusive<TMonoid, Element>(ReadOnlySpan<Element> values, Span<Element> totals)
        where TMonoid : struct, IRoundedMonoid<Element>
    {
        if (totals.Length != values.Length + 1)
        {
            throw new ArgumentException(LengthMessage, nameof(totals));
        }

        if (values.Overlaps(totals, out var offset) && offset > 0)
        {
            throw new ArgumentException(OverlapMessage, nameof(totals));
        }

        var running = TMonoid.Identity;

        for (var index = 0; index < values.Length; index++)
        {
            var value = values[index];
            totals[index] = running;
            running = TMonoid.Combine(running, value);
        }

        totals[values.Length] = running;
    }

    /// <summary>Writes the combination of each suffix that starts at each position, and of the empty suffix.</summary>
    /// <param name="values">The sequence scanned.</param>
    /// <param name="totals">
    /// Receives, at each index i, the combination of values[i..] in order - the whole sequence at 0, the identity at
    /// the end; one longer than <paramref name="values"/>, and possibly starting or ending at the same place.
    /// </param>
    /// <exception cref="ArgumentException">
    /// <paramref name="totals"/> is not one longer than <paramref name="values"/>, or overlaps it and ends earlier.
    /// </exception>
    public static void ExclusiveFromRight<TMonoid, Element>(ReadOnlySpan<Element> values, Span<Element> totals)
        where TMonoid : struct, IRoundedMonoid<Element>
    {
        if (totals.Length != values.Length + 1)
        {
            throw new ArgumentException(LengthMessage, nameof(totals));
        }

        // The totals are one longer, so they end where the values end when they start one place before them.
        if (values.Overlaps(totals, out var offset) && offset < -1)
        {
            throw new ArgumentException(OverlapMessage, nameof(totals));
        }

        var running = TMonoid.Identity;

        for (var index = values.Length - 1; index >= 0; index--)
        {
            var value = values[index];
            totals[index + 1] = running;
            running = TMonoid.Combine(value, running);
        }

        totals[0] = running;
    }
}
