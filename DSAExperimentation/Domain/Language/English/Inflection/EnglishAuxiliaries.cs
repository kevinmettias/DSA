using System.Collections.Frozen;
using System.Collections.Immutable;

namespace DSAExperimentation.Domain.Language.English.Inflection;

// "Not" is a word of its own, but the ending -n't is an inflection: only auxiliary verbs take it, some
// change with it ("won't", "shan't", "can't"), and "am" has none in the standard language (Zwicky and
// Pullum, "Cliticization vs. inflection: English n't", Language 59, 1983). The modal verbs are auxiliaries
// that take no -s and have no participles, so a present and a past are all the forms they have.
/// <summary>English's auxiliary verbs: the modals, and the negative forms with -n't.</summary>
public static class EnglishAuxiliaries
{
    private const string Ending = "n't";

    // The forms that take the ending as they are.
    private static readonly FrozenSet<string> s_unchanged =
        WordTable.WordsOf("are is was were have has had do does did could might must need dare ought should would");

    /// <summary>The modal verbs' presents, each with its past, empty for the two that have none.</summary>
    public static ImmutableArray<(string Present, string Past)> Modals { get; } =
        [("can", "could"), ("may", "might"), ("shall", "should"), ("will", "would"), ("must", ""), ("ought", "")];

    /// <summary>Finds the negative of an auxiliary verb's form.</summary>
    /// <param name="form">The form, lowercase: "is", "will".</param>
    /// <param name="negative">Its negative, "isn't" or "won't"; empty when it has none.</param>
    /// <returns>Whether it has one; "am", "may" and every full verb have none.</returns>
    public static bool TryNegate(string form, out string negative)
    {
        negative = form switch
        {
            "can" => "can't",
            "shall" => "shan't",
            "will" => "won't",
            _ => s_unchanged.Contains(form) ? form + Ending : "",
        };

        return negative.Length > 0;
    }
}
