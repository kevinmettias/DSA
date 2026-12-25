using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace DSAExperimentation.Tests.Architecture;

// Enforces ARCHITECTURE.md section 17.2: the library's families read one another, and their folders
// form no cycle across families. A folder that reads itself back
// through another family has split one subject in two, and neither half is the family the other
// reads. The matrix of permitted reads that preceded this is in ARCHITECTURE-HISTORY.md section 17.2.
//
// This is a test and not a project-per-family split for two reasons the split could not answer:
// several designs depend on single-assembly encapsulation - the walk engines and visit guards stay
// `internal` behind public entry points (see IVisitGuard's own doc comment) - and a project
// reference would have to be cut and restored for each edge the families make.
public sealed partial class LayeringTests
{
    // The family folders a framework file may sit in, and the family names a reference can name. Domain holds
    // facts about the world, and the others are the roots of Program Y's tree.
    // The LeetCode solutions are not among them: they are a project of their own, which the library
    // cannot see, and LeetCodeSolutions_LiveInTheirOwnProject keeps them out of these folders.
    private static readonly string[] Families = RepositoryTiers.Families;

    // A name in a family namespace, wherever code writes one: in a using directive of any kind, or
    // inline as a qualified name. The root qualifier is optional because inside any
    // DSAExperimentation namespace `Products.Sequences.Searching.BinarySearch` resolves exactly as the
    // fully qualified name does, with no using at all.
    private static readonly Regex Reference = new(
        $@"(?<![\w.])(?<qualifier>{RootNamespace}\.)?(?<family>{string.Join('|', Families)})\b(?<rest>(?:\.\w+)*)");

    // The two spellings of a global using: a directive in a source file, and a <Using> item in a
    // build file.
    private static readonly Regex GlobalUsingDirective = new(@"\bglobal\s+using\b[^;]*;");
    private static readonly Regex UsingItem = new(@"<Using\b[^>]*\bInclude\s*=\s*""(?<name>[^""]*)""");
    private static readonly Regex XmlComment = new("<!--.*?-->", RegexOptions.Singleline);

    // The one project laid out in family folders. DSAExperimentation.LeetCode.Solutions is a project
    // of its own, so nothing it could reference sits in the library beside it - a row for it here
    // could never fail, and the boundary it does have is the compiler's.
    private const string FrameworkProject = "DSAExperimentation";

    private const string RootNamespace = "DSAExperimentation";

    // The transitions that run by a rule of their own, which the caller observes (ARCHITECTURE.md section 17.6b).
    private static readonly string[] Mechanisms =
        [.. new[] { "Allocation", "Histories", "RateLimiters", "Retention", "Scheduling" }.Select(folder => $"{RootNamespace}.Transitions.{folder}")];

    // The families read one another, which leaves a loop between them to rule out: a folder that
    // reads itself back through another family has split one subject across two families, and
    // neither half is the family the other reads.
    [Fact]
    public void Families_FormNoCycleOfFolders()
    {
        var cycles = FolderCycles.AcrossFamilies(FolderReads()).ToList();
        var report = string.Join(Environment.NewLine, cycles);

        Assert.True(cycles.Count == 0, report);
    }

    // The owner allowed algorithms and domain code to use a mechanism, and was not asked about these five families yet.
    // This goes, or stays, with the answer.
    [Fact]
    public void AFamilyNotYetAllowedTo_ReadsNoMechanism()
    {
        string[] undecided = ["Operations", "Products", "Relations", "Transformations", "Values"];
        var offences = FamilyFiles()
            .Where(file => undecided.Contains(file.Family))
            .SelectMany(file => ReferencesIn(RepositoryFiles.CodeOf(File.ReadAllText(file.FullPath)))
                .Where(reference => IsMechanism(reference))
                .Select(reference => $"{file.RelativePath} references {reference.Target}, which is not decided for {file.Family} (ARCHITECTURE.md section 17.2)."))
            .ToList();

        Assert.True(offences.Count == 0, string.Join(Environment.NewLine, offences));
    }

    // A global using puts its namespace in scope for every file in the project, so a file could
    // read that family with nothing in its own code to show it: a read the cycle check could not
    // see.
    [Fact]
    public void GlobalUsings_NameNoFamily()
    {
        var offences = GlobalUsingLeaks().ToList();
        var report = string.Join(Environment.NewLine, offences);

        Assert.True(offences.Count == 0, report);
    }

    // A sweep that found no family file would report nothing while checking nothing.
    [Fact]
    public void FamilySweep_OverTheFrameworkProject_FindsFilesInEveryFamily()
    {
        var root = RepositoryFiles.Root();
        var familiesFound = RepositoryFiles.SourceFilesIn(Path.Combine(root, FrameworkProject))
            .Select(file => FamilyOf(RepositoryFiles.PathFromRoot(root, file)))
            .OfType<string>()
            .ToHashSet();

        Assert.Equal(Families, Families.Where(familiesFound.Contains));
    }

