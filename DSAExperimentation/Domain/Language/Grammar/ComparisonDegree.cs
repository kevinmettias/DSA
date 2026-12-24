namespace DSAExperimentation.Domain.Language.Grammar;

/// <summary>How far a quality is compared.</summary>
public enum ComparisonDegree
{
    /// <summary>Not compared: "big".</summary>
    Positive,

    /// <summary>More than another: "bigger".</summary>
    Comparative,

    /// <summary>More than every other: "biggest".</summary>
    Superlative,
}
