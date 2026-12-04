using System.Reflection;

using DSAExperimentation.Algorithms.Folding.Dags.Trees;
using DSAExperimentation.Algorithms.Reducing;
using DSAExperimentation.Algorithms.Searching;
using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// The derived relationship index (ARCHITECTURE 21.4, P1.2): the committed file is regenerated and
// compared, so a row that no longer matches the code fails rather than being trusted; every enrolled
// strategy appears with what it reaches; the two slices the item names are spot-checked; and every
// end is an identity that resolves to a real type or method, which the later versioned export keys on.
public sealed partial class GeneratedIndexTests
{
    private const BindingFlags AnyMember = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance
        | BindingFlags.Static | BindingFlags.DeclaredOnly;

    // One computation of the whole index per test process: the catalog's verification runs every
    // strategy over every case, and the reach walks every strategy's IL.
    private static readonly Lazy<IReadOnlyList<IndexRow>> Generated = new(GeneratedIndex.Rows);

    private static readonly Lazy<IReadOnlyDictionary<string, Type>> KnownTypes = new(CollectKnownTypes);

    [Fact]
    public void GeneratedIndex_MatchesTheCode()
    {
        var expected = GeneratedIndex.Render(Generated.Value);
        var committed = File.Exists(GeneratedIndex.PathIn(TestRepository.Root()))
            ? Normalized(File.ReadAllText(GeneratedIndex.PathIn(TestRepository.Root())))
            : string.Empty;

        Assert.True(
            committed == Normalized(expected),
            $"The committed relationship index is stale: {FirstDifference(committed, Normalized(expected))}. Refresh it with `{GeneratedIndex.RefreshCommand}`.");
    }

    [Fact]
    public void EveryEnrolledStrategy_AppearsWithWhatItReaches()
    {
        var reachedFrom = Generated.Value
            .Where(row => row.Kind == RelationshipKind.Uses)
            .Select(row => row.From)
            .ToHashSet(StringComparer.Ordinal);

        var missing = EnrolledStrategyIdentities().Where(identity => !reachedFrom.Contains(identity)).ToList();

        Assert.True(missing.Count == 0, $"Enrolled strategies with no uses row: {string.Join(", ", missing)}.");
    }

    // The solution's two strategies are deliberately different: the hand-rolled bisection is the
    // comparison's baseline and reaches no library type, and the composed arm is the one that routes
    // the same monotone predicate through the library's search.
    [Fact]
    public void KokosComposedStrategy_UsesMonotonePredicateSearch() =>
        AssertUses(EnrolledSolutionNamed("KokoEatingBananasSolution"), "MinEatingSpeedByPredicateSearch", typeof(MonotonePredicateSearch));

    [Fact]
    public void Lc104sComposedStrategy_UsesTreeFold() =>
        AssertUses(EnrolledSolutionNamed("MaximumDepthOfBinaryTreeSolution"), "MaxDepthByTreeMetrics", typeof(TreeFold));

    [Fact]
    public void EveryRow_NamesItsEndsByIdentityThatResolves()
    {
        var unresolved = Generated.Value
            .SelectMany(row => new[] { row.From, row.To })
            .Where(identity => identity != UsesRelationships.NoLibraryType)
            .Where(identity => !IsResolved(identity))
            .Distinct(StringComparer.Ordinal)
            .ToList();

        Assert.True(unresolved.Count == 0, $"Identities that name no type or method: {string.Join(", ", unresolved)}.");
    }

    [Fact]
    public void Rows_AreSortedAndUniqueByTheirLine()
    {
        var lines = Generated.Value.Select(row => row.Line).ToList();

        Assert.Equal(lines.Order(StringComparer.Ordinal), lines);
        Assert.Equal(lines.Count, lines.Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Render_WritesTheHeaderAndOneLinePerRow()
    {
        var lines = GeneratedIndex.Render(Generated.Value).Split('\n');

        Assert.Equal("# The derived relationship index (ARCHITECTURE 21.4): one sorted row per relationship, written", lines[0]);
        Assert.All(lines.Take(5), line => Assert.StartsWith("#", line, StringComparison.Ordinal));
        Assert.Equal(Generated.Value.Select(row => row.Line), lines.Skip(5).Take(Generated.Value.Count));
    }

    [Fact]
    public void PathIn_NamesTheGeneratedFileUnderTheLearningProject() =>
        Assert.Equal(
            Path.Combine(Repository.Root(), "DSAExperimentation.Learning", "Generated", "relationships.tsv"),
            GeneratedIndex.PathIn(Repository.Root()));

    [Fact]
    public void BaselinePathIn_NamesTheBenchmarkBaselineTable() =>
        Assert.Equal(
            Path.Combine(Repository.Root(), "DSAExperimentation.Benchmarks", "baseline.tsv"),
            GeneratedIndex.BaselinePathIn(Repository.Root()));

    private static void AssertUses(Type solution, string strategyName, Type libraryType) =>
        Assert.Contains(
            Generated.Value,
            row => row.Kind == RelationshipKind.Uses
                && row.From == StrategyIdentity.Of(solution, strategyName)
                && row.To == libraryType.FullName);

    private static Type EnrolledSolutionNamed(string name) =>
        EnrolledStrategies.Solutions().Single(solution => solution.Name == name);

    private static IEnumerable<string> EnrolledStrategyIdentities() =>
        EnrolledStrategies.Solutions()
            .SelectMany(solution => EnrolledStrategies.NamesOf(solution).Select(strategyName => StrategyIdentity.Of(solution, strategyName)));

    private static bool IsResolved(string identity)
    {
        if (KnownTypes.Value.ContainsKey(identity))
        {
            return true;
        }

        var separator = identity.LastIndexOf('.');

        if (separator < 0)
        {
            return false;
        }

        var typeName = identity[..separator];
        var member = identity[(separator + 1)..];

        return KnownTypes.Value.TryGetValue(typeName, out var type)
            && type.GetMethods(AnyMember).Any(method => method.Name == member);
    }

    // The types an identity may name: the library the uses rows reach, the solutions the strategy and
    // question ends come from, and the benchmarks the arm ends come from.
    private static IReadOnlyDictionary<string, Type> CollectKnownTypes()
    {
        var known = new Dictionary<string, Type>(StringComparer.Ordinal);

        foreach (var type in typeof(Reduce).Assembly.GetTypes()
            .Concat(EnrolledStrategies.Solutions()[0].Assembly.GetTypes())
            .Concat(Assembly.Load("DSAExperimentation.Benchmarks").GetTypes()))
        {
            if (type.FullName is { } name)
            {
                known[name] = type;
            }
        }

        return known;
    }

    private static string Normalized(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal);

    private static string FirstDifference(string committed, string expected)
    {
        var committedLines = committed.Split('\n');
        var expectedLines = expected.Split('\n');
        var differing = 0;

        while (IsSameAt(committedLines, expectedLines, differing))
        {
            differing++;
        }

        if (differing >= committedLines.Length && differing >= expectedLines.Length)
        {
            return "the header alone differs";
        }

        return $"line {differing + 1} reads '{LineAt(committedLines, differing)}' and should read '{LineAt(expectedLines, differing)}'";
    }

    private static bool IsSameAt(IReadOnlyList<string> committed, IReadOnlyList<string> expected, int index) =>
        index < committed.Count && index < expected.Count && committed[index] == expected[index];

    private static string LineAt(IReadOnlyList<string> lines, int index)
    {
        if (index < lines.Count)
        {
            return lines[index];
        }

        return "<end of file>";
    }
}
