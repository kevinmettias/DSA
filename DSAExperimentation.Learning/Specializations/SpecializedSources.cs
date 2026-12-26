using DSAExperimentation.Learning.Pages;

namespace DSAExperimentation.Learning.Specializations;

/// <summary>Everything in the repository that is written out from a general algorithm.</summary>
internal static class SpecializedSources
{
    /// <summary>The command that writes it.</summary>
    public const string RefreshCommand = "dotnet run --project DSAExperimentation.Learning -- specialize";

    /// <summary>Each file, with its place in the repository.</summary>
    public static IReadOnlyList<GeneratedPage> Render() => [.. FixedTransformSources.Render(), .. BinaryFoldSources.Render(), .. LineWalkSources.Render()];
}
