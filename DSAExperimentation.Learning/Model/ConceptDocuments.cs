namespace DSAExperimentation.Learning.Model;

// A concept's prose lives in an authored Markdown file beside its class (ARCHITECTURE 21.4), named
// for the type. Stating the convention here keeps the project's check and the tests that prove it
// reading one rule rather than two.
internal static class ConceptDocuments
{
    private const string Extension = ".md";

    internal static string PathOf(Type conceptType, string conceptsDirectory) =>
        Path.Combine(conceptsDirectory, conceptType.Name + Extension);

    internal static IReadOnlyList<Type> WithoutDocument(IEnumerable<Type> conceptTypes, string conceptsDirectory) =>
        conceptTypes.Where(conceptType => !HasDocument(conceptType, conceptsDirectory)).ToList();

    private static bool HasDocument(Type conceptType, string conceptsDirectory)
    {
        var path = PathOf(conceptType, conceptsDirectory);

        return File.Exists(path);
    }
}
