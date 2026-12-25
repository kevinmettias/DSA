using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Augmented;

// The review's search-tree family, the order-statistic configuration: selection and rank answer from
// the subtree sizes the shared rotations keep exact. A reference sorted list decides both on a random
// operation sequence.
public sealed partial class OrderStatisticTreapTests
{
    [Fact]
    public void Select_AnswersEveryRankInOrder()
    {
        var tree = new OrderStatisticTreap<int>(new Random(20261205));

        foreach (var value in new[] { 5, 3, 8, 1, 4 })
        {
            tree.Insert(value);
        }

        Assert.Equal(5, tree.Count);
        Assert.Equal([1, 3, 4, 5, 8], Enumerable.Range(0, 5).Select(tree.Select));
    }

    [Fact]
    public void RankOf_CountsTheSmallerValues()
    {
        var tree = new OrderStatisticTreap<int>(new Random(1));

        foreach (var value in new[] { 5, 3, 8, 1, 4 })
        {
            tree.Insert(value);
        }

        Assert.Equal(0, tree.RankOf(0));
        Assert.Equal(0, tree.RankOf(1));
        Assert.Equal(2, tree.RankOf(4));
        Assert.Equal(4, tree.RankOf(7));
        Assert.Equal(5, tree.RankOf(9));
    }

    [Fact]
    public void Select_OutOfRange_Throws()
    {
        var tree = new OrderStatisticTreap<int>(new Random(2));
        tree.Insert(1);

        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Select(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => tree.Select(1));
    }

    [Fact]
    public void RandomOperations_AgreeWithASortedReference()
    {
        var random = new Random(3);
        var tree = new OrderStatisticTreap<int>(new Random(4));
        var reference = new List<int>();

        for (var step = 0; step < 300; step++)
        {
            var value = random.Next(0, 40);

            if (step % 3 == 0)
            {
                if (tree.TryDelete(value))
                {
                    reference.Remove(value);
                }
            }
            else
            {
                tree.Insert(value);

                if (!reference.Contains(value))
                {
                    reference.Add(value);
                    reference.Sort();
                }
            }

            Assert.Equal(reference.Count, tree.Count);

            if (reference.Count > 0)
            {
                var rank = random.Next(reference.Count);
                Assert.Equal(reference[rank], tree.Select(rank));

                var smaller = reference.FindIndex(candidate => candidate >= value);
                Assert.Equal(smaller < 0 ? reference.Count : smaller, tree.RankOf(value));
            }
        }
    }

    [Fact]
    public void DuplicateInsert_KeepsTheSizes()
    {
        var tree = new OrderStatisticTreap<int>(new Random(5));
        tree.Insert(7);
        tree.Insert(7);

        Assert.Equal(1, tree.Count);
        Assert.Equal(7, tree.Select(0));
    }
}
