namespace DSAExperimentation.Experiments.Generators;

// What the arm generator writes beside an arm's text: the generated source's ending, the baseline's argument, and the
// reasons it refuses a marked class that need no symbol's name.
internal static class ArmGeneratorConstants
{
    /// <summary>The generated source's ending, and its whole hint name when no class is marked.</summary>
    public const string HintName = "ArmConfigurations.g.cs";

    /// <summary>The Benchmark attribute's argument on the baseline arm.</summary>
    public const string BaselineArgument = "(Baseline = true)";

    /// <summary>Why an attribute on anything but a class is refused.</summary>
    public const string MarksNoClass = "marks no class";

    /// <summary>Why an attribute naming no family is refused.</summary>
    public const string NamesNoFamily = "names no family";

    /// <summary>Why a nested class is refused.</summary>
    public const string IsNested = "is nested; a benchmark class is a top-level class";

    /// <summary>Why a class with no usable template is refused.</summary>
    public const string HasNoTemplate =
        "declares no [ArmTemplate] method of one type parameter and one parameter whose body is one expression";
}
