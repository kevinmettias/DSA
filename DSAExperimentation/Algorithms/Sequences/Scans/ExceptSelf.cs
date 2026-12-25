using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Operations.Monoids;

namespace DSAExperimentation.Algorithms.Sequences.Scans;

// Each position's combination of every other value: Combine(prefix before i, suffix after i), from one
// left-to-right and one right-to-left scan, O(n). It needs no inverse - the product of all but one
// element with no division, so a zero is no special case - which is why a monoid suffices where taking
// a total apart would need a group. Order is kept, values before i then values after, so a
// non-commutative monoid answers too.
//
// Each answer uses every other value once and only groups them in its own way, so the laws may hold up to rounding: over
// n values an answer is off by at most the bound IRoundedMonoid states for n - 1 of them.
/// <summary>For every position, the combination of all the other values, by a prefix and a suffix scan.</summary>
public static class ExceptSelf
{
    private const string LengthMessage = "The destination must be as long as the values.";

    /// <summary>Writes, at each position, the combination of every value but the one there.</summary>
    /// <param name="values">The sequence.</param>
    /// <param name="combined">Receives, at each index i, the combination of values[0..i) and values[i+1..]; as long as <paramref name="values"/>.</param>
    /// <exception cref="ArgumentException"><paramref name="combined"/> is not as long as <paramref name="values"/>.</exception>
    public static void Combine<TMonoid, Element>(ReadOnlySpan<Element> values, Span<Element> combined)
        where TMonoid : struct, IRoundedMonoid<Element>
    {
        if (combined.Length != values.Length)
        {
            throw new ArgumentException(LengthMessage, nameof(combined));
        }

        var prefix = new Element[values.Length + 1];
        var suffix = new Element[values.Length + 1];
        Scan.Exclusive<TMonoid, Element>(values, prefix);
        Scan.ExclusiveFromRight<TMonoid, Element>(values, suffix);

        for (var index = 0; index < values.Length; index++)
        {
            combined[index] = TMonoid.Combine(prefix[index], suffix[index + 1]);
        }
    }
}