    // The framework project holds the families below LeetCode and nothing else. A file outside their
    // folders - a loose file at the project root, a folder no family names - would be judged by no
    // rule above, so it fails here instead.
    [Fact]
    public void EveryFrameworkFile_SitsInAFamilyFolder()
    {
        var root = RepositoryFiles.Root();
        var unplaced = RepositoryFiles.SourceFilesIn(Path.Combine(root, FrameworkProject))
            .Select(file => RepositoryFiles.PathFromRoot(root, file))
            .Where(relative => !Families.Contains(FamilyOf(relative)))
            .ToList();

        Assert.True(unplaced.Count == 0, string.Join(Environment.NewLine, unplaced));
    }

    // The scans above read a family off the namespace a name is written in, so they hold only while
    // every file declares its types inside its own family. A type a Products file declared in a
    // Relations namespace, or in the root one, would reach Relations files under a name
    // no scan reads as Products.
    [Fact]
    public void DeclaredNamespaces_StayInsideTheFamilyOfTheirFile()
    {
        var offences = FamilyFiles().SelectMany(NamespaceEscapesIn).ToList();
        var report = string.Join(Environment.NewLine, offences);

        Assert.True(offences.Count == 0, report);
    }

    // The scanner's reach, stated as cases: a sweep that reports nothing proves only that
    // nothing it can see is wrong.
    public static TheoryData<string> SpellingsOfAFamilyReference =>
        new()
        {
            "using DSAExperimentation.Products.Sequences.Searching;",
            "using static DSAExperimentation.Products.Sequences.Searching.BinarySearch;",
            "using Search = DSAExperimentation.Products.Sequences.Searching.BinarySearch;",
            "global using DSAExperimentation.Products.Sequences.Searching;",
            "var at = DSAExperimentation.Products.Sequences.Searching.BinarySearch.LowerBound(keys, key);",
            "var at = global::DSAExperimentation.Products.Sequences.Searching.BinarySearch.LowerBound(keys, key);",
            "var at = Products.Sequences.Searching.BinarySearch.LowerBound(keys, key);",
        };

    public static TheoryData<string> LookalikesOfAFamilyName =>
        new()
        {
            "// composes DSAExperimentation.Products.Sequences.Searching.BinarySearch",
            "var note = \"see Products.Sequences.Searching.BinarySearch\";",
            "var name = request.Products.Name;",
            "return Products;",
        };

    public static TheoryData<string, string> GlobalUsingsByFile =>
        new()
        {
            { "Usings.cs", "global using DSAExperimentation.Products.Sequences.Searching;" },
            { "Usings.cs", "global using static DSAExperimentation.Products.Sequences.Searching.BinarySearch;" },
            { "DSAExperimentation.csproj", "<ItemGroup><Using Include=\"DSAExperimentation.Products.Sequences.Searching\" /></ItemGroup>" },
            { "Directory.Build.props", "<Using Alias=\"Search\" Include=\"DSAExperimentation.Products.Sequences.Searching.BinarySearch\" />" },
        };

    public static TheoryData<string, string> ImportsThatAreNotGlobalByFile =>
        new()
        {
            { "IntervalSet.cs", "using DSAExperimentation.Products.Sequences.Searching;" },
            { "Directory.Build.props", "<!-- <Using Include=\"DSAExperimentation.Products.Sequences.Searching\" /> -->" },
        };

    [Theory]
    [MemberData(nameof(SpellingsOfAFamilyReference))]
    public void ReferencesIn_FindsAFamilyHoweverItIsNamed(string source)
        => Assert.Contains(ReferencesIn(RepositoryFiles.CodeOf(source)), reference => reference.Family == "Products");

    [Theory]
    [MemberData(nameof(LookalikesOfAFamilyName))]
    public void ReferencesIn_IgnoresWhatOnlyLooksLikeAFamilyName(string source)
        => Assert.Empty(ReferencesIn(RepositoryFiles.CodeOf(source)));

    // No family reads a mechanism today, so one case states that the checks above would see the read.
    [Fact]
    public void ReferencesIn_FindsAReadOfAMechanism()
        => Assert.Contains(
            ReferencesIn(RepositoryFiles.CodeOf("var cache = new DSAExperimentation.Transitions.Retention.Caches.LruCache<int, int>(2);")),
            IsMechanism);

