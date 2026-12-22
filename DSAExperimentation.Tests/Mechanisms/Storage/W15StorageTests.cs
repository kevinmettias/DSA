using DSAExperimentation.DataStructures.Storage;
using DSAExperimentation.Mechanisms.Storage;

namespace DSAExperimentation.Tests.Mechanisms.Storage;

// W15: the write-ahead log rebuilds state after a simulated crash; the LSM store matches an
// in-memory map on lookups, tombstones, ranges and compaction; the columnar archetype store joins
// components and rejects stale entity handles after slot reuse.
public sealed class W15StorageTests
{
    [Fact]
    public void WriteAheadLog_RebuildsStateAndTruncates()
    {
        var log = new WriteAheadLog<int>(0, (state, record) => state + int.Parse(record));
        log.Append("1");
        log.Append("2");
        log.Append("3");

        Assert.Equal(6, log.Rebuild());
        Assert.Equal(3, log.Rebuild(2));
        log.Truncate(1);
        Assert.Equal(5, log.Rebuild());
    }

    [Fact]
    public void LsmStore_MatchesMapAfterCompactionAndRangeScan()
    {
        var store = new LsmKeyValueStore<int>(2);
        var reference = new Dictionary<string, int>();

        for (var key = 0; key < 20; key++)
        {
            var name = $"k{key:D2}";
            store.Set(name, key);
            reference[name] = key;
        }

        store.Set("k05", 500);
        store.Delete("k07");
        store.Compact();

        foreach (var pair in reference)
        {
            var expected = pair.Key == "k07";
            Assert.Equal(!expected, store.TryGet(pair.Key, out var value));

            if (!expected)
            {
                Assert.Equal(pair.Key == "k05" ? 500 : pair.Value, value);
            }
        }

        var range = store.Range("k04", "k08");
        Assert.Equal(["k04", "k05", "k06", "k08"], range.Select(pair => pair.Key));
    }

    [Fact]
    public void ColumnarStore_QueriesComponentsAndRejectsStaleHandle()
    {
        var store = new ColumnarArchetypeStore();
        var first = store.Create("position", "velocity");
        var second = store.Create("position");
        store.Set(first, "position", 10);
        store.Set(first, "velocity", 3);
        store.Set(second, "position", 20);

        Assert.Equal([first], store.Query("position", "velocity"));
        Assert.Equal(10, store.Get<int>(first, "position"));
        Assert.True(store.Remove(first));
        Assert.False(store.Remove(first));

        var reused = store.Create("position");
        Assert.Equal(first.Index, reused.Index);
        Assert.NotEqual(first.Generation, reused.Generation);
        Assert.Throws<ArgumentException>(() => store.Get<int>(first, "position"));
    }
}
