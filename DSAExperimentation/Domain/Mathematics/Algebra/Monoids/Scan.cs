namespace DSAExperimentation.Domain.Mathematics.Algebra.Monoids;

// Prefix scans over a monoid: the running combination of a sequence, kept at every position. A scan
// needs only associativity and an identity, so any monoid serves - sums, maxima, products, and
// non-commutative ones such as concatenation, whose order the scan preserves. The exclusive forms write
// one more total than there are values (the identity first, the whole sequence last), the layout
// PrefixSums keeps; the right-to-left form gives the suffix totals the left-to-right one cannot.
//
// The review's algebra discussion asks for scans as their own computation rather than a loop each
// structure rewrites: PrefixSums builds its table with Exclusive, and ExceptSelf combines one prefix and
// one suffix scan. It lives beside the monoids because a running combination is a fact about the
// algebra, which every tier may read - DataStructures included, which may not read Algorithms.
/// <summary>Running combinations of a sequence under a monoid, from either end.</summary>
public static class Scan
{
    private const string LengthMessage = "The destination's length does not fit the scan.";

    /// <summary>Writes the combination of each prefix that ends at and includes each position.</summary>
    /// <param name="values">The sequence scanned.</param>
    /// <param name="totals">Receives, at each index i, the combination of values[0..i]; as long as <paramref name="values"/>.</param>
    /// <exception cref="ArgumentException"><paramref name="totals"/> is not as long as <paramref name="values"/>.</exception>
    public static void Inclusive<TMonoid, Element>(ReadOnlySpan<Element> values, Span<Element> totals)
        where TMonoid : struct, IMonoid<Element>
    {
        if (totals.Length != values.Length)
        {
            throw new ArgumentException(LengthMessage, nameof(totals));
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
    /// end; one longer than <paramref name="values"/>.
    /// </param>
    /// <exception cref="ArgumentException"><paramref name="totals"/> is not one longer than <paramref name="values"/>.</exception>
    public static void Exclusive<TMonoid, Element>(ReadOnlySpan<Element> values, Span<Element> totals)
        where TMonoid : struct, IMonoid<Element>
    {
        if (totals.Length != values.Length + 1)
        {
            throw new ArgumentException(LengthMessage, nameof(totals));
        }

        totals[0] = TMonoid.Identity;

        for (var index = 0; index < values.Length; index++)
        {
            totals[index + 1] = TMonoid.Combine(totals[index], values[index]);
        }
    }

    /// <summary>Writes the combination of each suffix that starts at each position, and of the empty suffix.</summary>
    /// <param name="values">The sequence scanned.</param>
    /// <param name="totals">
    /// Receives, at each index i, the combination of values[i..] in order - the whole sequence at 0, the identity at
    /// the end; one longer than <paramref name="values"/>.
    /// </param>
    /// <exception cref="ArgumentException"><paramref name="totals"/> is not one longer than <paramref name="values"/>.</exception>
    public static void ExclusiveFromRight<TMonoid, Element>(ReadOnlySpan<Element> values, Span<Element> totals)
        where TMonoid : struct, IMonoid<Element>
    {
        if (totals.Length != values.Length + 1)
        {
            throw new ArgumentException(LengthMessage, nameof(totals));
        }

        totals[values.Length] = TMonoid.Identity;

        for (var index = values.Length - 1; index >= 0; index--)
        {
            totals[index] = TMonoid.Combine(values[index], totals[index + 1]);
        }
    }
}
