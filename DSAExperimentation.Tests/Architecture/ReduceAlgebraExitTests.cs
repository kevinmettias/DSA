using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Tests.Architecture;

// IReduceAlgebra gives Exit a default, so nothing in C# makes an algebra that overrides it say so, and an
// order that never raises Exit would take it and answer with every exit missing. This holds the two
// together in every project of the repository: an algebra declares NeedsExit exactly when it declares Exit.
public sealed class ReduceAlgebraExitTests
{
    // Fewer algebras than this means the sweep stopped seeing base lists, not that each one is honest:
    // the repository had 53 files naming the contract when this test was written.
    private const int ExpectedAlgebrasAtLeast = 40;

    private const string Contract = "IReduceAlgebra";

    private static readonly Lazy<List<Algebra>> Sweep = new(FindAlgebras);

    [Fact]
    public void EveryAlgebraWithAnExit_SaysItNeedsOne()
    {
        var offences = Sweep.Value
            .Where(algebra => algebra.DeclaresExit != algebra.DeclaresNeedsExit)
            .Select(algebra => $"{algebra.File}: {algebra.Name} declares Exit={algebra.DeclaresExit}, NeedsExit={algebra.DeclaresNeedsExit}")
            .ToList();

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
    }

    [Fact]
    public void Sweep_FindsAlgebrasOfBothKinds()
    {
        Assert.True(Sweep.Value.Count >= ExpectedAlgebrasAtLeast, $"{Sweep.Value.Count} algebras found.");
        Assert.Contains(Sweep.Value, algebra => algebra is { Name: "ZipReduceAlgebra", DeclaresExit: true });
        Assert.Contains(Sweep.Value, algebra => algebra is { Name: "HooksStep", DeclaresExit: false });
    }

    [Theory]
    [InlineData("struct A : IReduceAlgebra<int, int> { public static int Exit(int s, int n, int d) => s; }", true, false)]
    [InlineData("struct A : IReduceAlgebra<int, int> { public static bool NeedsExit => true; }", false, true)]
    [InlineData("struct A : IReduceAlgebra<int, int> { static int IReduceAlgebra<int, int>.Exit(int s, int n, int d) => s; }", true, false)]
    public void AlgebrasIn_ReadsWhatADeclarationSays(string source, bool declaresExit, bool declaresNeedsExit)
        => Assert.Equal(new Algebra("probe", "A", declaresExit, declaresNeedsExit), Assert.Single(AlgebrasIn("probe", source)));

    private static List<Algebra> FindAlgebras()
    {
        var root = RepositoryFiles.Root();

        return
        [
            .. Directory.EnumerateDirectories(root, "DSAExperimentation*")
                .SelectMany(RepositoryFiles.SourceFilesIn)
                .Select(file => (Path: RepositoryFiles.PathFromRoot(root, file), Source: File.ReadAllText(file)))
                .Where(file => file.Source.Contains(Contract, StringComparison.Ordinal))
                .SelectMany(file => AlgebrasIn(file.Path, file.Source)),
        ];
    }

    private static IEnumerable<Algebra> AlgebrasIn(string file, string source)
        => CSharpSyntaxTree.ParseText(source).GetRoot().DescendantNodes().OfType<TypeDeclarationSyntax>()
            .Where(type => type is not InterfaceDeclarationSyntax && type.BaseList?.Types.Any(IsContract) == true)
            .Select(type => new Algebra(
                file,
                type.Identifier.Text,
                type.Members.OfType<MethodDeclarationSyntax>().Any(method => method.Identifier.Text == "Exit"),
                type.Members.OfType<PropertyDeclarationSyntax>().Any(property => property.Identifier.Text == "NeedsExit")));

    private static bool IsContract(BaseTypeSyntax type)
        => type.Type.DescendantNodesAndSelf().OfType<GenericNameSyntax>().FirstOrDefault()?.Identifier.Text == Contract;

    private sealed record Algebra(string File, string Name, bool DeclaresExit, bool DeclaresNeedsExit);
}
