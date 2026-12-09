using DSAExperimentation.DataStructures.Capabilities.SubstringIndexes;

namespace DSAExperimentation.Algorithms.Sequences.StringMatching;

// The consumer the common-prefix contract is written for (program S): a text's smallest period that divides its
// length (LC 459, the repeated substring pattern), read from the contract alone - p is such a period exactly when
// p divides the length and the suffix at p shares all but p characters with the whole text. Run unchanged over
// the suffix array under either range minimum, the rolling hash and the direct comparison.
/// <summary>Readings of a text that rely on the common-prefix contract alone.</summary>
public static class PeriodReadings
{
    /// <summary>The smallest period of the text that divides its length; the length itself when none smaller does.</summary>
    /// <typeparam name="TQueries">The common-prefix queries over the text.</typeparam>
    /// <param name="queries">The queries.</param>
    /// <returns>The smallest dividing period, or the length.</returns>
    public static int SmallestDividingPeriodOf<TQueries>(TQueries queries)
        where TQueries : ICommonPrefixQueries
    {
        var length = queries.Length;

        for (var period = 1; period < length; period++)
        {
            if (length % period == 0 && queries.LongestCommonPrefix(0, period) >= length - period)
            {
                return period;
            }
        }

        return length;
    }
}
