namespace DSAExperimentation.Algorithms.Sequences.Matching;

// The largest matching of a sequence's elements in which no two pairs cross: pairs may nest or sit side by
// side, never interleave. Drawn as arcs over the sequence it is a planar matching, which is what a folded
// strand's bonds, a bracketing and a polygon's non-crossing chords all are; the rule for what may pair is
// the caller's IPairing. An interval either splits into two that no arc joins or is closed by an arc over
// its two ends, and those cases are exhaustive, so the interval recurrence takes the better.
//
// Complexity law: O(n^3) time and O(n^2) space, every interval trying every split.
/// <summary>Maximum matchings of a sequence with no two pairs crossing.</summary>
public static class NoncrossingMatching
{
    private const int ShortestWithAPair = 2;

    /// <summary>Counts the pairs in a largest noncrossing matching.</summary>
    /// <typeparam name="TElement">The sequence's element type.</typeparam>
    /// <typeparam name="TPairing">Which two elements may be paired.</typeparam>
    /// <param name="sequence">The sequence, which may be empty.</param>
    /// <returns>The largest number of pairs.</returns>
    public static int MaximumPairs<TElement, TPairing>(ReadOnlySpan<TElement> sequence)
        where TPairing : struct, IPairing<TElement>
    {
        // Indexed [start, end) so that an empty interval is a cell of its own, holding zero.
        var best = new int[sequence.Length + 1, sequence.Length + 1];

        for (var length = ShortestWithAPair; length <= sequence.Length; length++)
        {
            for (var start = 0; start + length <= sequence.Length; start++)
            {
                var end = start + length;
                var underAnArc = best[start + 1, end - 1] + 1;
                var most = TPairing.CanPair(sequence[start], sequence[end - 1]) ? underAnArc : 0;

                for (var split = start + 1; split < end; split++)
                {
                    most = Math.Max(most, best[start, split] + best[split, end]);
                }

                best[start, end] = most;
            }
        }

        return best[0, sequence.Length];
    }
}
