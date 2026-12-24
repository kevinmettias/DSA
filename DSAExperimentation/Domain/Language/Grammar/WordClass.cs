namespace DSAExperimentation.Domain.Language.Grammar;

// The open classes, those that take in new words and so inflect new words by rule. The closed classes,
// pronouns, prepositions and the rest, are lists, and come with whatever needs one.
/// <summary>A part of speech whose words inflect.</summary>
public enum WordClass
{
    /// <summary>A noun, which has a number: "child", "children".</summary>
    Noun,

    /// <summary>A verb, which has a tense and agrees with its subject: "go", "goes", "went".</summary>
    Verb,

    /// <summary>An adjective, which can be compared: "big", "bigger", "biggest".</summary>
    Adjective,

    /// <summary>An adverb, which can be compared: "soon", "sooner", "soonest".</summary>
    Adverb,
}
