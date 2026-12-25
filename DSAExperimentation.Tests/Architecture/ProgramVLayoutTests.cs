using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DSAExperimentation.Tests.Architecture;

// The rules that keep the library filed by structure (Programs V and Y), made executable: in every family
// but Domain, dissolved field names never return as folders and no file or type is named for a field
// instead of for what it is; no contract is declared in two families; and a relation across structures
// uses an interface witness rather than subclassing another folder's class. Domain is left out because
// its folders are named for the parts of the world they describe.
public sealed class ProgramVLayoutTests
{
    private static readonly string[] StructuralFamilies = [.. RepositoryTiers.Families.Except(["Domain"])];

    private static readonly string[] DissolvedFieldNames =
    [
        "Algebra", "Combinatorics", "Complexity", "Computability", "Convexity", "Differential",
        "Economics", "GameTheory", "Geometry", "Homotopy", "Logic", "ModelTheory", "Modular", "NumberSystems", "NumberTheory", "Numerals", "Optimization", "Order",
        "Polyominoes", "Probability", "ProofTheory", "SetTheory", "Symmetry", "Topology",
    ];

    // A deque is a circular buffer open at both ends: it is the buffer, not something that uses one, and
    // its subclasses only choose whether the buffer may grow.
    //
    // A node of a binary tree is a value and two children before anything else is kept in it, and a color or a priority is
    // what a balance adds. The loops over nodes are written once for every node class, and there a field of a base class is
    // read directly where a member of an interface is looked up each time.
    private static readonly string[] SharedBases = ["CircularBuffer", "BinaryNode", "ColoredNode", "PriorityNode"];

    // A name that ends in a field of study, alone or as the holder of that field's facts. A file or a type
    // named this way says which subject its content came from, not what it is.
    private static readonly Regex FieldName = new(
        @"(?:Theory|Theories|Logics?|Epistemology|Physics|Mechanics|Relativity|Electromagnetism|[Ee]conomics?"
        + @"|Econometrics|Statistics|Finance|Ontology|Geometry|Calculus|Analysis|Inference|Probability)"
        + @"(?:Theorems|Facts|Models|Laws|Spine|Contracts|Verification)?$",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    // The owner's exception (2026-12-23): a name stays when it is the name of the structure itself. A logic is
    // a language with its semantics or its decision procedure; a sequent calculus is a proof system; a Lawvere
    // theory, a topological field theory, an RDF ontology and an incidence geometry are objects; K-theory is
    // the invariant its type computes; a homotopy is a map; retrograde analysis is one algorithm's name.
    private static readonly string[] StructureNames =
    [
        "BelnapLogic", "CounterfactualLogic", "DefaultLogic", "DeonticLogic", "DescriptionLogic", "DoxasticLogic",
        "EpistemicLogic", "FreeLogic", "GroupTheory", "HoareLogic", "Homotopy", "ILawvereTheory",
        "IncidenceGeometryLaws", "IndependenceFriendlyLogic", "InfinitaryLogic", "KTheory", "LawvereTheory",
        "LinearSequentCalculus", "MonoidTheory", "RdfOntology", "RetrogradeAnalysis", "TemporalLogic",
        "TopologicalFieldTheory",
    ];

    private static readonly Regex TopLevelType = new(
        @"^(?:public|internal)\s+(?:[a-z]+\s+)*?(?:record\s+struct|record|class|struct|interface|enum)\s+(\w+)",
        RegexOptions.Compiled | RegexOptions.CultureInvariant | RegexOptions.Multiline);

    private static readonly Regex InterfaceDeclaration = new(
        @"\bpublic\s+(?:sealed\s+)?interface\s+(\w+)",
        RegexOptions.Compiled | RegexOptions.CultureInvariant);

    [Fact]
    public void DissolvedFieldNames_DoNotReturnAsFolders()
    {
        var offences = StructuralFamilies.SelectMany(family => FieldFolderOffences(FolderOfFamily(family))).ToList();

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
        Assert.NotEmpty(FieldFolderOffencesFor(["Operations", "Geometry"]));
        Assert.NotEmpty(FieldFolderOffencesFor(["Operations", "Rings", "NumberTheory"]));
    }

    [Fact]
    public void FieldNames_DoNotNameFilesOrTypes()
    {
        var names = StructuralFamilies.SelectMany(family => NamesIn(FolderOfFamily(family))).ToHashSet(StringComparer.Ordinal);
        var offences = FieldNamed(names);

        Assert.True(
            offences.Count == 0,
            "Named for a field rather than for what it is: " + string.Join(", ", offences));
        Assert.All(StructureNames, name => Assert.Contains(name, names));
        Assert.Equal(
            ["Economics", "GeometryContracts", "MathematicalPhysics", "ModelTheoryTheorems", "ProofTheory"],
            FieldNamed(["Economics", "GeometryContracts", "MathematicalPhysics", "ModelTheoryTheorems", "ProofTheory", "TemporalLogic", "ProofChecker"]));
    }

    [Fact]
    public void NoContract_IsDeclaredInTwoFamilies()
    {
        var contracts = RepositoryTiers.Families.Select(family => InterfaceNamesIn(FolderOfFamily(family))).ToList();
        var duplicates = DeclaredTwice(contracts);

        Assert.True(duplicates.Count == 0, "Contracts declared in two families: " + string.Join(", ", duplicates));
        Assert.Equal(["IBeta"], DeclaredTwice([["IAlpha", "IBeta"], ["IBeta", "IGamma"], ["IDelta"]]));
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
                || folder.Split('/')[0] == "Domain")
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
                        && baseFolder != folder
                        && !SharedBases.Contains(baseType.Name, StringComparer.Ordinal))
                    {
                        offences.Add($"{folder}: {type.Name} subclasses {baseType.Name} declared in {baseFolder}");
                    }
                }
            }
        }

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
    }

    private static string FolderOfFamily(string family) =>
        Path.Combine(RepositoryFiles.Root(), RepositoryCompilation.FrameworkProject, family);

    private static IReadOnlySet<string> NamesIn(string root)
    {
        var names = new HashSet<string>(StringComparer.Ordinal);

        foreach (var file in RepositoryFiles.SourceFilesIn(root))
        {
            names.Add(Path.GetFileNameWithoutExtension(file.Path));

            foreach (Match match in TopLevelType.Matches(RepositoryFiles.CodeOf(File.ReadAllText(file.Path))))
            {
                names.Add(match.Groups[1].Value);
            }
        }

        return names;
    }

    private static IReadOnlyList<string> FieldNamed(IEnumerable<string> names) =>
        names
            .Where(name => FieldName.IsMatch(name) || DissolvedFieldNames.Contains(name, StringComparer.Ordinal))
            .Except(StructureNames, StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToList();

    private static IReadOnlyList<string> FieldFolderOffences(string root)
    {
        var offences = new List<string>();

        foreach (var directory in Directory.EnumerateDirectories(root, "*", SearchOption.AllDirectories))
        {
            if (!Directory.EnumerateFiles(directory, "*.cs").Any())
            {
                continue;
            }

            var relative = Path.GetRelativePath(root, directory).Replace('\\', '/');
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

    private static IReadOnlyList<string> DeclaredTwice(IEnumerable<IEnumerable<string>> families) =>
        families
            .SelectMany(names => names.Distinct(StringComparer.Ordinal))
            .GroupBy(name => name, StringComparer.Ordinal)
            .Where(declarations => declarations.Count() > 1)
            .Select(declarations => declarations.Key)
            .Order(StringComparer.Ordinal)
            .ToList();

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