    [Theory]
    [MemberData(nameof(GlobalUsingsByFile))]
    public void GlobalImportsIn_FindsAGlobalUsingInASourceOrBuildFile(string fileName, string text)
        => Assert.Contains(GlobalImportsIn(fileName, text), reference => reference.Family == "Products");

    [Theory]
    [MemberData(nameof(ImportsThatAreNotGlobalByFile))]
    public void GlobalImportsIn_IgnoresWhatIsNotAGlobalUsing(string fileName, string text)
        => Assert.Empty(GlobalImportsIn(fileName, text));

    // Every framework file under a family folder, with the family its location puts it in. A file
    // outside them is EveryFrameworkFile_SitsInAFamilyFolder's to report.
    private static IEnumerable<FamilyFile> FamilyFiles()
    {
        var root = RepositoryFiles.Root();

        foreach (var file in RepositoryFiles.SourceFilesIn(Path.Combine(root, FrameworkProject)))
        {
            var relative = RepositoryFiles.PathFromRoot(root, file);
            var family = FamilyOf(relative);

            if (family is not null)
            {
                yield return new FamilyFile(file, relative, family);
            }
        }
    }

    // Every global using the framework project sees that names a family: a directive in any of its
    // files - in a family folder or not, since one at the project root reaches every family just the
    // same - or a <Using> item in a build file MSBuild may import into it.
    private static IEnumerable<string> GlobalUsingLeaks()
    {
        var root = RepositoryFiles.Root();
        var files = RepositoryFiles.SourceFilesIn(Path.Combine(root, FrameworkProject))
            .Select(file => (string)file)
            .Concat(BuildFilesOf(root));

        return files.SelectMany(file => GlobalImportsIn(file, File.ReadAllText(file))
            .Select(reference =>
                $"{Path.GetRelativePath(root, file).Replace(Path.DirectorySeparatorChar, '/')}: a global using of "
                + $"{reference.Target} puts {reference.Family} in scope for every file, with no code of theirs to show it."));
    }

    // The framework project's own project file, which must exist, and whichever of the files
    // MSBuild imports into every project beneath them sit in its folder or at the repository
    // root: the Directory.Build pair, and Directory.Packages.props, which NuGet's props import
    // whether or not central package management is on.
    private static IEnumerable<string> BuildFilesOf(string root)
    {
        var project = Path.Combine(root, FrameworkProject);
        string[] importedIntoEveryProject = ["Directory.Build.props", "Directory.Build.targets", "Directory.Packages.props"];

        return importedIntoEveryProject
            .SelectMany(name => new[] { Path.Combine(project, name), Path.Combine(root, name) })
            .Where(File.Exists)
            .Prepend(Path.Combine(project, $"{FrameworkProject}.csproj"));
    }

    [Fact]
    public void LeetCodeSolutions_LiveInTheirOwnProject()
    {
        // The one boundary that IS compiler-enforced: nothing in the framework
        // project may depend on a LeetCode solution, because it cannot see one.
        var root = RepositoryFiles.Root();
        var frameworkLeetCode = Path.Combine(root, "DSAExperimentation", "LeetCode");

        Assert.False(
            Directory.Exists(frameworkLeetCode),
            "LeetCode solutions belong in DSAExperimentation.LeetCode.Solutions, not the framework project.");
    }

    // The boundary the families' freedom leaves alone: every name the library can write is its own.
    // The rules above read a family off the namespace a name sits in, so anything the library took
    // from outside itself - a package, or a project of this repository that does not reference the
    // library back, which is the only direction MSBuild allows - would arrive under a name no rule
    // reads. The nine projects that reference the library cannot be referenced back: a reference to
    // the benchmarks is refused as a circular dependency (MSB4006), checked on 2026-12-24.
    // A generator is not such a reference. It runs in the compiler, its assembly is not passed to the
    // library, and what it writes joins the library's own half-written types.
    [Fact]
    public void TheLibrary_DependsOnNoProjectOrPackage()
    {
        var outsideDependencies = BuildFilesOf(RepositoryFiles.Root())
            .SelectMany(file => OutsideDependenciesOf(File.ReadAllText(file))
                .Select(item => $"{Path.GetFileName(file)} adds {item} to the library, whose names no family rule reads."))
            .ToList();

        Assert.True(outsideDependencies.Count == 0, string.Join(Environment.NewLine, outsideDependencies));
    }

