using System.Collections.Concurrent;

using DSAExperimentation.Benchmarks;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Learning.Index;

// The derived relationship index (ARCHITECTURE 21.4): every fact the code states about its own
// relationships, gathered into one sorted file of rows. Generation is separated from correctness -
// the freshness test regenerates the text and compares it with the committed file, so a row that no
// longer matches the code fails a test rather than being silently trusted. The file is written only
// by the program's `index` command; nothing edits it by hand.
internal static class GeneratedIndex
{
    internal const string RelativePath = "DSAExperimentation.Learning/Generated/relationships.tsv";

    internal const string RefreshCommand = "dotnet run --project DSAExperimentation.Learning -- index";

    private const string IndexFileName = "relationships.tsv";

    private const string BenchmarksProject = "DSAExperimentation.Benchmarks";

    private const string BaselineFileName = "baseline.tsv";

    private const string LineFeed = LearningConstants.LineFeed;

    private const string HeaderFirst =
        "# The derived relationship index (ARCHITECTURE 21.4): one sorted row per relationship, written";

    private const string HeaderCommand =
        $"# by `{RefreshCommand}` and never by hand. Columns: from <TAB> kind <TAB> to <TAB> evidence <TAB> source.";

    private const string HeaderEnds =
        $"# An end is a stable identity: a type's full name, a strategy as its solution type and method, a{LineFeed}"
        + "# question as its solution type, and a benchmark arm as its class and method.";

    private const string HeaderNoLibraryType =
        "# A `uses` row whose `to` is (no library type) records a strategy whose IL reaches no library type.";

    internal static string PathIn(string repositoryRoot) =>
        Path.Combine(repositoryRoot, LearningConstants.LearningFolder, LearningConstants.GeneratedFolder, IndexFileName);

    internal static string BaselinePathIn(string repositoryRoot) =>
        Path.Combine(repositoryRoot, BenchmarksProject, BaselineFileName);

    internal static IReadOnlyList<IndexRow> Rows()
    {
        var benchmarkedAgainst = BenchmarkArms.ComparedAgainstBaselines(typeof(LibraryReach).Assembly).ToList();
        var measurements = BaselineMeasurements.Read(BaselinePathIn(Repository.Root()));
        var declared = DeclaredRelationships.OfLibrary(typeof(Reduce).Assembly);
        var measured = MeasuredRelationships.Of(benchmarkedAgainst, measurements);
        var rows = new SortedSet<IndexRow>();

        rows.UnionWith(declared);
        rows.UnionWith(benchmarkedAgainst);
        rows.UnionWith(measured);
        rows.UnionWith(SpecializationRelationships.Of(
            ConceptSet.TypesIn(typeof(Concept).Assembly).SelectMany(ConceptSet.SpecializationRecordsOf)));
        rows.UnionWith(DeclaredConfigurations.Rows(DeclaredConfigurations.Families()));

        // A solution's reach and its verification are independent of every other solution's, so the
        // expensive half runs in parallel; the rows themselves are sorted, so the result does not
        // depend on the order the solutions finish in.
        var perSolution = new ConcurrentBag<IndexRow>();

        Parallel.ForEach(EnrolledStrategies.Solutions(), solution => PerSolutionRows(solution, perSolution));

        rows.UnionWith(perSolution);

        return [.. rows];
    }

    private static void PerSolutionRows(Type solution, ConcurrentBag<IndexRow> into)
    {
        foreach (var row in UsesRelationships.OfSolution(solution))
        {
            into.Add(row);
        }

        foreach (var row in VerifiedRelationships.OfSolution(solution))
        {
            into.Add(row);
        }
    }

    internal static string Render(IReadOnlyList<IndexRow> rows)
    {
        var lines = new List<string>
        {
            HeaderFirst,
            HeaderCommand,
            HeaderEnds,
            HeaderNoLibraryType,
        };

        lines.AddRange(rows.Select(row => row.Line));

        return string.Join(LineFeed, lines) + LineFeed;
    }
}
