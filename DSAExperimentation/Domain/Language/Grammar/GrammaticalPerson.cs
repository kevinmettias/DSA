namespace DSAExperimentation.Domain.Language.Grammar;

/// <summary>Whom a verb's subject stands for.</summary>
public enum GrammaticalPerson
{
    /// <summary>The speaker: "I am".</summary>
    First,

    /// <summary>The one spoken to: "you are".</summary>
    Second,

    /// <summary>Anyone or anything else: "it is".</summary>
    Third,
}
