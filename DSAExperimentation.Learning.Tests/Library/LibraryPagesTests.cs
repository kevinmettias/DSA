using DSAExperimentation.Learning.Library;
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
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using DSAExperimentation.Transitions.Games;

namespace DSAExperimentation.Learning.Tests.Library;

public sealed class LibraryPagesTests
{
    // The special cases that share no code with their general case. Each is there because nobody has built it from the
    // general one yet, or because it is a different method for the same answers. Whoever builds one of them takes it off this
    // list, and a new record that is written apart has to be put on it.
    private static readonly string[] WrittenApart =
    [
        "AdversarialSearch to RetrogradeAnalysis",
        "BacktrackingSearch to ExactCoverSearch",
        "DagFold to MemoizedRecurrence",
        "MemoizedRecurrence to BoundedOptimization",
        "MemoizedRecurrence to ShortestPathRelaxation",
        "PartitionMaintenance to MutualReachabilityComponents",
        "PartitionMaintenance to ReachabilityComponents",
        "PrefixKeyIndex to SuffixTextIndex",
        "TreeFold to BinaryTreeFold",
    ];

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

    [Fact]
    public void SpecialCases_WrittenApartFromTheirGeneralCase_AreTheListedOnes() =>
        Assert.Equal(
            WrittenApart,
            SpecializationIndex.Records()
                .Where(record => DerivationPage.LinkOf(Map.Value, record).Kind == DerivationPage.LinkKind.Apart)
                .Select(record => $"{record.From.Type.Name} to {record.To.Type.Name}")
                .Order(StringComparer.Ordinal));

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

    private static LibraryType Of(Type type) => Map.Value.Types.Single(entry => entry.Type == type);

    private static string Committed(string relativePath)
    {
        var path = Path.Combine(TestRepository.Root(), relativePath);
        return File.Exists(path) ? File.ReadAllText(path).ReplaceLineEndings("\n") : string.Empty;
    }
}
