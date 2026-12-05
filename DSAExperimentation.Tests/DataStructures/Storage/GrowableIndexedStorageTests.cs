using DSAExperimentation.DataStructures.DynamicArray;
using DSAExperimentation.DataStructures.Heap;
using DSAExperimentation.DataStructures.Storage;

namespace DSAExperimentation.Tests.DataStructures.Storage;

// The review's storage mechanics: the neutral primitive is extracted only where two families repeat
// it. DynamicArrayStorage and HeapArray own the same growable indexed buffer, so one algorithm
// written against the storage contract runs over both.
public sealed partial class GrowableIndexedStorageTests
{
    [Fact]
    public void Sum_OverBothStorages_AnswersTheSame()
    {
        var dynamicStorage = new DynamicArrayStorage<int>();
        var heapStorage = new HeapArray<int>();

        foreach (var value in new[] { 1, 2, 3 })
        {
            dynamicStorage.Add(value);
            heapStorage.Add(value);
        }

        Assert.Equal(6, Sum(dynamicStorage));
        Assert.Equal(6, Sum(heapStorage));
    }

    [Fact]
    public void Set_ThroughTheContract_ReplacesTheElement()
    {
        IGrowableIndexedStorage<int> storage = new HeapArray<int>();
        storage.Add(1);
        storage.Add(2);
        storage.Set(0, 10);

        Assert.Equal(10, storage.Get(0));
        Assert.Equal(2, storage.Count);
    }

    [Fact]
    public void DynamicArrayStorage_ThroughTheContract_KeepsItsOrder()
    {
        IGrowableIndexedStorage<int> storage = new DynamicArrayStorage<int>();
        storage.Add(3);
        storage.Add(1);
        storage.Add(2);

        Assert.Equal([3, 1, 2], Snapshot(storage));
    }

    private static int Sum<TStorage>(TStorage storage)
        where TStorage : IGrowableIndexedStorage<int>
    {
        var total = 0;

        for (var index = 0; index < storage.Count; index++)
        {
            total += storage.Get(index);
        }

        return total;
    }

    private static int[] Snapshot<TStorage>(TStorage storage)
        where TStorage : IGrowableIndexedStorage<int>
    {
        var snapshot = new int[storage.Count];

        for (var index = 0; index < snapshot.Length; index++)
        {
            snapshot[index] = storage.Get(index);
        }

        return snapshot;
    }
}
