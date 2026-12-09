using DSAExperimentation.DataStructures.Associative;
using DSAExperimentation.DataStructures.Graphs.Properties;
using DSAExperimentation.DataStructures.Graphs;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Properties;

// The property map's configurations, each running PropertyMapContractTests (program S): the chained hash map and
// the BCL dictionary, open addressing, direct addressing over a dense universe, the sorted array, and the
// association list.
public static partial class PropertyMapContracts
{
    private const int Keys = 24;

    /// <summary>The library's chained hash map, through its vertex-map adapter.</summary>
    public sealed class ChainedHashMap : PropertyMapContractTests<HashMapVertexMap<int, int>>
    {
        protected override HashMapVertexMap<int, int> Create() => new();
    }

    /// <summary>The BCL dictionary behind the hashed vertex map.</summary>
    public sealed class Dictionary : PropertyMapContractTests<HashVertexMap<int, int>>
    {
        protected override HashVertexMap<int, int> Create() => new();
    }

    /// <summary>Open addressing.</summary>
    public sealed class OpenAddressing : PropertyMapContractTests<ProbingVertexMap<int, int, StructuralIdentity<int>>>
    {
        protected override ProbingVertexMap<int, int, StructuralIdentity<int>> Create() => new();
    }

    /// <summary>Direct addressing over the keys' dense universe.</summary>
    public sealed class DirectAddressing : PropertyMapContractTests<DenseVertexMap<int, int, DenseRangeVertices>>
    {
        protected override DenseVertexMap<int, int, DenseRangeVertices> Create() => new(new DenseRangeVertices(Keys));
    }

    /// <summary>The sorted array.</summary>
    public sealed class SortedArray : PropertyMapContractTests<SortedArrayMap<int, int>>
    {
        protected override SortedArrayMap<int, int> Create() => new();
    }

    /// <summary>The association list.</summary>
    public sealed class Association : PropertyMapContractTests<AssociationList<int, int>>
    {
        protected override AssociationList<int, int> Create() => new();
    }
}
