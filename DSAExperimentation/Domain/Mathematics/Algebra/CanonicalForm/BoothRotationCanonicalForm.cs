namespace DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

// Booth's linear-time strategy for the least rotation: two candidate starts advance through the
// sequence, and every comparison either extends a match or proves one candidate's whole prefix
// worse, skipping the starts inside that prefix. It answers the same start the direct strategy does
// (the earliest of equal least rotations) with O(n) comparisons and no allocation, which matters when
// a canonical form is taken on a long sequence or many times.
/// <summary>Finds the least rotation in linear time by Booth's candidate-skipping walk.</summary>
/// <typeparam name="TElement">The element type, ordered by its own comparison.</typeparam>
public readonly struct BoothRotationCanonicalForm<TElement> : IRotationCanonicalForm<TElement>
    where TElement : IComparable<TElement>
{
    /// <summary>Finds where the lexicographically least rotation begins in linear comparisons.</summary>
    /// <param name="sequence">The sequence whose rotations are compared; empty has start 0.</param>
    /// <returns>The start, from 0 below the sequence's length, of its least rotation.</returns>
    public static int CanonicalStart(ReadOnlySpan<TElement> sequence)
    {
        var length = sequence.Length;

        if (length == 0)
        {
            return 0;
        }

        var first = 0;
        var second = 1;
        var matched = 0;

        while (first < length && second < length && matched < length)
        {
            var order = sequence[(first + matched) % length]
                .CompareTo(sequence[(second + matched) % length]);

            if (order == 0)
            {
                matched++;
                continue;
            }

            if (order > 0)
            {
                first += matched + 1;

                if (first == second)
                {
                    first++;
                }
            }
            else
            {
                second += matched + 1;

                if (first == second)
                {
                    second++;
                }
            }

            matched = 0;
        }

        return Math.Min(first, second);
    }
}
