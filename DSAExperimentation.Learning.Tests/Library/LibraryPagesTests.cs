using System.Text.RegularExpressions;
using DSAExperimentation.Learning.Library;
using DSAExperimentation.Learning.Model;
using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete.Heaps;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Heaps;
using DSAExperimentation.Relations.Graphs.Adjacency;
using DSAExperimentation.Relations.Graphs.Connectivity;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using DSAExperimentation.Transitions.Games;

namespace DSAExperimentation.Learning.Tests.Library;

public sealed class LibraryPagesTests
{
    private static readonly Lazy<LibraryMap> Map = new(() => LibraryMap.Read(typeof(Reduce).Assembly));
    private static readonly Lazy<IReadOnlyList<GeneratedPage>> Pages = new(() => LibraryPages.Render(TestRepository.Root()));

    [Fact]
    public void GeneratedPages_MatchTheCode()
    {
        var stale = Pages.Value.Where(page => Committed(page.RelativePath) != page.Content).Select(page => page.RelativePath).ToList();

        Assert.True(stale.Count == 0, $"Stale: {string.Join(", ", stale)}. Refresh them with `{LibraryPages.RefreshCommand}`.");
    }

    // Johnson's algorithm is Bellman-Ford, a change of weights and one search from each vertex.
    [Fact]
    public void Read_NamesWhatAComputationIsBuiltFromAndWhatItTakes()
    {
        Assert.Superset(
            new HashSet<Type> { typeof(BellmanFord), typeof(CompressedWeightedEdges<>), typeof(ShortestPath) },
            Of(typeof(ReweightedDistances)).BuiltFrom.ToHashSet());
        Assert.Contains(typeof(ReweightedDistances), Map.Value.UsersOf(typeof(BellmanFord)));

        var bellmanFord = Of(typeof(BellmanFord));
        Assert.Empty(bellmanFord.Answers);
        Assert.Superset(new HashSet<Type> { typeof(IEdges<,>), typeof(IVertices<>), typeof(IWeightedSuccessors<,,>) }, bellmanFord.Takes.ToHashSet());
    }

    // Every library monoid is a semigroup, and saying so once more would tell nobody anything.
    [Fact]
    public void Read_LeavesOutAContractThatAnotherOneBringsAlong() =>
        Assert.All(Map.Value.Types, type => Assert.DoesNotContain(
            type.Answers, contract => type.Answers.Any(other => other != contract && other.GetInterfaces().Contains(contract))));

    [Fact]
    public void AnswersTo_PutsTogetherWhatAnswersAboutTheSameTypes()
    {
        var (form, sets) = Assert.Single(ReplacementPage.AnswersTo(typeof(IDisjointSets), Map.Value));

        Assert.Equal("IDisjointSets", form);
        Assert.Contains(typeof(DisjointSet), sets);
        Assert.True(sets.Count > 2);

        // Sums of whole numbers and sums of text are both monoids, and neither can stand in for the other.
        Assert.All(ReplacementPage.AnswersTo(typeof(IMonoid<>), Map.Value), group => Assert.All(
            group.Types, type => Assert.Contains(type.GetInterfaces(), answered => TypeText.Written(answered) == group.Form)));
    }

    [Fact]
    public void Written_NamesWhatIsFixedAndLeavesADotForTheCallersChoice()
    {
        Assert.Equal("IDictionary<string, List<int[,]>>", TypeText.Written(typeof(IDictionary<string, List<int[,]>>)));
        Assert.Equal("IEdges<·, ·>", TypeText.Written(typeof(IEdges<,>)));
    }

    // A new record whose two sides share nothing needs the special case built once from the general one, slowly if need be:
    // that is what says which strategy the general one is given, and what the fast version is checked against.
    [Fact]
    public void SpecialCases_AllShareCodeWithTheirGeneralCase() =>
        Assert.Empty(SpecializationIndex.Records()
            .Where(record => DerivationPage.LinkOf(Map.Value, record).Kind == DerivationPage.LinkKind.Apart)
            .Select(record => $"{record.From.Type.Name} to {record.To.Type.Name}"));

