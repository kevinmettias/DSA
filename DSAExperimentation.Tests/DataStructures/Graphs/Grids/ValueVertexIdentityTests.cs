using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Algorithms.Graphs.Dags.Trees.Folding;
using DSAExperimentation.Algorithms.Graphs.Folding;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Grids;

// The probe the value-vertex path exists for: a struct vertex with no class node behind it, walked
// through the graph tier (which asks identity through a visited set) and the tree tier (which asks
// none at all). The vertex reports which equality path ran - the typed IEquatable one, or the boxed
// object one - to an observer the test owns, so value identity is observed rather than inferred.
public sealed partial class ValueVertexIdentityTests
{
    private const int ProbeVertexCount = 7;

    [Fact]
    public void ReduceGraph_ValueVertexTopology_AsksIdentityThroughIEquatable()
    {
        var watch = new EqualsWatch();
        var visited = new HashSet<ProbeVertex>();

        var count = Reduce.Graph<
            ProbeTreeSuccessors, ProbeVertex, ProbeChildren,
            DepthFirstReduceOrder<ProbeVertex>, CountNodesReduceAlgebra, int, HashVertexSet<ProbeVertex>>(
            new ProbeTreeSuccessors(watch), new ProbeVertex(0, watch), 0, new HashVertexSet<ProbeVertex>(visited));

        Assert.Equal(ProbeVertexCount, count);
        Assert.NotEqual(0, watch.TypedCalls);
        Assert.Equal(0, watch.BoxedCalls);
    }

    [Fact]
    public void TreeFold_ValueVertexTopology_NeedsNoClassNode()
    {
        var watch = new EqualsWatch();

        var count = TreeFold.Fold<
            ProbeTreeSuccessors, ProbeVertex, ProbeChildren,
            CountNodesFoldAlgebra, int>(new ProbeTreeSuccessors(watch), new ProbeVertex(0, watch), default);

        Assert.Equal(ProbeVertexCount, count);
        Assert.Equal(0, watch.BoxedCalls);
    }

    // Counts how each test's walk asked its vertices for equality. GetHashCode is constant so the
    // visited set must actually compare an entry on every add - otherwise seven distinct ids can land
    // in seven buckets and the identity path is never taken, so the probe would pass vacuously.
    private sealed class EqualsWatch
    {
        public int TypedCalls { get; private set; }

        public int BoxedCalls { get; private set; }

        public void Typed() => TypedCalls++;

        public void Boxed() => BoxedCalls++;
    }

    private readonly struct ProbeVertex(int id, EqualsWatch watch) : IEquatable<ProbeVertex>
    {
        public int Id { get; } = id;

        public bool Equals(ProbeVertex other)
        {
            watch.Typed();
            return Id == other.Id;
        }

        public override bool Equals(object? obj)
        {
            watch.Boxed();
            return obj is ProbeVertex other && Equals(other);
        }

        public override int GetHashCode() => 0;
    }

    // A perfect binary tree of seven vertices in heap layout: id i has children 2i + 1 and 2i + 2.
    private readonly struct ProbeChildren(ProbeVertex vertex, EqualsWatch watch) : IChildren<ProbeVertex>
    {
        private readonly int _first = (2 * vertex.Id) + 1;

        public int Count => _first >= ProbeVertexCount ? 0 : Math.Min(2, ProbeVertexCount - _first);

        public ProbeVertex Get(int index) => new(_first + index, watch);
    }

    // The same value is a tree tier witness, so the graph tier accepts it through the refinement
    // chain: the probe walks one topology through both engines.
    private readonly struct ProbeTreeSuccessors(EqualsWatch watch) : ITreeSuccessors<ProbeVertex, ProbeChildren>
    {
        public ProbeChildren Successors(ProbeVertex vertex) => new(vertex, watch);
    }

    private readonly struct CountNodesReduceAlgebra : IReduceAlgebra<ProbeVertex, int>
    {
        public static int Seed => 0;

        public static int Enter(int state, ProbeVertex node, int depth) => state + 1;
    }

    private readonly struct CountNodesFoldAlgebra : IFoldAlgebra<ProbeVertex, int>
    {
        public int Empty => 0;

        public int Combine(ProbeVertex node, ReadOnlySpan<int> children)
        {
            var count = 1;

            foreach (var child in children)
            {
                count += child;
            }

            return count;
        }
    }
}
