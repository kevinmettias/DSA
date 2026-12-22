using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Tests.Architecture;

// Enforces ARCHITECTURE.md section 13's placement rule for graph algorithms (owner, 2026-12-06): an
// algorithm's folder names the minimum topology guarantee its computation requires, read off its generic
// constraints. A contract's tier is the depth of the folder that declares it - Graphs/, Graphs/Dags/ or
// Graphs/Dags/Trees/, in DataStructures/ or Algorithms/ - so a refined contract counts at its own depth
// and an algorithm-side contract (a fold strategy, a binary order) at the depth it was placed. An entry
// point requires the strongest tier among its own constraints and its type's; a type requires the weakest
// tier among its entry points, so a type whose entry points at several tiers run one engine sits at its
// weakest, as Reduce and the traversals do, and a forwarding overload at the same or a stronger tier moves
// nothing. A precondition no constraint can express is declared in SemanticPreconditions with its reason
// and replaces the computed tier. The test judges placement, never mathematical correctness, and stays
// apart from DepthLayoutTests, which judges interface base lists.
public sealed class AlgorithmTierTests
{
    private const string GraphAlgorithms = "Algorithms/Graphs";

    // Fewer judged types than this means the sweep stopped reading constraints, not that every algorithm is
    // placed well: it judged 48 when this test was written.
    private const int ExpectedJudgedTypesAtLeast = 40;

    private static readonly string[] TierNames = ["graph", "DAG", "tree"];

    // Preconditions a constraint cannot state, by type full name: the tier the type's computation requires
    // and why. Empty while every requirement is a constraint.
    private static readonly Dictionary<string, (int Tier, string Reason)> SemanticPreconditions = [];

    private static readonly Lazy<List<Placement>> Sweep = new(FindPlacements);

    [Fact]
    public void EveryGraphAlgorithm_SitsAtTheTierItRequires()
    {
        var offences = Sweep.Value
            .Where(placement => placement.FolderTier != placement.RequiredTier)
            .Select(placement => placement.Describe())
            .ToList();

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
    }

    // A sweep that read no constraint would report no misplacement while judging nothing.
    [Fact]
    public void Sweep_JudgesTheGraphAlgorithms() =>
        Assert.True(Sweep.Value.Count >= ExpectedJudgedTypesAtLeast, $"{Sweep.Value.Count} types judged.");

    [Fact]
    public void SemanticPreconditions_NameJudgedTypes() =>
        Assert.All(
            SemanticPreconditions.Keys,
            type => Assert.Contains(Sweep.Value, placement => placement.Type == type));

    [Theory]
    [InlineData("Algorithms/Graphs", 0)]
    [InlineData("Algorithms/Graphs/TopologicalSort", 0)]
    [InlineData("Algorithms/Graphs/Dags/Folding", 1)]
    [InlineData("Algorithms/Graphs/Dags/Trees/Folding", 2)]
    [InlineData("DataStructures/Graphs/Properties", 0)]
    [InlineData("DataStructures/Graphs/Dags", 1)]
    [InlineData("DataStructures/Graphs/Dags/Trees/Binary", 2)]
    public void TierOf_IsTheDepthBeneathGraphs(string folder, int tier) => Assert.Equal(tier, TierOf(folder));

    [Theory]
    [InlineData("DataStructures/Sequences")]
    [InlineData("Algorithms/Search/GameSearch")]
    [InlineData("Domain/Mathematics/Algebra")]
    public void TierOf_IsNoneOutsideTheGraphFamilies(string folder) => Assert.Null(TierOf(folder));

    [Fact]
    public void FunctionalSuccessor_IsDeclaredAtGraphTier_AndParentStepRefinesItAtTreeTier()
    {
        var compilation = RepositoryCompilation.Framework;
        var library = Path.Combine(RepositoryFiles.Root(), RepositoryCompilation.FrameworkProject);
        var successor = compilation.GetTypeByMetadataName("DSAExperimentation.DataStructures.Graphs.ITrySuccessor`1");
        var parentStep = compilation.GetTypeByMetadataName(
            "DSAExperimentation.DataStructures.Graphs.Dags.Trees.IParentStep`1");

        Assert.NotNull(successor);
        Assert.NotNull(parentStep);
        Assert.Equal("DataStructures/Graphs", DeclarationFolderOf(successor!, library));
        Assert.Equal("DataStructures/Graphs/Dags/Trees", DeclarationFolderOf(parentStep!, library));
        Assert.Contains(
            parentStep!.Interfaces,
            contract => SymbolEqualityComparer.Default.Equals(contract.OriginalDefinition, successor));
        Assert.Empty(parentStep.GetMembers());
    }

