using DSAExperimentation.Algorithms.Graphs.Reducing;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Benchmarks.Tests;

// Which types count as the library's own (P1.2): every family of the library assembly, and nothing
// from the BCL or the benchmark tier, so a reach is judged against one definition.
public sealed partial class LibraryTiersTests
{
    [Fact]
    public void IsLibraryType_OfALibraryType_IsTrue() => Assert.True(LibraryTiers.IsLibraryType(typeof(Reduce)));

    // One type of each family: a family nobody listed is still the library's.
    [Theory]
    [InlineData(typeof(IRoundedMonoid<>))]
    [InlineData(typeof(IWeightMatrix<>))]
    [InlineData(typeof(RoundingError))]
    public void IsLibraryType_OfATypeInANewerFamily_IsTrue(Type type) => Assert.True(LibraryTiers.IsLibraryType(type));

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
