using System.Collections.Frozen;
using DSAExperimentation.Domain.Language.English.Orthography;

namespace DSAExperimentation.Domain.Language.English.Inflection;

// English adds four regular endings, -s, -ed, -ing and -er with -est, and the changes of spelling where
// they join are the word's last letters' and not its class's: a sibilant takes -es, a y after a consonant
// becomes i, a silent e goes, a final c after a vowel gains a k, and a final consonant doubles after one
// stressed vowel. Stress is a sound, which spelling does not show, so words of one vowel group are read by
// rule, and the longer ones that double, "begin" and not "open", are listed. British English doubles an l
// whatever the stress; American only where it would double any consonant. Words are lowercase.
/// <summary>How English spells a word with a regular ending joined to it.</summary>
public static class SuffixSpelling
{
    private const char SilentE = 'e';
    private const char LetterY = 'y';

    // Longer words whose last syllable is stressed, or that double in spite of it.
    private static readonly FrozenSet<string> s_doubling = WordTable.WordsOf("""
        abet abhor abut acquit admit allot babysit begin commit compel concur confer control corral debar defer deter
        dispel emit enrol equip excel expel extol forbid forget format fulfil handicap humbug impel incur infer input
        inter kidnap leapfrog occur omit outfit output outrun overlap overrun patrol permit prefer program propel rebel
        rebut recur refer regret remit repel rerun reset submit transfer transmit unplug unwrap unzip upset waterlog
        worship zigzag
        """);

    // An o after a consonant takes -s, "photos", but for these.
    private static readonly FrozenSet<string> s_esAfterO = WordTable.WordsOf("""
        buffalo do domino echo embargo forgo go hero mango mosquito outdo outgo overdo potato redo tomato torpedo
        undergo undo veto volcano
        """);

    // Their ch is a k, so it is no sibilant.
    private static readonly FrozenSet<string> s_hardCh =
        WordTable.WordsOf("conch epoch eunuch loch matriarch monarch oligarch patriarch stomach tech triptych");

    // The e stays before -ing to keep the g soft, and "singeing" apart from "singing".
    private static readonly FrozenSet<string> s_keepingE = WordTable.WordsOf("binge singe swinge tinge whinge");

    // The y stays before -er.
    private static readonly FrozenSet<string> s_keepingY = WordTable.WordsOf("shy sly spry wry");

    /// <summary>Joins the ending of plural nouns and of verbs in the third person singular.</summary>
    /// <param name="word">The word, lowercase.</param>
    /// <returns>The word with -s or -es: "cats", "boxes", "flies", "heroes".</returns>
    public static string WithS(string word)
    {
        ArgumentException.ThrowIfNullOrEmpty(word);

        if (EndsInConsonantY(word))
        {
            return word[..^1] + "ies";
        }

        // "Quiz" and "fez" double; "topaz" and "waltz" do not.
        if (word[^1] == 'z' && VowelGroups(word) == 1 && EndsInOneVowelAndAConsonant(word))
        {
            return word + "zes";
        }

        var hisses = word[^1] is 's' or 'x' or 'z'
            || word.EndsWith("sh", StringComparison.Ordinal)
            || (word.EndsWith("ch", StringComparison.Ordinal) && !s_hardCh.Contains(word));

        return word + (hisses || s_esAfterO.Contains(word) ? "es" : "s");
    }

    /// <summary>Joins the ending of the regular past.</summary>
    /// <param name="word">The word, lowercase.</param>
    /// <param name="variety">Whose spelling.</param>
    /// <returns>The word with -ed: "walked", "liked", "tried", "stopped", "panicked".</returns>
    public static string WithEd(string word, EnglishVariety variety) => WithVowelEnding(word, "ed", variety);

    /// <summary>Joins an ending of comparison.</summary>
    /// <param name="word">The word, lowercase.</param>
    /// <param name="ending">The ending, "er" or "est".</param>
    /// <param name="variety">Whose spelling.</param>
    /// <returns>The word with it: "taller", "nicest", "happier", "biggest".</returns>
    public static string WithComparison(string word, string ending, EnglishVariety variety) =>
        s_keepingY.Contains(word) ? word + ending : WithVowelEnding(word, ending, variety);

