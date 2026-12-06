using DSAExperimentation.Domain.Language.English;
using DSAExperimentation.Domain.Science.Dna;
using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Associative.Alphabets;
using DSAExperimentation.DataStructures.Graphs.Hamming;
using DSAExperimentation.Algorithms.Graphs.ShortestPaths.Hamming;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Hamming;

public sealed partial class HammingSearchTests
{
    [Fact]
    public void MutationDistance_ReachableTarget_ReturnsEdgesWalked()
    {
        var allowed = new Set<string>(["hot", "dot", "dog", "cog"]);
        var distance = HammingSearch.MutationDistance<EnglishLowercase>(
            new MutationStart("hit"), new MutationTarget("cog"), allowed);

        Assert.Equal(4, distance);
    }

    [Fact]
    public void MutationDistance_StartEqualsTarget_ReturnsZero()
    {
        var allowed = new Set<string>(["aaa"]);
        var distance = HammingSearch.MutationDistance<EnglishLowercase>(
            new MutationStart("aaa"), new MutationTarget("aaa"), allowed);

        Assert.Equal(0, distance);
    }

    [Fact]
    public void MutationDistance_StartNeedNotBeAMemberOfTheAllowedSet()
    {
        // LeetCode's beginWord/startGene convention: the start is walked from even
        // when the dictionary omits it.
        var allowed = new Set<string>(["ab"]);
        var distance = HammingSearch.MutationDistance<EnglishLowercase>(
            new MutationStart("aa"), new MutationTarget("ab"), allowed);

        Assert.Equal(1, distance);
    }

    [Fact]
    public void MutationDistance_NoPathThroughTheAllowedSet_ReturnsNull()
    {
        var allowed = new Set<string>(["hot", "dot", "dog"]);
        var distance = HammingSearch.MutationDistance<EnglishLowercase>(
            new MutationStart("hit"), new MutationTarget("cog"), allowed);

        Assert.Null(distance);
    }

    [Fact]
    public void MutationDistance_RespectsTheAlphabetItIsGiven()
    {
        // 'z' is unreachable over an alphabet of four capitals however permissive the set is.
        var allowed = new Set<string>(["z"]);
        var distance = HammingSearch.MutationDistance<DnaBases>(
            new MutationStart("A"), new MutationTarget("z"), allowed);

        Assert.Null(distance);
    }

    [Fact]
    public void MutationDistance_TakesTheShortestRouteWhenSeveralExist()
    {
        var allowed = new Set<string>(["ab", "bb", "bc", "ac"]);
        var distance = HammingSearch.MutationDistance<EnglishLowercase>(
            new MutationStart("aa"), new MutationTarget("bc"), allowed);

        Assert.Equal(2, distance);
    }

    // The generated-mutation arm answers what the mutation queue answers on every case: the same
    // distances, with the allowed values plus the start as its dense universe and the same mutations
    // filtered by the allowed set.
    [Fact]
    public void MutationDistance_ValueVertex_ReachableTarget_ReturnsEdgesWalked() =>
        AssertValueVertexAnswersTheReference<EnglishLowercase>(
            new MutationStart("hit"), new MutationTarget("cog"), ["hot", "dot", "dog", "cog"], expected: 4);

    [Fact]
    public void MutationDistance_ValueVertex_StartEqualsTarget_ReturnsZero() =>
        AssertValueVertexAnswersTheReference<EnglishLowercase>(
            new MutationStart("aaa"), new MutationTarget("aaa"), ["aaa"], expected: 0);

    [Fact]
    public void MutationDistance_ValueVertex_StartNeedNotBeAMemberOfTheAllowedSet() =>
        AssertValueVertexAnswersTheReference<EnglishLowercase>(
            new MutationStart("aa"), new MutationTarget("ab"), ["ab"], expected: 1);

    [Fact]
    public void MutationDistance_ValueVertex_NoPathThroughTheAllowedSet_ReturnsNull() =>
        AssertValueVertexAnswersTheReference<EnglishLowercase>(
            new MutationStart("hit"), new MutationTarget("cog"), ["hot", "dot", "dog"], expected: null);

    [Fact]
    public void MutationDistance_ValueVertex_RespectsTheAlphabetItIsGiven() =>
        AssertValueVertexAnswersTheReference<DnaBases>(
            new MutationStart("A"), new MutationTarget("z"), ["z"], expected: null);

    [Fact]
    public void MutationDistance_ValueVertex_TakesTheShortestRouteWhenSeveralExist() =>
        AssertValueVertexAnswersTheReference<EnglishLowercase>(
            new MutationStart("aa"), new MutationTarget("bc"), ["ab", "bb", "bc", "ac"], expected: 2);

    // The arm and the queue over one declared allowed set: both are handed a set built from the same
    // values, so a difference is the search's and never the input's.
    private static void AssertValueVertexAnswersTheReference<TAlphabet>(
        MutationStart start, MutationTarget target, string[] allowed, int? expected)
        where TAlphabet : struct, IAlphabet
    {
        var vertices = new HammingVertices(HammingValues.Build([start.Text, .. allowed]));
        var arm = HammingValueDistances.MutationDistance(
            new HammingMutationSuccessors<TAlphabet>(new Set<string>(allowed)), vertices, start, target);

        Assert.Equal(expected, arm);
        Assert.Equal(HammingSearch.MutationDistance<TAlphabet>(start, target, new Set<string>(allowed)), arm);
    }
}
