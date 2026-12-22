using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Tests.Architecture;

// Program V's structural-tree rules, made executable: the mathematics tree has the five primitive
// roots (Algebra, Category, Measure, Relation, Topology), dissolved field names never return as
// folders, no subject or contract is duplicated between Domain/Mathematics and Algorithms, and a
// cross-structure relation uses an interface witness rather than subclassing another folder's class.
public sealed class ProgramVLayoutTests
{
    private static readonly string[] PrimitiveRoots = ["Algebra", "Category", "Measure", "Relation", "Topology"];

    private static readonly string[] DissolvedFieldNames =
    [
        "Codes", "Combinatorics", "Complexity", "Computability", "Constraints", "Convexity", "Differential",
        "Economics", "ExtendedReals", "GameTheory", "Geometry", "Homotopy", "Lattices", "Logic", "Metrics",
        "ModelTheory", "Modular", "NumberSystems", "NumberTheory", "Numerals", "Optimization", "Order",
        "Polyominoes", "Probability", "ProofTheory", "SetTheory", "Surfaces", "Symmetry",
    ];

    private static readonly Regex InterfaceDeclaration = new(
        @"\bpublic\s+(?:sealed\s+)?interface\s+(\w+)",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    [Fact]
    public void MathematicsTree_HasOnlyTheFivePrimitiveRoots()
    {
        var root = Path.Combine(RepositoryFiles.Root(), RepositoryCompilation.FrameworkProject, "Domain", "Mathematics");

        Assert.Equal(
            PrimitiveRoots.Order(StringComparer.Ordinal).ToArray(),
            TopLevelDirectoriesWithSources(root).Order(StringComparer.Ordinal).ToArray());
    }

    [Fact]
    public void DissolvedFieldNames_DoNotReturnAsMathematicsFolders()
    {
        var root = Path.Combine(RepositoryFiles.Root(), RepositoryCompilation.FrameworkProject, "Domain", "Mathematics");
        var offences = FieldFolderOffences(root).ToList();

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
        Assert.NotEmpty(FieldFolderOffencesFor(["Algebra", "Geometry"]));
        Assert.NotEmpty(FieldFolderOffencesFor(["Algebra", "Rings", "NumberTheory"]));
    }

    [Fact]
    public void NoSubjectOrContract_IsDuplicatedAcrossMathematicsAndAlgorithms()
    {
        var framework = Path.Combine(RepositoryFiles.Root(), RepositoryCompilation.FrameworkProject);
        var mathematics = Path.Combine(framework, "Domain", "Mathematics");
        var algorithms = Path.Combine(framework, "Algorithms");

        var duplicateSubjects = TopLevelDirectoriesWithSources(mathematics)
            .Intersect(TopLevelDirectoriesWithSources(algorithms), StringComparer.Ordinal)
            .ToList();
        Assert.True(duplicateSubjects.Count == 0, "Duplicate subject folders: " + string.Join(", ", duplicateSubjects));

        var mathContracts = InterfaceNamesIn(mathematics);
        var algorithmContracts = InterfaceNamesIn(algorithms);
        var duplicateContracts = mathContracts.Intersect(algorithmContracts, StringComparer.Ordinal).ToList();
        Assert.True(duplicateContracts.Count == 0, "Duplicate contracts: " + string.Join(", ", duplicateContracts));

        Assert.Equal(["IBeta"], DuplicateContracts(["IAlpha", "IBeta"], ["IBeta", "IGamma"]));
    }

    [Fact]
    public void CrossStructureRelations_UseInterfaceWitnessesNotCrossFolderSubclassing()
    {
        var compilation = RepositoryCompilation.Framework;
        var framework = Path.Combine(RepositoryFiles.Root(), RepositoryCompilation.FrameworkProject);
        var offences = new List<string>();

        foreach (var tree in compilation.SyntaxTrees)
        {
            if (FolderOf(framework, tree.FilePath) is not { } folder
                || !folder.StartsWith("Domain/Mathematics", StringComparison.Ordinal))
            {
                continue;
            }

            var model = compilation.GetSemanticModel(tree);

            foreach (var declaration in tree.GetRoot().DescendantNodes().OfType<ClassDeclarationSyntax>())
            {
                if (model.GetDeclaredSymbol(declaration) is not INamedTypeSymbol type
                    || type.BaseType is not INamedTypeSymbol baseType
                    || baseType.SpecialType == SpecialType.System_Object)
                {
                    continue;
                }

                foreach (var reference in baseType.OriginalDefinition.DeclaringSyntaxReferences)
                {
                    if (FolderOf(framework, reference.SyntaxTree.FilePath) is { } baseFolder
                        && baseFolder != folder)
                    {
                        offences.Add($"{folder}: {type.Name} subclasses {baseType.Name} declared in {baseFolder}");
                    }
                }
            }
        }

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
    }

    private static IReadOnlyList<string> TopLevelDirectoriesWithSources(string directory) =>
        Directory.EnumerateDirectories(directory)
            .Where(child => Directory.EnumerateFiles(child, "*.cs", SearchOption.AllDirectories).Any())
            .Select(Path.GetFileName)
            .OfType<string>()
            .ToList();

    private static IReadOnlyList<string> FieldFolderOffences(string mathematicsRoot)
    {
        var offences = new List<string>();

        foreach (var directory in Directory.EnumerateDirectories(mathematicsRoot, "*", SearchOption.AllDirectories))
        {
            if (!Directory.EnumerateFiles(directory, "*.cs").Any())
            {
                continue;
            }

            var relative = Path.GetRelativePath(mathematicsRoot, directory).Replace('\\', '/');
            offences.AddRange(FieldFolderOffencesFor(relative.Split('/', StringSplitOptions.RemoveEmptyEntries)));
        }

        return offences;
    }

    private static IReadOnlyList<string> FieldFolderOffencesFor(IReadOnlyList<string> segments)
    {
        var offences = new List<string>();

        foreach (var segment in segments)
        {
            if (DissolvedFieldNames.Contains(segment, StringComparer.Ordinal))
            {
                offences.Add($"{string.Join('/', segments)}: field name '{segment}' is a folder");
            }
        }

        return offences;
    }

    private static IReadOnlySet<string> InterfaceNamesIn(string directory)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);

        foreach (var file in RepositoryFiles.SourceFilesIn(directory))
        {
            var code = RepositoryFiles.CodeOf(File.ReadAllText(file.Path));

            foreach (Match match in InterfaceDeclaration.Matches(code))
            {
                names.Add(match.Groups[1].Value);
            }
        }

        return names;
    }

    private static IReadOnlyList<string> DuplicateContracts(IEnumerable<string> left, IEnumerable<string> right) =>
        left.Intersect(right, StringComparer.Ordinal).Order(StringComparer.Ordinal).ToList();

    private static string? FolderOf(string library, string filePath)
    {
        if (!Path.IsPathRooted(filePath))
        {
            return null;
        }

        var relative = Path.GetRelativePath(library, Path.GetDirectoryName(filePath)!).Replace('\\', '/');
        return relative.StartsWith("..", StringComparison.Ordinal) ? null : relative;
    }
}
