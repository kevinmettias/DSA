namespace DSAExperimentation.Tests.Architecture;

// What NamespaceDeclarations reads as a file's namespaces, stated as cases. The layering test
// passes a file only when this finds nothing outside the file's tier.
public sealed partial class NamespaceDeclarationsTests
{
    private const string Algorithms = "DSAExperimentation.Relations";

    // The container itself, a namespace inside it in either form, and a comment, which declares
    // nothing.
    public static TheoryData<string> SourcesThatStayInsideRelations =>
        new()
        {
            "namespace DSAExperimentation.Relations;",
            "namespace DSAExperimentation.Relations.Maps;",
            "namespace DSAExperimentation.Relations.Maps\n{\n}",
            "// namespace DSAExperimentation.Products.Sequences;\nnamespace DSAExperimentation.Relations.Maps;",
        };

    // Another family's namespace, the root, a sibling that merely shares the prefix, the second of two
    // declarations, and no declaration at all - each with the one namespace found outside.
    public static TheoryData<string, string> SourcesThatLeaveRelations =>
        new()
        {
            { "namespace DSAExperimentation.Products.Sequences;", "DSAExperimentation.Products.Sequences" },
            { "namespace DSAExperimentation;", "DSAExperimentation" },
            { "namespace DSAExperimentation.RelationsExtras;", "DSAExperimentation.RelationsExtras" },
            {
                "namespace DSAExperimentation.Relations.Maps { }\nnamespace DSAExperimentation.Products.Sequences { }",
                "DSAExperimentation.Products.Sequences"
            },
            { "internal static class Loose { }", NamespaceDeclarations.Global },
        };

    [Theory]
    [MemberData(nameof(SourcesThatStayInsideRelations))]
    public void OutsideOf_FindsNothingInTheContainerOrWithinIt(string source)
        => Assert.Empty(NamespaceDeclarations.OutsideOf(Algorithms, RepositoryFiles.CodeOf(source)));

    [Theory]
    [MemberData(nameof(SourcesThatLeaveRelations))]
    public void OutsideOf_FindsTheOneDeclarationBeyondTheContainer(string source, string outside)
        => Assert.Equal(outside, Assert.Single(NamespaceDeclarations.OutsideOf(Algorithms, RepositoryFiles.CodeOf(source))));
}
