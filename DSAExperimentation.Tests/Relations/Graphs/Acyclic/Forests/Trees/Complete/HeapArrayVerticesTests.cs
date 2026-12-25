using DSAExperimentation.DataStructures.Sequences.Arrays;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Complete;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Complete;

// The heap array's dense universe, held to the bijection: every slot below Count is a vertex, and a
// slot's index is its own identity.
public sealed partial class HeapArrayVerticesTests
{
    private const int SlotCount = 7;

    [Fact]
    public void Count_IsTheSlotsTheStorageHolds()
    {
        var storage = Storage();
        var vertices = new HeapArrayVertices<int>(storage);

        Assert.Equal(SlotCount, vertices.Count);

        storage.Add(SlotCount);

        Assert.Equal(SlotCount + 1, vertices.Count);
    }

    [Fact]
    public void VertexAt_IsTheSlotItself()
    {
        var vertices = new HeapArrayVertices<int>(Storage());

        Assert.All(
            Enumerable.Range(0, SlotCount),
            index => Assert.Equal(index, vertices.VertexAt(index)));
    }

    [Fact]
    public void IndexOf_IsTheSlotItself()
    {
        var vertices = new HeapArrayVertices<int>(Storage());

        Assert.All(
            Enumerable.Range(0, SlotCount),
            index => Assert.Equal(index, vertices.IndexOf(index)));
    }

    [Fact]
    public void VertexAt_PastTheLastSlot_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(
            () => new HeapArrayVertices<int>(Storage()).VertexAt(SlotCount));

    private static HeapArray<int> Storage()
    {
        var storage = new HeapArray<int>();

        for (var slot = 0; slot < SlotCount; slot++)
        {
            storage.Add(slot);
        }

        return storage;
    }
}
