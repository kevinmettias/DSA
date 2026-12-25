using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Tests.Architecture;

// Enforces ARCHITECTURE.md section 13's placement rule for graph computations (owner, 2026-12-06; Program Y,
// rule 2): a computation lives with the contract it establishes, or else with the weakest it requires, read off
// its generic constraints. A contract's tier is the depth of the folder that declares it - Graphs/,
// Graphs/Acyclic/, Graphs/Acyclic/Forests/ or Graphs/Acyclic/Forests/Trees/ in Relations/ - so a refined
// contract counts at its own depth. An entry point requires the strongest tier among its own constraints and its
// type's; a type requires the weakest tier among its entry points, so a type whose entry points at several tiers
// run one engine sits at its weakest, as Reduce and the traversals do, and a forwarding overload at the same or a
// stronger tier moves nothing. Structures and computations share the tree now, so only static classes are judged:
// a structure is placed by the shape it is built from, which may add a guarantee its constraints do not ask for.
// A computation that establishes a guarantee, and a precondition no constraint can express, are declared below
// with their reasons and replace the computed tier. The test judges placement, never mathematical correctness,
// and stays apart from DepthLayoutTests, which judges interface base lists.
public sealed class AlgorithmTierTests
{
    private const string GraphComputations = "Relations/Graphs";

    // Fewer judged types than this means the sweep stopped reading constraints, not that every algorithm is
    // placed well: it judged 48 when this test was written.
    private const int ExpectedJudgedTypesAtLeast = 40;

    private static readonly string[] TierNames = ["graph", "DAG", "forest", "tree"];

    // Each guarantee's folder.
    private static readonly (string Folder, int Tier)[] TierRoots =
    [
        ("Relations/Graphs", 0),
        ("Relations/Graphs/Acyclic", 1),
        ("Relations/Graphs/Acyclic/Forests", 2),
        ("Relations/Graphs/Acyclic/Forests/Trees", 3),
    ];

    // What a constraint cannot state, by type full name: the tier the type's computation establishes or requires,
    // and why.
    private static readonly Dictionary<string, (int Tier, string Reason)> SemanticPreconditions = new()
    {
        ["DSAExperimentation.Relations.Graphs.Acyclic.Orderings.TopologicalSort"] =
            (1, "it takes any graph, and an ordering of every vertex exists exactly when the graph has no cycle"),
        ["DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.TreeShapeCheck"] =
            (3, "it takes edges, or a forest's parent step, and returns the one root that makes them a tree"),
    };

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
    public void Sweep_JudgesTheGraphComputations() =>
        Assert.True(Sweep.Value.Count >= ExpectedJudgedTypesAtLeast, $"{Sweep.Value.Count} types judged.");

    [Fact]
    public void SemanticPreconditions_NameJudgedTypes() =>
        Assert.All(
            SemanticPreconditions.Keys,
            type => Assert.Contains(Sweep.Value, placement => placement.Type == type));

    [Theory]
    [InlineData("Relations/Graphs", 0)]
    [InlineData("Relations/Graphs/Properties", 0)]
    [InlineData("Relations/Graphs/Acyclic", 1)]
    [InlineData("Relations/Graphs/Acyclic/Orderings", 1)]
    [InlineData("Relations/Graphs/Acyclic/Folding", 1)]
    [InlineData("Relations/Graphs/Acyclic/Forests", 2)]
    [InlineData("Relations/Graphs/Acyclic/Forests/Trees/Folding", 3)]
    [InlineData("Relations/Graphs/Acyclic/Forests/Trees/Binary", 3)]
    public void TierOf_IsTheDepthBeneathGraphs(string folder, int tier) => Assert.Equal(tier, TierOf(folder));

    [Theory]
    [InlineData("DataStructures/Sequences")]
    [InlineData("Algorithms/Search/GameSearch")]
    [InlineData("Domain/Mathematics/Algebra")]
    public void TierOf_IsNoneOutsideTheGraphFamilies(string folder) => Assert.Null(TierOf(folder));

    [Fact]
    public void FunctionalSuccessor_IsDeclaredAtGraphTier_AndParentStepRefinesItAtForestTier()
    {
        var compilation = RepositoryCompilation.Framework;
        var library = Path.Combine(RepositoryFiles.Root(), RepositoryCompilation.FrameworkProject);
        var successor = compilation.GetTypeByMetadataName("DSAExperimentation.Relations.Graphs.ITrySuccessor`1");
        var parentStep = compilation.GetTypeByMetadataName(
            "DSAExperimentation.Relations.Graphs.Acyclic.Forests.IParentStep`1");

        Assert.NotNull(successor);
        Assert.NotNull(parentStep);
        Assert.Equal("Relations/Graphs", DeclarationFolderOf(successor!, library));
        Assert.Equal("Relations/Graphs/Acyclic/Forests", DeclarationFolderOf(parentStep!, library));
        Assert.Contains(
            parentStep!.Interfaces,
            contract => SymbolEqualityComparer.Default.Equals(contract.OriginalDefinition, successor));
        Assert.Empty(parentStep.GetMembers());
    }

    private static string? DeclarationFolderOf(INamedTypeSymbol type, string library) =>
        type.DeclaringSyntaxReferences
            .Select(reference => FolderOf(library, reference.SyntaxTree.FilePath))
            .Single();

    // The tier a folder names: none outside the graphs, otherwise how far beneath Graphs/ it sits.
    private static int? TierOf(string folder)
    {
        int? deepest = null;

        foreach (var (root, tier) in TierRoots)
        {
            if (IsAtOrUnder(folder, root))
            {
                deepest = Strongest(deepest, tier);
            }
        }

        return deepest;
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
            if (FolderOf(library, tree.FilePath) is not { } folder || !IsAtOrUnder(folder, GraphComputations))
            {
                continue;
            }

            var model = compilation.GetSemanticModel(tree);
            foreach (var declaration in tree.GetRoot().DescendantNodes().OfType<BaseTypeDeclarationSyntax>())
            {
                // A nested type belongs to its container, a partial type is judged once, and a structure is not judged.
                if (declaration.Parent is BaseTypeDeclarationSyntax
                    || model.GetDeclaredSymbol(declaration) is not INamedTypeSymbol { IsStatic: true } type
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