    [Theory]
    [InlineData("""<PackageReference Include="Some.Package" />""", 1)]
    [InlineData("""<PackageReference Include="Some.Package" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />""", 1)]
    [InlineData("""<ProjectReference Include="Other.csproj" />""", 1)]
    [InlineData("""<ProjectReference Include="Other.csproj" OutputItemType="Analyzer" />""", 1)]
    [InlineData("""<ProjectReference Include="Other.csproj" ReferenceOutputAssembly="false" />""", 1)]
    [InlineData("""<ProjectReference Include="Other.csproj" OutputItemType="Analyzer" ReferenceOutputAssembly="false" />""", 0)]
    public void OutsideDependenciesOf_EveryReferenceButAGenerator_IsFound(string item, int expected)
        => Assert.Equal(expected, OutsideDependenciesOf($"<Project><ItemGroup>{item}</ItemGroup></Project>").Count());

    private static IEnumerable<string> OutsideDependenciesOf(string buildFile)
        => XDocument.Parse(buildFile).Descendants()
            .Where(item => item.Name.LocalName == "PackageReference"
                || (item.Name.LocalName == "ProjectReference" && !IsGenerator(item)))
            .Select(item => $"the {item.Name.LocalName} {item.Attribute("Include")?.Value}");

    private static bool IsGenerator(XElement reference)
        => reference.Attribute("OutputItemType")?.Value == "Analyzer"
            && reference.Attribute("ReferenceOutputAssembly")?.Value == "false";

    // The family folder a framework file's path names directly, or null when it names none.
    private static string? FamilyOf(string relative)
    {
        var segments = relative[(FrameworkProject.Length + 1)..].Split('/');

        if (segments.Length <= 1 || !Families.Contains(segments[0]))
        {
            return null;
        }

        return segments[0];
    }

    // Each folder's reads of another, off the same references the rules above read, each name turned
    // into a path inside the project.
    private static List<FolderGraph.FolderRead> FolderReads()
    {
        var files = FamilyFiles().ToList();
        var folders = files.Select(FolderOf).ToHashSet();

        return files
            .SelectMany(file => FolderGraph.ReadsFrom(
                FolderOf(file),
                ReferencesIn(RepositoryFiles.CodeOf(File.ReadAllText(file.FullPath)))
                    .Select(reference => reference.Target[(RootNamespace.Length + 1)..].Replace('.', '/')),
                folders))
            .ToList();
    }

    private static string FolderOf(FamilyFile file)
    {
        var pathInProject = TrimProject(file.RelativePath);

        return pathInProject[..pathInProject.LastIndexOf('/')];
    }

    // Every family namespace the code names, each written out in full. An unqualified match counts
    // only once something is reached through it: a bare `Algorithms` is far likelier a property or
    // a local than a namespace.
    private static IEnumerable<FamilyReference> ReferencesIn(string code)
        => Reference.Matches(code)
            .Where(match => match.Groups["qualifier"].Success || match.Groups["rest"].Length > 0)
            .Select(match => new FamilyReference(
                match.Groups["family"].Value,
                $"{RootNamespace}.{match.Groups["family"].Value}{match.Groups["rest"].Value}"))
            .Distinct();

    // The family namespaces a file imports for the whole project, read as C# from a source file and
    // as MSBuild from anything else.
    private static IEnumerable<FamilyReference> GlobalImportsIn(string fileName, string text)
    {
        if (fileName.EndsWith(".cs", StringComparison.Ordinal))
        {
            return GlobalUsingDirective.Matches(RepositoryFiles.CodeOf(text))
                .SelectMany(directive => ReferencesIn(directive.Value));
        }

        return UsingItem.Matches(XmlComment.Replace(text, string.Empty))
            .SelectMany(item => ReferencesIn(item.Groups["name"].Value));
    }

    private static string TrimProject(string relative)
    {
        var slash = relative.IndexOf('/');

        if (slash < 0)
        {
            return relative;
        }

        return relative[(slash + 1)..];
    }

    // The namespaces one file declares outside its family, each stated as a finding.
    private static bool IsMechanism(FamilyReference reference) =>
        Mechanisms.Any(folder => $"{reference.Target}.".StartsWith($"{folder}.", StringComparison.Ordinal));

    private static IEnumerable<string> NamespaceEscapesIn(FamilyFile file)
    {
        var code = RepositoryFiles.CodeOf(File.ReadAllText(file.FullPath));
        var familyNamespace = $"{RootNamespace}.{file.Family}";

        return NamespaceDeclarations.OutsideOf(familyNamespace, code)
            .Select(name => $"{file.RelativePath}: declares {name}, outside {familyNamespace}.");
    }

    // One source file under a family folder, named three ways: the absolute path to read, the
    // root-relative path a finding states it by, and the family its location puts it in. Three
    // adjacent strings would let a call site transpose them and still compile.
    public readonly record struct FamilyFile(string FullPath, string RelativePath, string Family);

    // A name a file reaches for, written out from the root namespace, and the family that name
    // sits in.
    public readonly record struct FamilyReference(string Family, string Target);
}
