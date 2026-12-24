using System.Collections.Frozen;
using DSAExperimentation.Domain.Language.Grammar;

namespace DSAExperimentation.Domain.Language.English.Inflection;

// Adjectives and adverbs are compared by an ending or by "more" and "most", and which is a matter of
// length: one syllable takes the ending, as do two that end in y, -le or -ow, and the rest take the word.
// The adverbs made with -ly take it too, "more quickly". Syllables are read from the vowel letters, a final
// silent e aside, which spelling shows well enough, and the words that go against the rule are listed.
/// <summary>How English compares adjectives and adverbs.</summary>
public static class EnglishComparison
{
    private const int TwoSyllables = 2;

    // Two syllables with another end, and the -ly that is the adjective's own: "cleverer", "earlier".
    private static readonly FrozenSet<string> s_takingEnding = WordTable.WordsOf("""
        clever stupid tender
        costly curly deadly early friendly holy likely lively lonely lovely oily silly ugly
        """);

    // Short, but compared by the word: "more real".
    private static readonly FrozenSet<string> s_takingWord = WordTable.WordsOf("fun just like real right worn worth wrong");

    private static readonly FrozenDictionary<string, (string Comparative, string Superlative)> s_irregular =
        WordTable.EntriesOf("""
            good better best|well better best|bad worse worst|badly worse worst|ill worse worst|far further furthest
            little less least|many more most|much more most
            """).ToFrozenDictionary(words => words[0], words => (words[1], words[2]), StringComparer.Ordinal);

    /// <summary>Finds a word's form at a degree of comparison.</summary>
    /// <param name="word">The adjective or adverb, lowercase.</param>
    /// <param name="degree">The degree.</param>
    /// <param name="variety">Whose spelling.</param>
    /// <returns>The form, one word or two: "bigger", "more careful".</returns>
    public static string At(string word, ComparisonDegree degree, EnglishVariety variety)
    {
        ArgumentException.ThrowIfNullOrEmpty(word);

        if (degree == ComparisonDegree.Positive)
        {
            return word;
        }

        var isComparative = degree == ComparisonDegree.Comparative;

        if (s_irregular.TryGetValue(word, out var forms))
        {
            return isComparative ? forms.Comparative : forms.Superlative;
        }

        return TakesEnding(word)
            ? SuffixSpelling.WithComparison(word, isComparative ? "er" : "est", variety)
            : $"{(isComparative ? "more" : "most")} {word}";
    }

    private static bool TakesEnding(string word)
    {
        if (s_takingEnding.Contains(word) || s_takingWord.Contains(word))
        {
            return s_takingEnding.Contains(word);
        }

        var endsInLe = word.EndsWith("le", StringComparison.Ordinal);
        var groups = SuffixSpelling.VowelGroups(word);
        var syllables = word[^1] == 'e' && !endsInLe && groups > 1 ? groups - 1 : groups;

        return syllables == 1 || (syllables == TwoSyllables && (endsInLe || EndsInAdjectivesY(word) || word.EndsWith("ow", StringComparison.Ordinal)));
    }

    // The y of "happy", and not that of "quickly".
    private static bool EndsInAdjectivesY(string word) =>
        SuffixSpelling.EndsInConsonantY(word) && !word.EndsWith("ly", StringComparison.Ordinal);
}
