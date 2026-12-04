namespace DSAExperimentation.Learning.Model;

// Where a family definition's record and its authored prose live (ARCHITECTURE 21.7, P1.6). Both are
// named with FamilyNames.KebabCase beside the record under Families, and one rule here reads them, so
// the definition check and the study renderer cannot come to look in two different places.
internal static class FamilyDocuments
{
    internal const string FolderName = "Families";

    private const string DocumentExtension = ".md";

    private const string SourceExtension = ".cs";

    internal static string PathOf(ConceptFamily family, string familiesDirectory) =>
        Path.Combine(familiesDirectory, FamilyNames.KebabCase(family) + DocumentExtension);

    internal static string SourcePathOf(ConceptFamily family, string familiesDirectory) =>
        Path.Combine(familiesDirectory, FamilyNames.KebabCase(family) + SourceExtension);

    internal static IReadOnlyList<ConceptFamily> WithoutDocument(
        IEnumerable<FamilyDefinition> definitions,
        string familiesDirectory) =>
        definitions.Where(definition =>
            {
                var path = PathOf(definition.Family, familiesDirectory);
                return !File.Exists(path);
            })
            .Select(definition => definition.Family)
            .ToList();

    internal static IReadOnlyList<ConceptFamily> WithoutSource(
        IEnumerable<FamilyDefinition> definitions,
        string familiesDirectory) =>
        definitions.Where(definition =>
            {
                var path = SourcePathOf(definition.Family, familiesDirectory);
                return !File.Exists(path);
            })
            .Select(definition => definition.Family)
            .ToList();

    internal static string DocumentOf(FamilyDefinition definition, string familiesDirectory)
    {
        var path = PathOf(definition.Family, familiesDirectory);

        return File.ReadAllText(path);
    }
}
