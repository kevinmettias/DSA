using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Benchmarks.Tests;

// Which types count as the library's own (P1.2): the four tiers in the library assembly, and nothing
// from the BCL or the benchmark tier, so a reach is judged against one definition.
public sealed partial class LibraryTiersTests
{
    [Fact]
    public void IsLibraryType_OfALibraryType_IsTrue() => Assert.True(LibraryTiers.IsLibraryType(typeof(Reduce)));

    [Fact]
    public void IsLibraryType_OfABenchmarkType_IsFalse() => Assert.False(LibraryTiers.IsLibraryType(typeof(LibraryReach)));

    [Fact]
    public void IsLibraryType_OfABclType_IsFalse() => Assert.False(LibraryTiers.IsLibraryType(typeof(string)));

    [Fact]
    public void NamespaceOf_OfALibraryType_IsItsTierRelativeNamespace() =>
        Assert.Equal("Algorithms.Graphs.Reducing", LibraryTiers.NamespaceOf(typeof(Reduce)));

    [Fact]
    public void NamespaceOf_OfABclType_IsNull() => Assert.Null(LibraryTiers.NamespaceOf(typeof(string)));
}
