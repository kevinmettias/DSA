using DSAExperimentation.Learning.Library;
using DSAExperimentation.Learning.Pages;
using DSAExperimentation.Learning.Specializations;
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
using DSAExperimentation.Relations.Graphs.MinimumSpanningTrees;
using DSAExperimentation.Relations.Graphs.Reducing;
using DSAExperimentation.Relations.Graphs.Searching;
using DSAExperimentation.Relations.Graphs.ShortestPaths;
using DSAExperimentation.Transitions.Games;

namespace DSAExperimentation.Learning.Tests.Library;

public sealed class LibraryPagesTests
{
    private static readonly Lazy<LibraryMap> Map = new(() => LibraryMap.Read(typeof(Reduce).Assembly));
    private static readonly Lazy<TestReach> Tests = new(LibraryPages.TestsOfTheLibrary);
    private static readonly Lazy<IReadOnlyList<RecordEvidence>> Records = new(() => LibraryPages.EvidenceOf(Map.Value, Tests.Value, TestRepository.Root()));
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

    // The version built from the other side is worth having only while a test holds the dedicated ones to it. That a test
    // file mentions both is not enough: one test has to run both.
    [Fact]
    public void SpecialCases_BuiltFromTheGeneralCase_AreRunByOneTestBesideTheDedicatedVersions()
    {
        var pairs = SpecializationIndex.Records().SelectMany(record => RecordEvidence.DerivedAndDedicated(Map.Value, record)).Distinct().ToList();

        Assert.Contains((typeof(EdgeUnions), typeof(ConnectedComponents)), pairs);
        Assert.Empty(pairs
            .Where(pair => Tests.Value.Together(pair.Derived, pair.Dedicated).Count == 0)
            .Select(pair => $"{pair.Derived.Name} and {pair.Dedicated.Name}"));
    }

    // A record says how two ideas are related, and some test has to show it on two versions at once.
    [Fact]
    public void SpecialCases_AllHaveATestThatRunsTwoOfTheirVersions() =>
        Assert.Empty(Records.Value.Where(record => !record.IsRunBesideAnother).Select(record => $"{record.Record.From.Type.Name} to {record.Record.To.Type.Name}"));

    // Dijkstra's algorithm is the one graph search with a heap for the open vertices and sums for the ways.
    [Fact]
    public void Read_NamesThePartsThatASpecialCaseChooses()
    {
        var given = Of(typeof(ShortestPath)).Given.Where(given => given.GeneralType == typeof(GraphSearch)).ToList();

        Assert.NotEmpty(given);
        Assert.All(given, one => Assert.Equal("GraphSearch.Run", one.Name));
        Assert.Contains(given, one => one.Parts.Any(part => part.Place == "TOpen" && TypeText.Written(part.Part).StartsWith("HeapedVertices<", StringComparison.Ordinal)));
        Assert.Contains(GivenPartsPage.Made(Map.Value), general => general.Name == "GraphSearch.Run" && general.Users.Any(user => user.Type == typeof(MinimumSpanningTree)));
    }

    // The search leaves its parts to whoever calls it, and passing a parameter on chooses nothing.
    [Fact]
    public void Read_APartThatIsPassedOn_IsNotChosen() =>
        Assert.DoesNotContain(
            Map.Value.Types.SelectMany(type => type.Given).SelectMany(given => given.Parts),
            part => part.Part.IsGenericParameter || part.Part.IsInterface);

    // A type that a program wrote says so in its source, and the list says what it was worked out from.
    [Fact]
    public void WrittenOut_NamesEveryTypeThatAProgramWrote()
    {
        var written = Directory.EnumerateFiles(TestRepository.FolderOf("DSAExperimentation"), "*.cs", SearchOption.AllDirectories)
            .Where(file => File.ReadLines(file).Any(line => line.StartsWith(WrittenOut.Mark, StringComparison.Ordinal)))
            .Select(file => Path.GetFileNameWithoutExtension(file)!)
            .Order(StringComparer.Ordinal);

        Assert.Equal(WrittenOut.Types.Select(pair => pair.Written.Name.Split('`')[0]).Order(StringComparer.Ordinal), written);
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

    private static LibraryType Of(Type type) => Map.Value.Types.Single(entry => entry.Type == type);

    private static string Committed(string relativePath)
    {
        var path = Path.Combine(TestRepository.Root(), relativePath);
        return File.Exists(path) ? File.ReadAllText(path).ReplaceLineEndings("\n") : string.Empty;
    }
}
