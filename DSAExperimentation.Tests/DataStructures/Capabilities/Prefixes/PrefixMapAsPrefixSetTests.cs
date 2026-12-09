using DSAExperimentation.DataStructures.Associative.Prefixes;
using DSAExperimentation.DataStructures.Capabilities.Prefixes;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Prefixes;

// A prefix map seen as a set adds a key by storing true and answers every query from the map.
public sealed partial class PrefixMapAsPrefixSetTests
{
    [Fact]
    public void Add_StoresTheKeyInTheMap()
    {
        var map = new SortedPrefixMap<bool>();

        new PrefixMapAsPrefixSet<SortedPrefixMap<bool>>(map).Add("tree");

        Assert.True(map.HasKey("tree"));
    }

    [Fact]
    public void HasKey_IsTheMaps()
    {
        var map = new SortedPrefixMap<bool>();
        map.Set("tree", true);

        Assert.True(new PrefixMapAsPrefixSet<SortedPrefixMap<bool>>(map).HasKey("tree"));
    }

    [Fact]
    public void HasPrefix_IsTheMaps()
    {
        var map = new SortedPrefixMap<bool>();
        map.Set("tree", true);

        Assert.True(new PrefixMapAsPrefixSet<SortedPrefixMap<bool>>(map).HasPrefix("tr"));
    }

    [Fact]
    public void Count_IsTheMaps()
    {
        var map = new SortedPrefixMap<bool>();
        map.Set("tree", true);

        Assert.Equal(1, new PrefixMapAsPrefixSet<SortedPrefixMap<bool>>(map).Count);
    }
}
