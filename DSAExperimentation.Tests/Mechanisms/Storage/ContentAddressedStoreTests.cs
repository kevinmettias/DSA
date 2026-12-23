using DSAExperimentation.Mechanisms.Storage;

namespace DSAExperimentation.Tests.Mechanisms.Storage;

public sealed class ContentAddressedStoreTests
{
    [Fact]
    public void Put_DeduplicatesIdenticalContent()
    {
        var store = new ContentAddressedStore();
        var first = store.Put([1, 2, 3]);
        var second = store.Put([1, 2, 3]);

        Assert.Equal(first, second);
        Assert.Equal(1, store.Count);
        Assert.True(store.TryGet(first, out var content));
        Assert.Equal([1, 2, 3], content);
    }

    [Fact]
    public void TryGet_ReturnsFalseForMissingDigest()
    {
        var store = new ContentAddressedStore();

        Assert.False(store.TryGet("missing", out var content));
        Assert.Null(content);
    }
}
