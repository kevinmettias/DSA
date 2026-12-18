using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Adjacency;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Graphs;

// The weighted graph representations (program S; phase 5): the adjacency array of growable lists and the compressed
// runs, each running WeightedSuccessorsContractTests. The weighted representation benchmark compares each under
// Kruskal and Prim rather than one arm per configuration, so this family declares its law configurations only.
/// <summary>The weighted graph representation family's configurations.</summary>
[Family(typeof(IWeightedSuccessors<,,>), LawSuite = "WeightedSuccessorsContractTests")]
public static class WeightedSuccessorsConfigurations
{
    /// <summary>One list of weighted out-edges per vertex.</summary>
    /// <param name="vertexCount">How many vertices the graph has.</param>
    /// <param name="edges">The weighted edges.</param>
    /// <returns>The representation.</returns>
    [Configuration("AdjacencyArray", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(ListEdges<int, int>) })]
    public static WeightedAdjacencyArray<int> AdjacencyArray(int vertexCount, IReadOnlyList<(int From, int To, int Weight)> edges)
    {
        var adjacency = Enumerable.Range(0, vertexCount).Select(_ => new List<(int Weight, int Target)>()).ToArray();

        foreach (var (from, to, weight) in edges)
        {
            adjacency[from].Add((weight, to));
        }

        return new(adjacency);
    }

    /// <summary>The compressed runs.</summary>
    /// <param name="vertexCount">How many vertices the graph has.</param>
    /// <param name="edges">The weighted edges.</param>
    /// <returns>The representation.</returns>
    [Configuration("Compressed", Rung.Closed, ConfigurationRole.General, ConfigurationStatus.Verified, LawSuiteArguments = new[] { typeof(CompressedWeightedEdges<int>) })]
    public static CompressedWeightedSuccessors<int> Compressed(int vertexCount, IReadOnlyList<(int From, int To, int Weight)> edges) =>
        new(new CompressedWeightedGraph<int>(vertexCount, edges));
}
