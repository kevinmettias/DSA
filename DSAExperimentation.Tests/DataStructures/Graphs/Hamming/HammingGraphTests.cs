using DSAExperimentation.Domain.Computing.Hashing;
using DSAExperimentation.Domain.Science.Dna;
using DSAExperimentation.DataStructures.Associative.Alphabets;
using DSAExperimentation.DataStructures.Graphs.Hamming;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Hamming;

public sealed partial class HammingGraphTests
{
    public static TheoryData<OneApartExample> IsOneApartExamples =>
        new()
        {
            { new OneApartExample(First: "abc", Second: "abd", Expected: true) },
            { new OneApartExample(First: "abc", Second: "abc", Expected: false) },
            { new OneApartExample(First: "abc", Second: "axd", Expected: false) },
            { new OneApartExample(First: "a", Second: "b", Expected: true) },
        };

    [Fact]
    public void Build_SeedsTheRootEvenWhenTheValueSetOmitsIt()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot"]);
        var found = graph.TryGetNode("hit", out var root);

        Assert.True(found);
        Assert.Same(root, graph.Root);
    }

    [Fact]
    public void Build_JoinsExactlyThePairsOneCharacterApart()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot", "dog"]);
        var found = graph.TryGetNode("hot", out var hot);

        Assert.True(found);

        // hit-hot and hot-dot are one apart; hot-dog differs in two positions.
        Assert.Equal(["dot", "hit"], hot.Neighbors.Select(n => n.Value).OrderBy(v => v));
    }

    [Fact]
    public void Build_WiresEveryEdgeInBothDirections()
    {
        var graph = HammingGraph.Build("aa", ["ab"]);

        AssertBothValuesBecameNodes(graph);
        AssertEachNodeReachesTheOther(graph);
    }

    [Fact]
    public void Build_DeduplicatesRepeatedValues()
    {
        var graph = HammingGraph.Build("aa", ["ab", "ab", "aa"]);
        var found = graph.TryGetNode("ab", out var node);

        Assert.True(found);
        Assert.Single(node.Neighbors);
    }

    // The identity the map files values under changes only the node order Build wires over, never
    // which values become nodes or which pairs are one apart.
    [Fact]
    public void Build_WithAComparer_AnswersWhatTheDefaultBuildAnswers()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot", "dog"], ProcessIndependentStringComparer.Instance);
        var hotFound = graph.TryGetNode("hot", out var hot);
        var rootFound = graph.TryGetNode("hit", out var root);

        Assert.True(hotFound);
        Assert.True(rootFound);
        Assert.Same(root, graph.Root);
        Assert.Equal(["dot", "hit"], hot.Neighbors.Select(neighbor => neighbor.Value).OrderBy(value => value));
    }

    [Fact]
    public void TryGetNode_ValueNotInTheGraph_ReturnsFalse()
    {
        var graph = HammingGraph.Build("aa", ["ab"]);
        var found = graph.TryGetNode("zz", out _);

        Assert.False(found);
    }

    [Theory]
    [MemberData(nameof(IsOneApartExamples))]
    public void IsOneApart_ComparesEqualLengthStrings_ReturnsTrueOnlyForASingleDifference(OneApartExample example)
    {
        var oneApart = HammingGraph.IsOneApart(example.First, example.Second);

        Assert.Equal(example.Expected, oneApart);
    }

    [Fact]
    public void IsOneApart_IsSymmetric()
    {
        var forward = HammingGraph.IsOneApart("abc", "abd");
        var backward = HammingGraph.IsOneApart("abd", "abc");

        Assert.Equal(forward, backward);
    }

    [Fact]
    public void OneCharacterMutations_ProducesEveryReplacementAndNeverTheOriginal()
    {
        var mutations = HammingGraph.OneCharacterMutations<FirstThreeLetters>("ab").ToList();
        var sorted = mutations.OrderBy(m => m, StringComparer.Ordinal);

        Assert.Equal(["aa", "ac", "bb", "cb"], sorted);
        Assert.DoesNotContain("ab", mutations);
    }

    [Fact]
    public void OneCharacterMutations_YieldsPositionsTimesAlphabetMinusOneResults()
    {
        var overTheAlphabet = HammingGraph.OneCharacterMutations<DnaBases>("AAAA").ToList();

        Assert.Equal(4 * 3, overTheAlphabet.Count);

        // A source character outside the alphabet is never skipped, so that
        // position contributes a full alphabet's worth of replacements instead.
        var outsideTheAlphabet = HammingGraph.OneCharacterMutations<DnaBases>("aAAA").ToList();

        Assert.Equal(4 * 3 + 1, outsideTheAlphabet.Count);
    }

    [Fact]
    public void OneCharacterMutations_RestoresItsBufferBetweenPositions()
    {
        // A stale buffer would leak an earlier position's replacement into later
        // results; every mutation must differ from the source in exactly one place.
        var mutations = HammingGraph.OneCharacterMutations<FirstTwoLetters>("aaa");

        Assert.All(mutations, m =>
        {
            var oneApart = HammingGraph.IsOneApart("aaa", m);

            Assert.True(oneApart);
        });
    }

    // The value representation answers the graph's own wiring on the same fixtures: the universe ranks
    // exactly the graph's nodes, with the root appended when the values omit it, and a value's
    // successors are its node's neighbours' values.
    [Fact]
    public void ValueRepresentation_RanksEveryGraphValueAndTheRoot()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot", "dog"]);
        var vertices = new HammingVertices(HammingValues.Build(graph, ["hot", "dot", "dog"]));

        var ranked = Enumerable.Range(0, vertices.Count)
            .Select(vertices.VertexAt)
            .OrderBy(value => value, StringComparer.Ordinal);

        Assert.Equal(["dog", "dot", "hit", "hot"], ranked);
    }

    [Fact]
    public void ValueRepresentation_KeepsARepeatedValueOneVertex()
    {
        var graph = HammingGraph.Build("aa", ["ab", "ab", "aa"]);

        var vertices = new HammingVertices(HammingValues.Build(graph, ["ab", "ab", "aa"]));

        Assert.Equal(2, vertices.Count);
    }

    [Fact]
    public void ValueSuccessors_AreTheNodesOwnNeighbours()
    {
        var graph = HammingGraph.Build("hit", ["hot", "dot", "dog"]);
        var found = graph.TryGetNode("hot", out var hot);
        Assert.True(found);

        var successors = SuccessorsOf(graph, ["hot", "dot", "dog"]);
        var children = successors.Successors("hot");
        var byValue = Enumerable.Range(0, children.Count)
            .Select(children.Get)
            .OrderBy(value => value, StringComparer.Ordinal);

        Assert.Equal(hot.Neighbors.Count, children.Count);
        Assert.Equal(["dot", "hit"], byValue);
    }

    private static HammingSuccessors SuccessorsOf(HammingGraph graph, string[] values)
    {
        var representation = HammingValues.Build(graph, values);

        return new HammingSuccessors(HammingValueGraph.Build(graph, representation));
    }

    private static void AssertBothValuesBecameNodes(HammingGraph graph)
    {
        var foundFirst = graph.TryGetNode("aa", out _);
        var foundSecond = graph.TryGetNode("ab", out _);

        Assert.True(foundFirst);
        Assert.True(foundSecond);
    }

    private static void AssertEachNodeReachesTheOther(HammingGraph graph)
    {
        graph.TryGetNode("aa", out var first);
        graph.TryGetNode("ab", out var second);

        Assert.Contains(second, first.Neighbors);
        Assert.Contains(first, second.Neighbors);
    }

    // One example pair: two equal-length strings and whether they differ in exactly
    // one position. Named fields rather than two adjacent `string` positions, so the
    // row states which value it is talking about.
    public readonly record struct OneApartExample(string First, string Second, bool Expected);

    private readonly struct FirstTwoLetters : IAlphabet
    {
        public static int Size => 2;

        private static LetterRun Run => new('a', Size);

        public static int IndexOf(char letter) => Run.IndexOf(letter);

        public static bool TryIndexOf(char letter, out int index) => Run.TryIndexOf(letter, out index);

        public static char LetterAt(int index) => Run.LetterAt(index);
    }

    private readonly struct FirstThreeLetters : IAlphabet
    {
        public static int Size => 3;

        private static LetterRun Run => new('a', Size);

        public static int IndexOf(char letter) => Run.IndexOf(letter);

        public static bool TryIndexOf(char letter, out int index) => Run.TryIndexOf(letter, out index);

        public static char LetterAt(int index) => Run.LetterAt(index);
    }
}
