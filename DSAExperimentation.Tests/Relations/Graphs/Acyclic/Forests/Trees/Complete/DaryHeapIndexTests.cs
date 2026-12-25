using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete;

public sealed class DaryHeapIndexTests
{
    // The default value of the type is the binary heap, not one whose first child sits before the root.
    [Fact]
    public void Default_IsTheBinaryHeap()
    {
        var index = default(DaryHeapIndex);

        Assert.Equal(2, index.BranchingFactor);
        Assert.Equal([1, 3, 5, 7, 9], new[] { 0, 1, 2, 3, 4 }.Select(index.FirstChild).ToArray());
        Assert.Equal([0, 0, 1, 1, 2], new[] { 1, 2, 3, 4, 5 }.Select(index.Parent).ToArray());
    }

    // Each of a node's children has it as their parent, and the children of different nodes are different.
    [Fact]
    public void FirstChild_AndParent_AreOneTheOtherWayOfTheSameTree()
    {
        Assert.All(Enumerable.Range(2, 5), factor =>
        {
            var index = new DaryHeapIndex(factor);

            Assert.All(Enumerable.Range(0, 40), node => Assert.All(
                Enumerable.Range(index.FirstChild(node), factor),
                child => Assert.Equal(node, index.Parent(child))));
        });
    }

    [Fact]
    public void ATreeOfOneChild_IsRefused() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new DaryHeapIndex(1));
}
