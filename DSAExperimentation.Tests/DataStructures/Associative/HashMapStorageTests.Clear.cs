using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Tests.DataStructures.Associative;

// HashMapStorage.Clear (program S, R5): every bucket is emptied and the count returns to zero, and the version
// moves on so that a live walk begun before the clear stops.
public sealed partial class HashMapStorageTests
{
    [Fact]
    public void Clear_EmptiesEveryBucket()
    {
        var storage = StorageHolding((1, "a", 1), (2, "b", 2), (5, "c", 3));

        storage.Clear();

        Assert.Equal(0, storage.Count);
        Assert.All(Enumerable.Range(0, storage.BucketCount), bucket => Assert.Equal(-1, storage.BucketHead(bucket)));
    }

    [Fact]
    public void Clear_MovesTheVersionOn()
    {
        var storage = StorageHolding((1, "a", 1));
        var version = storage.Version;

        storage.Clear();

        Assert.NotEqual(version, storage.Version);
    }
}
