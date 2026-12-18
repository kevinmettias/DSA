using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Capabilities.Properties;
using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Properties;

// The property maps (program S; phase 5): the chained hash map and BCL dictionary, open addressing, direct addressing
// over a dense universe, the sorted array and the association list, each running PropertyMapContractTests.
/// <summary>The property map family's configurations.</summary>
[Family(typeof(IPropertyMap<int, int>), LawSuite = "PropertyMapContractTests", Benchmark = "PropertyMapImplementationBenchmarks")]
public static class PropertyMapConfigurations
{
    /// <summary>The library's chained hash map, through its vertex-map adapter.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("ChainedHashMap", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static HashMapVertexMap<int, int> ChainedHashMap() => new();

    /// <summary>The BCL dictionary behind the hashed vertex map.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("Dictionary", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static HashVertexMap<int, int> Dictionary() => new();

    /// <summary>Open addressing.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("OpenAddressing", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ProbingVertexMap<int, int, StructuralIdentity<int>> OpenAddressing() => new();

    /// <summary>Direct addressing over the keys' dense universe.</summary>
    /// <param name="keys">How many distinct keys the universe holds.</param>
    /// <returns>An empty map.</returns>
    [Configuration("DirectAddressing", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static DenseVertexMap<int, int, DenseRangeVertices> DirectAddressing(int keys) => new(new DenseRangeVertices(keys));

    /// <summary>The sorted array.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("SortedArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, Benchmarked = true)]
    public static SortedArrayMap<int, int> SortedArray() => new();

    /// <summary>The association list.</summary>
    /// <returns>An empty map.</returns>
    [Configuration("Association", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static AssociationList<int, int> Association() => new();
}