    // The version built from the other side is worth having only while a test holds the dedicated ones to it, so for each
    // pair there is a test file that names both, or a family's list of configurations, which one law suite runs.
    [Fact]
    public void SpecialCases_BuiltFromTheGeneralCase_AreTestedBesideTheDedicatedVersions()
    {
        string[] tests =
        [
            .. Directory.EnumerateFiles(TestRepository.FolderOf("DSAExperimentation.Tests"), "*.cs", SearchOption.AllDirectories)
                .Concat(Directory.EnumerateFiles(
                    TestRepository.FolderOf("DSAExperimentation.Experiments"), "*Configurations.cs", SearchOption.AllDirectories))
                .Select(File.ReadAllText),
        ];
        var pairs = SpecializationIndex.Records().SelectMany(DerivedAndDedicated).Distinct().ToList();

        Assert.Contains((typeof(EdgeUnions), typeof(ConnectedComponents)), pairs);
        Assert.Empty(pairs
            .Where(pair => !tests.Any(test => Names(test, pair.Derived) && Names(test, pair.Dedicated)))
            .Select(pair => $"{pair.Derived.Name} and {pair.Dedicated.Name}"));
    }

    // A search of a game tree is a recurrence over its positions that remembers its answers, and not the other way round.
    [Fact]
    public void Way_GoesFromWhatIsBuiltToWhatItIsBuiltFrom()
    {
        Assert.Equal([typeof(Negamax), typeof(Memoizer)], Derivation.Way(Map.Value, typeof(Negamax), typeof(Memoizer)));
        Assert.Null(Derivation.Way(Map.Value, typeof(Memoizer), typeof(Negamax)));
    }

    // Two heaps over one merging tree are written together, and a forest of sizes shares nothing with a table of names.
    [Fact]
    public void SharedParts_NamesThePartThatTwoAreBuiltFrom()
    {
        Assert.Contains(
            Derivation.SharedParts(Map.Value, [typeof(PairingHeap<,>), typeof(SkewHeap<,>)]),
            part => part.Name.StartsWith("MeldedTree", StringComparison.Ordinal));
        Assert.Empty(Derivation.SharedParts(Map.Value, [typeof(DisjointSet), typeof(QuickFind)]));
    }

    [Fact]
    public void Repeats_IsTrueOfALoopAndOfARecursionAndNotOfAShell()
    {
        Assert.True(Of(typeof(QuickFind)).Repeats);
        Assert.True(Of(typeof(LeftistHeap<,>)).Repeats);
        Assert.False(Of(typeof(DaryHeap<,,,>)).Repeats);
    }

    // On the side that is built from the other: each version that is, beside each that is not.
    private static IEnumerable<(Type Derived, Type Dedicated)> DerivedAndDedicated(SpecializationRecord record)
    {
        var (general, special) = (LibraryTypes(record.FromImplementations), LibraryTypes(record.ToImplementations));

        return DerivationPage.LinkOf(Map.Value, record).Kind switch
        {
            DerivationPage.LinkKind.SpecialUsesGeneral => Pairs(special, general),
            DerivationPage.LinkKind.GeneralUsesSpecial => Pairs(general, special),
            _ => [],
        };
    }

    private static IEnumerable<(Type Derived, Type Dedicated)> Pairs(List<Type> side, List<Type> other)
    {
        var derived = side.Where(type => other.Exists(part => Derivation.Way(Map.Value, type, part) is not null)).ToList();

        return derived.SelectMany(_ => side.Except(derived), (built, dedicated) => (built, dedicated));
    }

    private static List<Type> LibraryTypes(IReadOnlyList<RelationshipEnd> ends) =>
        [.. ends.Where(end => end.Kind == RelationshipEndKind.LibraryType).Select(end => end.Type)];

    // Looking for the letters first leaves the slower question, whether they are a whole word, to the few files that have them.
    private static bool Names(string source, Type type)
    {
        var name = type.Name.Split('`')[0];

        return source.Contains(name, StringComparison.Ordinal) && Regex.IsMatch(source, $@"\b{name}\b");
    }

    private static LibraryType Of(Type type) => Map.Value.Types.Single(entry => entry.Type == type);

    private static string Committed(string relativePath)
    {
        var path = Path.Combine(TestRepository.Root(), relativePath);
        return File.Exists(path) ? File.ReadAllText(path).ReplaceLineEndings("\n") : string.Empty;
    }
}
