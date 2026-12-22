namespace DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

// The direct strategy: compare every rotation against the least one so far, O(n^2) comparisons and
// no allocation. It is the reference the linear-time strategy is checked against, and the one to use
// when a sequence is short enough that the extra machinery would cost more than the comparisons.
/// <summary>Finds the least rotation by comparing each rotation against the least seen so far.</summary>
/// <typeparam name="TElement">The element type, ordered by its own comparison.</typeparam>
public readonly struct NaiveRotationCanonicalForm<TElement> : IRotationCanonicalForm<TElement>
    where TElement : IComparable<TElement>
{
    /// <summary>Finds where the lexicographically least rotation begins, comparing every one.</summary>
    /// <param name="sequence">The sequence whose rotations are compared; empty has start 0.</param>
    /// <returns>The start, from 0 below the sequence's length, of its least rotation.</returns>
    public static int CanonicalStart(ReadOnlySpan<TElement> sequence)
    {
        if (sequence.Length == 0)
        {
            return 0;
        }

        var least = 0;

        for (var start = 1; start < sequence.Length; start++)
        {
            if (CompareRotations(sequence, start, least) < 0)
            {
                least = start;
            }
        }

        return least;
    }

    // Negative when the rotation at `left` sorts before the one at `right`, zero when they agree -
    // the caller keeps the earlier start on a tie, which is the canonical choice.
    private static int CompareRotations(ReadOnlySpan<TElement> sequence, int left, int right)
    {
        var length = sequence.Length;

        for (var offset = 0; offset < length; offset++)
        {
            var order = sequence[(left + offset) % length].CompareTo(sequence[(right + offset) % length]);

            if (order != 0)
            {
                return order;
            }
        }

        return 0;
    }
}
