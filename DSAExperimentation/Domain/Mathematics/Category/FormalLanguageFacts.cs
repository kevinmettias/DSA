namespace DSAExperimentation.Domain.Mathematics.Category;

/// <summary>Closure properties, pumping and decidability facts for formal languages.</summary>
public static class FormalLanguageFacts
{
    /// <summary>Whether one Chomsky class is contained in another.</summary>
    /// <param name="smaller">The candidate subset class.</param>
    /// <param name="larger">The candidate superset class.</param>
    /// <returns>True when smaller ⊆ larger.</returns>
    public static bool IsContainedIn(ChomskyClass smaller, ChomskyClass larger) =>
        (int)smaller <= (int)larger;

    /// <summary>
    /// Tests the pumping property for a finite word and pumping length: the word splits into xyz with y nonempty and
    /// xy no longer than the pumping length, such that xyⁱz is in the language for every i up to a bound, as in
    /// <see cref="ContextFreePumpingLemma"/>.
    /// </summary>
    /// <param name="language">The language membership predicate.</param>
    /// <param name="word">The word to pump.</param>
    /// <param name="pumpingLength">The pumping length p.</param>
    /// <param name="maximumRepetitions">The largest i tried; one more than the word's length when omitted.</param>
    /// <returns>True when some split xyz satisfies the pumping condition.</returns>
    public static bool IsPumpable(Func<string, bool> language, string word, int pumpingLength, int? maximumRepetitions = null)
    {
        ArgumentNullException.ThrowIfNull(language);
        ArgumentNullException.ThrowIfNull(word);
        var lastRepetition = maximumRepetitions ?? word.Length + 1;
        ArgumentOutOfRangeException.ThrowIfNegative(lastRepetition, nameof(maximumRepetitions));
        if (word.Length < pumpingLength)
        {
            return false;
        }

        for (var yLength = 1; yLength <= pumpingLength; yLength++)
        {
            for (var split = 0; split + yLength <= Math.Min(word.Length, pumpingLength); split++)
            {
                var prefix = word[..split];
                var middle = word.Substring(split, yLength);
                var suffix = word[(split + yLength)..];
                var pumped = true;

                for (var repetition = 0; repetition <= lastRepetition && pumped; repetition++)
                {
                    var candidate = prefix + string.Concat(Enumerable.Repeat(middle, repetition)) + suffix;
                    pumped = language(candidate);
                }

                if (pumped)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Decidability facts for formal languages.</summary>
    public static class Decidability
    {
        /// <summary>Equivalence of regular languages is decidable.</summary>
        public const string RegularEquivalence = "Equivalence of regular languages is decidable.";

        /// <summary>Equivalence of context-free grammars is undecidable.</summary>
        public const string ContextFreeEquivalence = "Equivalence of context-free grammars is undecidable.";

        /// <summary>Regular languages are closed under Boolean operations; context-free languages are not closed under intersection.</summary>
        public const string Closure = "Regular languages are closed under Boolean operations; context-free languages are not closed under intersection.";

        /// <summary>Rule 110 is Turing-complete; the Wolfram classification is qualitative.</summary>
        public const string Wolfram = "Rule 110 is Turing-complete; Wolfram's four classes are qualitative.";
    }
}
