using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Search.Balanced;

// The review's search-tree family: the treap is the first configuration to consume the shared
// rotations. Its observable laws are the BST map's - membership, no duplicates, deletion - with the
// heap order and the priority stream its own.
public sealed partial class TreapTests
{
    [Fact]
    public void Insert_Has_TracksTheValuesAdded()
    {
        var treap = new Treap<int>(new Random(20261205));

        foreach (var value in new[] { 5, 3, 8, 1, 4, 7, 9 })
        {
            treap.Insert(value);
        }

        Assert.Equal(7, treap.Count);
        Assert.All(new[] { 1, 3, 4, 5, 7, 8, 9 }, value => Assert.True(treap.Has(value)));
        Assert.False(treap.Has(6));
        Assert.False(treap.Has(0));
    }

    [Fact]
    public void Insert_Duplicate_IsIgnored()
    {
        var treap = new Treap<int>(new Random(1));
        treap.Insert(4);
        treap.Insert(4);

        Assert.Equal(1, treap.Count);
    }

    [Fact]
    public void TryDelete_RemovesOnlyTheValueAsked()
    {
        var treap = new Treap<int>(new Random(2));

        foreach (var value in new[] { 5, 3, 8, 1, 4, 7, 9 })
        {
            treap.Insert(value);
        }

        Assert.True(treap.TryDelete(3));
        Assert.False(treap.Has(3));
        Assert.Equal(6, treap.Count);

        Assert.False(treap.TryDelete(3));
        Assert.True(treap.Has(1));
        Assert.True(treap.Has(4));
        Assert.True(treap.Has(5));
    }

    [Fact]
    public void InterleavedInsertsAndDeletes_KeepMembershipExact()
    {
        var treap = new Treap<int>(new Random(3));
        var present = new HashSet<int>();

        for (var step = 0; step < 200; step++)
        {
            var value = step % 37;

            if (step % 3 == 0)
            {
                treap.TryDelete(value);
                present.Remove(value);
            }
            else
            {
                treap.Insert(value);
                present.Add(value);
            }
        }

        Assert.Equal(present.Count, treap.Count);

        for (var value = 0; value < 37; value++)
        {
            Assert.Equal(present.Contains(value), treap.Has(value));
        }
    }

    [Fact]
    public void SortedInput_RemainsAMapForEveryValue()
    {
        var treap = new Treap<int>(new Random(4));

        for (var value = 0; value < 500; value++)
        {
            treap.Insert(value);
        }

        Assert.Equal(500, treap.Count);
        Assert.All(Enumerable.Range(0, 500), value => Assert.True(treap.Has(value)));
    }
}