    /// <summary>Joins the ending of the present participle.</summary>
    /// <param name="word">The word, lowercase.</param>
    /// <param name="variety">Whose spelling.</param>
    /// <returns>The word with -ing: "walking", "liking", "dying", "stopping", "seeing".</returns>
    public static string WithIng(string word, EnglishVariety variety)
    {
        const string Ending = "ing";
        ArgumentException.ThrowIfNullOrEmpty(word);

        if (word.EndsWith("ie", StringComparison.Ordinal))
        {
            return word[..^2] + LetterY + Ending;
        }

        // The e of "be" is its vowel, and those of "see", "hoe" and "dye" belong to theirs.
        var dropsE = word.Length > 2 && word[^1] == SilentE && word[^2] is not (SilentE or 'o' or LetterY) && !s_keepingE.Contains(word);

        return (dropsE ? word[..^1] : Lengthened(word, variety)) + Ending;
    }

    /// <summary>Counts a word's groups of vowel letters, about its syllables, a final silent e among them.</summary>
    /// <param name="word">The word, lowercase.</param>
    /// <returns>The groups: 1 for "stop", 2 for "open" and "like".</returns>
    internal static int VowelGroups(string word)
    {
        var groups = 0;

        for (var index = 0; index < word.Length; index++)
        {
            if (IsVowelAt(word, index) && (index == 0 || !IsVowelAt(word, index - 1)))
            {
                groups++;
            }
        }

        return groups;
    }

    /// <summary>Tests whether a word ends in a y that follows a consonant, as "fly" does and "play" does not.</summary>
    /// <param name="word">The word, lowercase.</param>
    /// <returns>Whether it does; the u of "soliloquy" is no vowel.</returns>
    internal static bool EndsInConsonantY(string word) => word.Length > 1 && word[^1] == LetterY && !IsVowelAt(word, word.Length - 2);

    private static string WithVowelEnding(string word, string ending, EnglishVariety variety)
    {
        ArgumentException.ThrowIfNullOrEmpty(word);

        if (word[^1] == SilentE)
        {
            return word + ending[1..];
        }

        return EndsInConsonantY(word) ? word[..^1] + 'i' + ending : Lengthened(word, variety) + ending;
    }

    // The word with what keeps its last vowel short, or its c hard, before a vowel.
    private static string Lengthened(string word, EnglishVariety variety)
    {
        if (word[^1] == 'c' && word.Length > 1 && IsVowelAt(word, word.Length - 2))
        {
            return word + 'k';
        }

        return Doubles(word, variety) ? word + word[^1] : word;
    }

    private static bool Doubles(string word, EnglishVariety variety)
    {
        if (s_doubling.Contains(word) || (EndsInOneVowelAndAConsonant(word) && VowelGroups(word) == 1))
        {
            return true;
        }

        // The vowels of "dial" and "fuel" are two sounds, so their l follows a single one. "Parallel" has
        // doubled its l already.
        return variety == EnglishVariety.British
            && word[^1] == 'l'
            && word != "parallel"
            && (EndsInOneVowelAndAConsonant(word) || (word.Length > 2 && word[^3..^1] is "ia" or "ua" or "ue"));
    }

    // Whether one vowel letter and one consonant letter that can double end the word: w, x, y and h never do.
    private static bool EndsInOneVowelAndAConsonant(string word) =>
        word.Length > 1
        && EnglishConsonants.Has(word[^1])
        && word[^1] is not ('w' or 'x' or LetterY or 'h')
        && IsVowelAt(word, word.Length - 2)
        && (word.Length == 2 || !IsVowelAt(word, word.Length - 3));

    // A y is a vowel but at the start or before one, and a u after q is not.
    private static bool IsVowelAt(string word, int index) => word[index] switch
    {
        'u' => index == 0 || word[index - 1] != 'q',
        LetterY => index > 0 && (index + 1 == word.Length || !EnglishVowels.Has(word[index + 1])),
        var letter => EnglishVowels.Has(letter),
    };
}
