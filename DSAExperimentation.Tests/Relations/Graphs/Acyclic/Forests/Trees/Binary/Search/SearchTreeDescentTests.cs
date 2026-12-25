using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search;

public sealed class SearchTreeDescentTests
{
    private static readonly BinaryTreeNode<int> Tree = new(4)
    {
        Left = new(2) { Left = new(1), Right = new(3) },
        Right = new(8) { Left = new(6) },
    };

    private static readonly int[] Held = [1, 2, 3, 4, 6, 8];

    [Fact]
    public void Find_GivesTheNodeOfAHeldValueAndNullForAnother()
    {
        for (var value = 0; value < 10; value++)
        {
            var found = SearchTreeDescent.Find(Tree, value, Comparer<int>.Default);

            Assert.Equal(Held.Contains(value) ? value : null, found?.Value);
        }

        Assert.Null(SearchTreeDescent.Find<BinaryTreeNode<int>, int, Comparer<int>>(null, 1, Comparer<int>.Default));
    }

    [Fact]
    public void AtRankAndRankOf_AreEachOthersInverseOnHeldValues()
    {
        for (var rank = 0; rank < Held.Length; rank++)
        {
            Assert.Equal(Held[rank], SearchTreeDescent.AtRank<BinaryTreeNode<int>, int, Counted>(Tree, rank).Value);
            Assert.Equal(rank, RankOf(Held[rank]));
        }

        Assert.Equal((0, 4, 6), (RankOf(0), RankOf(5), RankOf(9)));
    }

    // A count that does not describe the tree is refused, and not read as a node that is missing.
    [Fact]
    public void AtRank_PastWhatTheCountsReach_IsRefused() =>
        Assert.Throws<InvalidOperationException>(() => SearchTreeDescent.AtRank<BinaryTreeNode<int>, int, Counted>(Tree, Held.Length));

    [Fact]
    public void Extremes_AreTheFirstAndTheLastValue()
    {
        Assert.True(SearchTreeExtremes.TryLeast(Tree, out int least));
        Assert.True(SearchTreeExtremes.TryGreatest(Tree, out int greatest));
        Assert.False(SearchTreeExtremes.TryLeast((BinaryTreeNode<int>?)null, out int _));
        Assert.Equal((1, 8, 3, 0), (least, greatest, SearchTreeExtremes.HeightOf(Tree), SearchTreeExtremes.HeightOf<BinaryTreeNode<int>>(null)));
    }

    private static int RankOf(int value) =>
        SearchTreeDescent.RankOf<BinaryTreeNode<int>, int, Comparer<int>, Counted>(Tree, value, Comparer<int>.Default);

    private readonly struct Counted : ISubtreeCount<BinaryTreeNode<int>>
    {
        public static int CountOf(BinaryTreeNode<int>? subtree) => subtree is null ? 0 : 1 + CountOf(subtree.Left) + CountOf(subtree.Right);
    }
}
