namespace DSAExperimentation.Domain.Mathematics.Category;

// A predicate can only be asked about finitely many words, so the check pumps a bounded number of times: false
// proves that the word does not pump, true says that no repetition up to the bound failed. The bound that is used
// when none is given is one more than the word's length: pumping t letters of a word of length n that often gives
// length n(1 + t), which is what rules out a language of prime lengths.
/// <summary>Finite context-free pumping-property checks.</summary>
public static class ContextFreePumpingLemma
{
    /// <summary>Tests the context-free uvwxy pumping property for a finite word.</summary>
    /// <param name="language">The language membership predicate.</param>
    /// <param name="word">The word to test.</param>
    /// <param name="pumpingLength">The context-free pumping length p.</param>
    /// <param name="maximumRepetitions">The largest i tried in uvⁱwxⁱy; one more than the word's length when omitted.</param>
    /// <returns>True when some decomposition stays in the language for every i from 0 to the largest tried.</returns>
    public static bool IsPumpable(Func<string, bool> language, string word, int pumpingLength, int? maximumRepetitions = null)
    {
        ArgumentNullException.ThrowIfNull(language);
        ArgumentNullException.ThrowIfNull(word);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(pumpingLength);
        var lastRepetition = maximumRepetitions ?? word.Length + 1;
        ArgumentOutOfRangeException.ThrowIfNegative(lastRepetition, nameof(maximumRepetitions));
        if (word.Length < pumpingLength)
        {
            return false;
        }

        var length = word.Length;
        for (var uLength = 0; uLength <= length; uLength++)
        {
            for (var vLength = 0; uLength + vLength <= length; vLength++)
            {
                for (var wLength = 0; uLength + vLength + wLength <= length; wLength++)
                {
                    for (var xLength = 0; uLength + vLength + wLength + xLength <= length; xLength++)
                    {
                        var yStart = uLength + vLength + wLength + xLength;
                        var vxLength = vLength + xLength;
                        if (vLength + wLength + xLength == 0
                            || vLength + wLength + xLength > pumpingLength
                            || vxLength == 0)
                        {
                            continue;
                        }

                        var u = word[..uLength];
                        var v = word.Substring(uLength, vLength);
                        var w = word.Substring(uLength + vLength, wLength);
                        var x = word.Substring(uLength + vLength + wLength, xLength);
                        var y = word[yStart..];
                        var valid = true;
                        for (var repetitions = 0; repetitions <= lastRepetition; repetitions++)
                        {
                            var candidate = u
                                + string.Concat(Enumerable.Repeat(v, repetitions))
                                + w
                                + string.Concat(Enumerable.Repeat(x, repetitions))
                                + y;
                            if (!language(candidate))
                            {
                                valid = false;
                                break;
                            }
                        }

                        if (valid)
                        {
                            return true;
                        }
                    }
                }
            }
        }

        return false;
    }
}
