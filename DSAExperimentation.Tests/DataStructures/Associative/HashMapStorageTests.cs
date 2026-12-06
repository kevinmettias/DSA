using DSAExperimentation.DataStructures.Associative;

namespace DSAExperimentation.Tests.DataStructures.Associative;

public sealed partial class HashMapStorageTests
{
    private static HashMapStorage<string, int> Storage() => new();

    // A storage holding one entry per row, inserted in the order given. Each row is a
    // (hashCode, key, value) triple with the same positions HashMapStorage.Insert takes.
    private static HashMapStorage<string, int> StorageHolding(params (int HashCode, string Key, int Value)[] rows)
    {
        var storage = Storage();

        foreach (var (hashCode, key, value) in rows)
        {
            storage.Insert(hashCode, key, value);
        }

        return storage;
    }

    [Fact]
    public void Count_NewStorage_IsZero() => Assert.Equal(0, Storage().Count);

    [Fact]
    public void Insert_IncrementsTheCount()
    {
        var storage = Storage();

        storage.Insert(1, "a", 10);
        storage.Insert(2, "b", 20);

        Assert.Equal(2, storage.Count);
    }

    [Fact]
    public void BucketIndexFor_MapsAHashCodeIntoTheBucketRange()
    {
        var storage = Storage();

        Assert.Equal(0, storage.BucketIndexFor(0));
        Assert.True(storage.BucketIndexFor(12_345) >= 0);
    }

    [Fact]
    public void BucketHead_EmptyBucket_IsMinusOne() => Assert.Equal(-1, Storage().BucketHead(0));

    [Fact]
    public void BucketHead_AfterInsert_PointsAtTheNewEntry()
    {
        var storage = Storage();

        storage.Insert(0, "a", 10);

        var head = storage.BucketHead(storage.BucketIndexFor(0));

        Assert.True(head >= 0);
        Assert.Equal("a", storage.Entry(head).Key);
    }

    [Fact]
    public void Entry_ReturnsTheStoredHashCodeKeyAndValue()
    {
        var storage = StorageHolding((7, "a", 10));

        var entry = storage.Entry(storage.BucketHead(storage.BucketIndexFor(7)));

        Assert.Equal(7, entry.HashCode);
        Assert.Equal("a", entry.Key);
        Assert.Equal(10, entry.Value);
    }

    [Fact]
    public void SetEntryValue_ReplacesTheValueAndKeepsTheKey()
    {
        var storage = Storage();
        storage.Insert(7, "a", 10);
        var index = storage.BucketHead(storage.BucketIndexFor(7));

        storage.SetEntryValue(index, 99);

        Assert.Equal(99, storage.Entry(index).Value);
        Assert.Equal("a", storage.Entry(index).Key);
    }

    [Fact]
    public void SnapshotEntries_NewStorage_IsEmpty() => Assert.Empty(Storage().SnapshotEntries());

    [Fact]
    public void SnapshotEntries_ReturnsEveryInsertedEntry()
    {
        var storage = Storage();

        for (var i = 0; i < 10; i++)
        {
            storage.Insert(i, $"k{i}", i);
        }

        Assert.Equal(10, storage.SnapshotEntries().Count);
        Assert.Equal(
            Enumerable.Range(0, 10).Select(i => $"k{i}").OrderBy(k => k),
            storage.SnapshotEntries().Select(e => e.Key).OrderBy(k => k));
    }

    [Fact]
    public void Insert_ChainsCollidingEntriesInTheSameBucket()
    {
        // The buckets start at four, so 0 and 4 collide in the same bucket by construction.
        var storage = StorageHolding((0, "a", 1), (4, "b", 2));

        Assert.Equal(2, storage.Count);
        Assert.Contains("a", storage.SnapshotEntries().Select(e => e.Key));
        Assert.Contains("b", storage.SnapshotEntries().Select(e => e.Key));
    }

    [Fact]
    public void Insert_GrowsPastTheLoadFactorWithoutLosingEntries()
    {
        var storage = Storage();

        for (var i = 0; i < 200; i++)
        {
            storage.Insert(i, $"k{i}", i);
        }

        Assert.Equal(200, storage.Count);
        Assert.Equal(200, storage.SnapshotEntries().Count);
    }

    [Fact]
    public void Insert_AfterGrowth_KeepsEveryEntryFindableFromItsBucket()
    {
        var storage = Storage();

        for (var i = 0; i < 100; i++)
        {
            storage.Insert(i, $"k{i}", i);
        }

        for (var i = 0; i < 100; i++)
        {
            var found = false;

            for (var e = storage.BucketHead(storage.BucketIndexFor(i)); e >= 0; e = storage.Entry(e).Next)
            {
                found |= storage.Entry(e).Key == $"k{i}";
            }

            Assert.True(found, $"k{i} was not reachable from its bucket after growth");
        }
    }

    // The buckets start at four, so hash codes 0, 4 and 8 share bucket 0. Insert puts each
    // new entry at the head of its chain, so StorageHolding((0, "a"), (4, "b"), (8, "c"))
    // chains bucket 0 as c -> b -> a.
    private static HashMapStorage<string, int> ThreeInOneBucket()
        => StorageHolding((0, "a", 1), (4, "b", 2), (8, "c", 3));

    private static List<string> ChainKeys(HashMapStorage<string, int> storage, int bucketIndex)
    {
        var keys = new List<string>();

        for (var e = storage.BucketHead(bucketIndex); e >= 0; e = storage.Entry(e).Next)
        {
            keys.Add(storage.Entry(e).Key);
        }

        return keys;
    }

    [Fact]
    public void Unlink_ChainHead_PointsTheBucketAtTheNextEntry()
    {
        var storage = ThreeInOneBucket();

        storage.Unlink(0, -1, storage.BucketHead(0));

        Assert.Equal(["b", "a"], ChainKeys(storage, 0));
    }

    [Fact]
    public void Unlink_MidChain_SplicesThePreviousEntryPastIt()
    {
        var storage = ThreeInOneBucket();
        var previous = storage.BucketHead(0);

        storage.Unlink(0, previous, storage.Entry(previous).Next);

        Assert.Equal(["c", "a"], ChainKeys(storage, 0));
    }

    [Fact]
    public void Unlink_DecrementsTheCount()
    {
        var storage = ThreeInOneBucket();

        storage.Unlink(0, -1, storage.BucketHead(0));

        Assert.Equal(2, storage.Count);
    }

    [Fact]
    public void Unlink_RemovedEntryIsGoneFromTheSnapshot()
    {
        var storage = ThreeInOneBucket();
        var head = storage.BucketHead(0);

        storage.Unlink(0, -1, head);

        Assert.Equal(["a", "b"], storage.SnapshotEntries().Select(e => e.Key).OrderBy(k => k));
    }

    [Fact]
    public void Unlink_FreedSlotIsReusedByTheNextInsert()
    {
        // The freed slot goes on the free list, so the next insert takes it rather than
        // appending a new one - wherever that insert's own bucket happens to be.
        var storage = ThreeInOneBucket();
        var head = storage.BucketHead(0);
        storage.Unlink(0, -1, head);

        storage.Insert(1, "d", 4);

        Assert.Equal(head, storage.BucketHead(storage.BucketIndexFor(1)));
        Assert.Equal("d", storage.Entry(head).Key);
        Assert.Equal(3, storage.Count);
    }
}
