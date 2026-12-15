namespace DSAExperimentation.Experiments.Generators;

// What the law generator writes when it cannot read a marked class: the hint name of a source with no class to name it
// for, and the reasons that need no symbol's name. A reason naming a family or a suite is written where it is found.
internal static class LawGeneratorConstants
{
    /// <summary>The generated source's ending, and its whole hint name when no class is marked.</summary>
    public const string HintName = "LawConfigurations.g.cs";

    /// <summary>Why an attribute on anything but a class is refused.</summary>
    public const string MarksNoClass = "marks no class";

    /// <summary>Why an attribute naming no family is refused.</summary>
    public const string NamesNoFamily = "names no family";

    /// <summary>Why a nested class is refused.</summary>
    public const string IsNested = "is nested; a law holder is a top-level class";
}
