using DSAExperimentation.Domain.Language.Grammar;

namespace DSAExperimentation.Domain.Language.English.Inflection;

// A verb has at most five forms, the plain one, the third person singular present, the past and the two
// participles, and only "be", with eight, tells more persons apart. Everything follows from the principal
// parts and the spelling of -s and -ing but "has" and the forms of "be". The modal verbs agree with nothing
// and have no participles, so they are not here (EnglishAuxiliaries).
/// <summary>The forms of English verbs.</summary>
public static class EnglishVerbs
{
    private const string Be = "be";
    private const string Have = "have";

    /// <summary>Finds a verb's principal parts, regular or not.</summary>
    /// <param name="verb">The plain form, lowercase.</param>
    /// <param name="variety">In whose English.</param>
    /// <returns>The plain form, the past and the past participle.</returns>
    public static VerbParts PartsOf(string verb, EnglishVariety variety)
    {
        if (IrregularVerbs.TryFind(verb, variety, out var parts))
        {
            return parts;
        }

        var past = SuffixSpelling.WithEd(verb, variety);

        return new(verb, past, past);
    }

    /// <summary>Finds the form that goes with a subject.</summary>
    /// <param name="verb">The plain form, lowercase, of a verb that is not modal.</param>
    /// <param name="tense">The tense.</param>
    /// <param name="person">The subject's person.</param>
    /// <param name="number">The subject's number.</param>
    /// <param name="variety">In whose English.</param>
    /// <returns>The form: "goes" for the third person singular present, "went" for any past.</returns>
    public static string Finite(string verb, GrammaticalTense tense, GrammaticalPerson person, GrammaticalNumber number, EnglishVariety variety)
    {
        if (verb == Be)
        {
            return FormOfBe(tense, person, number);
        }

        if (tense == GrammaticalTense.Past)
        {
            return PartsOf(verb, variety).Past;
        }

        var isThirdSingular = number == GrammaticalNumber.Singular && person == GrammaticalPerson.Third;

        return isThirdSingular ? ThirdSingular(verb) : verb;
    }

    /// <summary>Finds the form that follows "is": "going".</summary>
    /// <param name="verb">The plain form, lowercase.</param>
    /// <param name="variety">Whose spelling.</param>
    /// <returns>The present participle.</returns>
    public static string PresentParticiple(string verb, EnglishVariety variety) => SuffixSpelling.WithIng(verb, variety);

    private static string ThirdSingular(string verb) => verb == Have ? "has" : SuffixSpelling.WithS(verb);

    // "You" takes the plural's form for one as for many.
    private static string FormOfBe(GrammaticalTense tense, GrammaticalPerson person, GrammaticalNumber number)
    {
        var isPlural = number == GrammaticalNumber.Plural || person == GrammaticalPerson.Second;

        if (tense == GrammaticalTense.Past)
        {
            return isPlural ? "were" : "was";
        }

        return isPlural ? "are" : person == GrammaticalPerson.First ? "am" : "is";
    }
}
