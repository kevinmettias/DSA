using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Tests.Architecture;

// Enforces ARCHITECTURE.md section 13's depth rule where it is sharpest: a folder is a contract and a
// subfolder refines it, so no library type implements or extends an interface declared in a folder
// beneath its own. Such a subfolder would hold what its parent refines - the inversion 7c5a74c38
// removed from Games/Sudoku, whose Regions/ held the partitions the grids above it implemented. A
// contract from the type's own folder, an ancestor or a sibling is not judged here: those are a tier
// refining its own contract and a structure using another family's. Names bind through the compiled
// library, so two types that share a simple name are never confused.
public sealed class DepthLayoutTests
{
    // Fewer cross-folder edges than this means the sweep stopped seeing base lists, not that the layout
    // is clean: the library had 143 when this test was written.
    private const int ExpectedCrossFolderEdgesAtLeast = 100;

    // Every library type's base-list interfaces that the library itself declares, found once.
    private static readonly Lazy<List<Edge>> Sweep = new(FindEdges);

    [Fact]
    public void NoType_ImplementsAContractDeclaredBeneathItsFolder()
    {
        var offences = Sweep.Value
            .Where(edge => IsBeneath(edge.ContractFolder, edge.TypeFolder))
            .Select(edge => edge.Describe())
            .Distinct()
            .ToList();

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
    }

    // A sweep that saw no base list would report no inversion while checking nothing.
    [Fact]
    public void Sweep_FindsContractsImplementedAcrossFolders()
    {
        var crossFolder = Sweep.Value.Count(edge => edge.TypeFolder != edge.ContractFolder);

        Assert.True(crossFolder >= ExpectedCrossFolderEdgesAtLeast, $"{crossFolder} cross-folder edges found.");
    }

    [Theory]
    [InlineData("Domain/Games/Sudoku/Regions", "Domain/Games/Sudoku", true)]
    [InlineData("Domain/Games/Sudoku", "Domain/Games/Sudoku", false)]
    [InlineData("DataStructures/Graphs", "DataStructures/Graphs/Dags/Trees", false)]
    [InlineData("DataStructures/Graphs/Automata", "DataStructures/Graphs/Dags/Trees/Tries", false)]
    [InlineData("Domain/Games/SudokuVariants", "Domain/Games/Sudoku", false)]
    public void IsBeneath_MeansAStrictSubfolder(string contractFolder, string typeFolder, bool beneath)
        => Assert.Equal(beneath, IsBeneath(contractFolder, typeFolder));

    [Fact]
    public void FunctionalSuccessor_IsWitnessedFromItsGraphTierAndNotFromBeneathIt()
    {
        var edges = Sweep.Value.Where(edge => edge.Contract == "ITrySuccessor").ToList();
        var linked = edges.Single(edge =>
            edge.Type == "LinkedSuccessors" && edge.TypeFolder == "DataStructures/Sequences/Linked");
        var parentStep = edges.Single(edge =>
            edge.Type == "IParentStep" && edge.TypeFolder == "DataStructures/Graphs/Dags/Trees");

        Assert.Equal("DataStructures/Graphs", linked.ContractFolder);
        Assert.Equal("DataStructures/Graphs", parentStep.ContractFolder);
        Assert.All(edges, edge => Assert.False(IsBeneath(edge.ContractFolder, edge.TypeFolder)));
    }

    private static bool IsBeneath(string contractFolder, string typeFolder)
        => contractFolder.StartsWith(typeFolder + "/", StringComparison.Ordinal);

    private static List<Edge> FindEdges()
    {
        var compilation = RepositoryCompilation.Framework;
        var library = Path.Combine(RepositoryFiles.Root(), RepositoryCompilation.FrameworkProject);
        var edges = new List<Edge>();
        foreach (var tree in compilation.SyntaxTrees)
        {
            if (FolderOf(library, tree.FilePath) is not { } typeFolder)
            {
                continue;
            }

            var model = compilation.GetSemanticModel(tree);
            foreach (var declaration in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
            {
                if (declaration.BaseList is null || model.GetDeclaredSymbol(declaration) is not { } type)
                {
                    continue;
                }

                foreach (var baseType in declaration.BaseList.Types)
                {
                    if (model.GetTypeInfo(baseType.Type).Type is not INamedTypeSymbol { TypeKind: TypeKind.Interface } contract)
                    {
                        continue;
                    }

                    foreach (var reference in contract.OriginalDefinition.DeclaringSyntaxReferences)
                    {
                        if (FolderOf(library, reference.SyntaxTree.FilePath) is { } contractFolder)
                        {
                            edges.Add(new Edge(type.Name, typeFolder, contract.Name, contractFolder));
                        }
                    }
                }
            }
        }

        return edges;
    }

    // A source file's folder relative to the library, forward-slashed; null for a file outside it,
    // such as the generated global usings.
    private static string? FolderOf(string library, string filePath)
    {
        if (!Path.IsPathRooted(filePath))
        {
            return null;
        }

        var relative = Path.GetRelativePath(library, Path.GetDirectoryName(filePath)!).Replace('\\', '/');
        return relative.StartsWith("..", StringComparison.Ordinal) ? null : relative;
    }

    private sealed record Edge(string Type, string TypeFolder, string Contract, string ContractFolder)
    {
        public string Describe()
            => $"{TypeFolder}: {Type} implements {Contract}, which is declared beneath it in {ContractFolder}";
    }
}
