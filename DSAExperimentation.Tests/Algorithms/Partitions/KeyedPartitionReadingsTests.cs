using DSAExperimentation.Algorithms.Partitions;
using DSAExperimentation.Relations.Equivalences;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.DisjointSets;
using DSAExperimentation.Relations.Graphs.Properties;

namespace DSAExperimentation.Tests.Algorithms.Partitions;

// LC 737's three examples and a length mismatch, each answered alike by four keyed partitions: similarity follows
// chains of pairs, a word no pair names is similar only to itself, and sentences of different lengths never are,
// even when one is the other's prefix.
public sealed partial class KeyedPartitionReadingsTests
{
    private static readonly (string First, string Second)[] ActingPairs = [("great", "good"), ("fine", "good"), ("drama", "acting"), ("skills", "talent")];
    private static readonly (string First, string Second)[] ChainedPairs = [("manga", "onepiece"), ("platform", "anime"), ("leetcode", "platform"), ("anime", "manga")];
    private static readonly (string First, string Second)[] BrokenPairs = [("manga", "hunterXhunter"), ("platform", "anime"), ("leetcode", "platform"), ("anime", "manga")];
    private static readonly string[] GreatActing = ["great", "acting", "skills"];
    private static readonly string[] FineDrama = ["fine", "drama", "talent"];
    private static readonly string[] LoveLeetcode = ["I", "love", "leetcode"];
    private static readonly string[] LoveOnepiece = ["I", "love", "onepiece"];

    [Fact]
    public void IsSimilar_WordsJoinedThroughAShared_AreSimilar() => Assert.All(UnderEveryArm(ActingPairs, GreatActing, FineDrama), Assert.True);

    [Fact]
    public void IsSimilar_AChainOfPairs_IsFollowed() => Assert.All(UnderEveryArm(ChainedPairs, LoveLeetcode, LoveOnepiece), Assert.True);

    [Fact]
    public void IsSimilar_ABrokenChain_IsNotSimilar() => Assert.All(UnderEveryArm(BrokenPairs, LoveLeetcode, LoveOnepiece), Assert.False);

    [Fact]
    public void IsSimilar_SentencesOfDifferentLengths_AreNotSimilar() => Assert.All(UnderEveryArm(ActingPairs, GreatActing, GreatActing[..2]), Assert.False);

    // The reading over the forest in dictionaries, the member lists, the hand composition and the indexed partition.
    private static bool[] UnderEveryArm((string First, string Second)[] pairs, string[] first, string[] second)
    {
        var words = pairs.SelectMany(pair => new[] { pair.First, pair.Second }).ToArray();

        return
        [
            KeyedPartitionReadings.IsSimilar<ParentMapForest<string>, string>(new(words), pairs, first, second),
            KeyedPartitionReadings.IsSimilar<MemberListPartition<string>, string>(new(words), pairs, first, second),
            KeyedPartitionReadings.IsSimilar<KeyedDisjointSet<string>, string>(new(words), pairs, first, second),
            KeyedPartitionReadings.IsSimilar<IndexedDisjointSets<string, HashVertexMap<string, int>, DisjointSet>, string>(new(words, new(), count => new(count)), pairs, first, second),
        ];
    }
}
