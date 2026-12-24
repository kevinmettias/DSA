using System.Collections.Immutable;
using DSAExperimentation.Domain.Language.Grammar;

namespace DSAExperimentation.Domain.Language.English.Inflection;

/// <summary>Every form of a word: what a dictionary lists once and a text may hold in any of.</summary>
public static class EnglishForms
{
    /// <summary>Lists a word's forms, each once.</summary>
    /// <param name="word">The word as a dictionary lists it, lowercase.</param>
    /// <param name="wordClass">Its class, since "saw" the noun and "saw" the verb inflect differently.</param>
    /// <param name="variety">In whose English.</param>
    /// <returns>The forms, the word itself first: "go", "goes", "went", "gone", "going".</returns>
    public static ImmutableArray<string> Of(string word, WordClass wordClass, EnglishVariety variety)
    {
        IEnumerable<string> forms = wordClass switch
        {
            WordClass.Noun => [word, EnglishNouns.Plural(word)],
            WordClass.Verb => FormsOfVerb(word, variety),
            _ => Enum.GetValues<ComparisonDegree>().Select(degree => EnglishComparison.At(word, degree, variety)),
        };

        return [.. forms.Distinct(StringComparer.Ordinal)];
    }

    // The present before the past, and in each the singular's persons before the plural's.
    private static IEnumerable<string> FormsOfVerb(string verb, EnglishVariety variety)
    {
        yield return verb;

        foreach (var tense in Enum.GetValues<GrammaticalTense>())
        {
            foreach (var number in Enum.GetValues<GrammaticalNumber>())
            {
                foreach (var person in Enum.GetValues<GrammaticalPerson>())
                {
                    yield return EnglishVerbs.Finite(verb, tense, person, number, variety);
                }
            }
        }

        yield return EnglishVerbs.PartsOf(verb, variety).PastParticiple;
        yield return EnglishVerbs.PresentParticiple(verb, variety);
    }
}