    private static string? DeclarationFolderOf(INamedTypeSymbol type, string library) =>
        type.DeclaringSyntaxReferences
            .Select(reference => FolderOf(library, reference.SyntaxTree.FilePath))
            .Single();

    // The tier a folder names: none outside the two graph families, otherwise how far beneath Graphs/ it sits.
    private static int? TierOf(string folder)
    {
        foreach (var root in (string[])["DataStructures/Graphs", "Algorithms/Graphs"])
        {
            if (!IsAtOrUnder(folder, root))
            {
                continue;
            }

            return IsAtOrUnder(folder, root + "/Dags/Trees") ? 2 : IsAtOrUnder(folder, root + "/Dags") ? 1 : 0;
        }

        return null;
    }

    private static bool IsAtOrUnder(string folder, string root) =>
        folder == root || folder.StartsWith(root + "/", StringComparison.Ordinal);

    private static List<Placement> FindPlacements()
    {
        var compilation = RepositoryCompilation.Framework;
        var library = Path.Combine(RepositoryFiles.Root(), RepositoryCompilation.FrameworkProject);
        var judged = new HashSet<INamedTypeSymbol>(SymbolEqualityComparer.Default);
        var placements = new List<Placement>();

        foreach (var tree in compilation.SyntaxTrees)
        {
            if (FolderOf(library, tree.FilePath) is not { } folder || !IsAtOrUnder(folder, GraphAlgorithms))
            {
                continue;
            }

            var model = compilation.GetSemanticModel(tree);
            foreach (var declaration in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
            {
                // A nested type belongs to its container, and a partial type is judged once.
                if (declaration.Parent is BaseTypeDeclarationSyntax
                    || model.GetDeclaredSymbol(declaration) is not INamedTypeSymbol type
                    || !judged.Add(type))
                {
                    continue;
                }

                var name = type.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat).Replace("global::", string.Empty);
                var required = SemanticPreconditions.TryGetValue(name, out var declared)
                    ? declared.Tier
                    : RequiredTierOf(type, library);
                if (required is not { } tier)
                {
                    continue;
                }

                placements.Add(new Placement(name, folder, TierOf(folder)!.Value, tier));
            }
        }

        return placements;
    }

    // The weakest tier among the type's entry points, each entry point requiring the strongest tier among its
    // own constraints and the type's; null when no constraint names a graph contract.
    private static int? RequiredTierOf(INamedTypeSymbol type, string library)
    {
        var typeTier = StrongestTierOf(type.TypeParameters, library);
        int? weakest = null;

        foreach (var method in type.GetMembers().OfType<IMethodSymbol>())
        {
            var isEntryPoint = !method.IsImplicitlyDeclared
                && (method.DeclaredAccessibility != Accessibility.Private || method.ExplicitInterfaceImplementations.Length > 0);
            if (!isEntryPoint)
            {
                continue;
            }

            var tier = Strongest(typeTier, StrongestTierOf(method.TypeParameters, library));
            if (tier is { } value)
            {
                weakest = weakest is { } current ? Math.Min(current, value) : value;
            }
        }

        return weakest ?? typeTier;
    }

    private static int? StrongestTierOf(IEnumerable<ITypeParameterSymbol> parameters, string library)
    {
        int? strongest = null;

        foreach (var constraint in parameters.SelectMany(parameter => parameter.ConstraintTypes).OfType<INamedTypeSymbol>())
        {
            foreach (var reference in constraint.OriginalDefinition.DeclaringSyntaxReferences)
            {
                if (FolderOf(library, reference.SyntaxTree.FilePath) is { } folder)
                {
                    strongest = Strongest(strongest, TierOf(folder));
                }
            }
        }

        return strongest;
    }

    private static int? Strongest(int? first, int? second) =>
        first is { } a && second is { } b ? Math.Max(a, b) : first ?? second;

    // A source file's folder relative to the library, forward-slashed; null for a file outside it.
    private static string? FolderOf(string library, string filePath)
    {
        if (!Path.IsPathRooted(filePath))
        {
            return null;
        }

        var relative = Path.GetRelativePath(library, Path.GetDirectoryName(filePath)!).Replace('\\', '/');
        return relative.StartsWith("..", StringComparison.Ordinal) ? null : relative;
    }

    private sealed record Placement(string Type, string Folder, int FolderTier, int RequiredTier)
    {
        public string Describe()
        {
            var reason = SemanticPreconditions.TryGetValue(Type, out var declared) ? $" ({declared.Reason})" : string.Empty;
            return $"{Folder}: {Type} sits at the {TierNames[FolderTier]} tier but requires the {TierNames[RequiredTier]} tier{reason}";
        }
    }
}
