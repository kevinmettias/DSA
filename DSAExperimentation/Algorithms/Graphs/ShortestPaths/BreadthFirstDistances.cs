using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.Algorithms.Graphs.Reducing;

namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// Every reachable node's edge count from root: Reduce.Graph in BreadthFirstReduceOrder with
// DistanceMapReduceAlgebra, named once so a call site states only the three types that vary - the
// node, its topology and its children - instead of the six the engine call spells out. Breadth-first
// order is what makes the depth a node is reported at its shortest edge count; DistanceMapReduceAlgebra
// records why the map covers every reachable node instead of stopping at a target. Each of the three
// also has a universe-keyed form for a value vertex: it names the graph's dense IDenseVertices beside
// the successors, so the walk's guard is a bool array indexed by the vertex's own rank rather than a
// visited set of hashed vertices.
//
// Its own file, not a ShortestPath method, for §16.1's reason: the same output shape as Dijkstra's
// distances, no shared mechanism. GridShortestPath and HammingDistances are this call fixed to one node
// type each, and forward here.
//
// What naming it costs: TNode is a reference type, so this method is shared generic code and its call
// into Reduce.Graph costs one generic-dictionary lookup per search, not per node; the walk itself runs as
// the same instantiation a caller spelling out all six types gets.
/// <summary>Every reachable node's edge count from a root, by a breadth-first reduce.</summary>
public static class BreadthFirstDistances
{
    /// <summary>Counts the fewest edges from a root to every node it reaches.</summary>
    /// <param name="root">The node the counts start from.</param>
    /// <returns>
    /// Each reachable node mapped to its shortest edge count from <paramref name="root"/>, which maps to 0.
    /// </returns>
    public static Dictionary<TNode, int> From<TNode, TTopology, TChildren>(TNode root)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => Reduce.Graph<
            TNode, TTopology, TChildren,
            BreadthFirstReduceOrder<TNode>,
            DistanceMapReduceAlgebra<TNode>, Dictionary<TNode, int>>(root);

    // The same map when the vertex is its own dense index: DenseVertexSet's bool array replaces the
    // visited set, so no vertex is hashed. Every root named here must be a vertex of the universe,
    // since the guard indexes by rank.
    /// <summary>Counts the fewest edges from a root to every vertex it reaches, in a universe-keyed graph.</summary>
    /// <typeparam name="TSuccessors">The graph's adjacency, as a value carrying its own context.</typeparam>
    /// <typeparam name="TVertices">The graph's vertex universe, whose index is each vertex's own identity.</typeparam>
    /// <typeparam name="TVertex">The vertex type, keyed by its own equality.</typeparam>
    /// <typeparam name="TChildren">The successors view the adjacency returns.</typeparam>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">The graph's vertex universe.</param>
    /// <param name="root">The vertex the counts start from, which must be a vertex of the universe.</param>
    /// <returns>Each reachable vertex mapped to its shortest edge count from <paramref name="root"/>, which maps to 0.</returns>
    public static Dictionary<TVertex, int> From<TSuccessors, TVertices, TVertex, TChildren>(
        TSuccessors successors, TVertices vertices, TVertex root)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Reduce.Graph<
            TSuccessors, TVertices, TVertex, TChildren,
            BreadthFirstReduceOrder<TVertex>,
            DistanceMapReduceAlgebra<TVertex>, Dictionary<TVertex, int>>(successors, vertices, root);

    // One target's edge count, from a walk that stops at the first node of the depth holding it
    // rather than mapping everything the root reaches: DistanceToTarget is done once it enters the
    // target, and declares StopsEarly so the walk asks it. The ask is a lookup at every node, so this
    // wins only when the target is reached well before the whole map would be.
    /// <summary>Counts the fewest edges from a root to one target, stopping once the target is reached.</summary>
    /// <param name="root">The node the count starts from.</param>
    /// <param name="target">The node whose distance is wanted, compared by its own equality.</param>
    /// <returns>
    /// The fewest edges from <paramref name="root"/> to <paramref name="target"/>, 0 when they are equal, or
    /// null when the root does not reach the target.
    /// </returns>
    public static int? To<TNode, TTopology, TChildren>(TNode root, TNode target)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => Reduce.Graph<
            TNode, TTopology, TChildren,
            BreadthFirstReduceOrder<TNode>,
            DistanceToTarget<TNode>, TargetSearch<TNode>, HashVertexSet<TNode>>(
            root, new TargetSearch<TNode>(target, Distance: null), new HashVertexSet<TNode>()).Distance;

    // The same stopping search over a dense universe: the guard is a bool array keyed by the vertex's
    // rank rather than a visited set of hashed vertices. The root must be a vertex of the universe.
    /// <summary>Counts the fewest edges from a root to one target in a universe-keyed graph, stopping once the target is reached.</summary>
    /// <typeparam name="TSuccessors">The graph's adjacency, as a value carrying its own context.</typeparam>
    /// <typeparam name="TVertices">The graph's vertex universe, whose index is each vertex's own identity.</typeparam>
    /// <typeparam name="TVertex">The vertex type, compared by its own equality.</typeparam>
    /// <typeparam name="TChildren">The successors view the adjacency returns.</typeparam>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">The graph's vertex universe.</param>
    /// <param name="root">The vertex the count starts from, which must be a vertex of the universe.</param>
    /// <param name="target">The vertex whose distance is wanted, compared by its own equality.</param>
    /// <returns>
    /// The fewest edges from <paramref name="root"/> to <paramref name="target"/>, 0 when they are equal, or
    /// null when the root does not reach the target.
    /// </returns>
    public static int? To<TSuccessors, TVertices, TVertex, TChildren>(
        TSuccessors successors, TVertices vertices, TVertex root, TVertex target)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Reduce.Graph<
            TSuccessors, TVertices, TVertex, TChildren,
            NaturalChildOrder<TVertex, TChildren>, TChildren,
            BreadthFirstReduceOrder<TVertex>,
            DistanceToTarget<TVertex>, TargetSearch<TVertex>>(
            successors, vertices, root, new TargetSearch<TVertex>(target, Distance: null)).Distance;

    // Every node's edge count from the nearest of several roots: one breadth-first search with every
    // root at depth 0 - what "how far is each cell from the nearest rotten orange, the nearest 0"
    // asks - rather than one search per root.
    /// <summary>Counts the fewest edges to every reachable node from whichever root is nearest.</summary>
    /// <param name="roots">The nodes the counts start from, each at distance 0.</param>
    /// <returns>Each node some root reaches mapped to its fewest edges from the nearest root.</returns>
    public static Dictionary<TNode, int> FromAll<TNode, TTopology, TChildren>(IEnumerable<TNode> roots)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        => Reduce.GraphFromAll<
            TNode, TTopology, TChildren,
            BreadthFirstReduceOrder<TNode>,
            DistanceMapReduceAlgebra<TNode>, Dictionary<TNode, int>>(roots, []);

    // The multi-source map over a dense universe: every root must be a vertex of the universe, since
    // the guard indexes by rank.
    /// <summary>Counts the fewest edges to every reachable vertex from whichever root is nearest, in a universe-keyed graph.</summary>
    /// <typeparam name="TSuccessors">The graph's adjacency, as a value carrying its own context.</typeparam>
    /// <typeparam name="TVertices">The graph's vertex universe, whose index is each vertex's own identity.</typeparam>
    /// <typeparam name="TVertex">The vertex type, keyed by its own equality.</typeparam>
    /// <typeparam name="TChildren">The successors view the adjacency returns.</typeparam>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">The graph's vertex universe.</param>
    /// <param name="roots">The vertices the counts start from, each at distance 0 and each a vertex of the universe.</param>
    /// <returns>Each vertex some root reaches mapped to its fewest edges from the nearest root.</returns>
    public static Dictionary<TVertex, int> FromAll<TSuccessors, TVertices, TVertex, TChildren>(
        TSuccessors successors, TVertices vertices, IEnumerable<TVertex> roots)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        => Reduce.GraphFromAll<
            TSuccessors, TVertices, TVertex, TChildren,
            BreadthFirstReduceOrder<TVertex>,
            DistanceMapReduceAlgebra<TVertex>, Dictionary<TVertex, int>>(successors, vertices, roots);

    // The universe walks with their distances in a caller-supplied property map too: over a dense
    // universe a DenseVertexMap keeps one slot per vertex beside the dense visited set, so the whole
    // search hashes nothing. The map is filled in place and an unreached vertex stays unset.
    /// <summary>
    /// Fills a caller-supplied map with the fewest edges from a root to every vertex it reaches, in a
    /// universe-keyed graph.
    /// </summary>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">The graph's vertex universe.</param>
    /// <param name="root">The vertex the counts start from, which must be a vertex of the universe.</param>
    /// <param name="distances">
    /// A map with no value set, which receives each reachable vertex's edge count, the root's being 0.
    /// </param>
    public static void From<TSuccessors, TVertices, TVertex, TChildren, TDistances>(
        TSuccessors successors, TVertices vertices, TVertex root, TDistances distances)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TDistances : struct, IVertexMap<TVertex, int>
        => _ = Reduce.Graph<
            TSuccessors, TVertices, TVertex, TChildren,
            NaturalChildOrder<TVertex, TChildren>, TChildren,
            BreadthFirstReduceOrder<TVertex>,
            VertexMapDistanceAlgebra<TVertex, TDistances>, TDistances>(successors, vertices, root, distances);

    /// <summary>
    /// Fills a caller-supplied map with every vertex's fewest edges from the nearest of several roots, in a
    /// universe-keyed graph.
    /// </summary>
    /// <param name="successors">The graph's adjacency.</param>
    /// <param name="vertices">The graph's vertex universe.</param>
    /// <param name="roots">The vertices at distance 0, each a vertex of the universe.</param>
    /// <param name="distances">
    /// A map with no value set, which receives each reachable vertex's edge count from its nearest root.
    /// </param>
    public static void FromAll<TSuccessors, TVertices, TVertex, TChildren, TDistances>(
        TSuccessors successors, TVertices vertices, IEnumerable<TVertex> roots, TDistances distances)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TDistances : struct, IVertexMap<TVertex, int>
        => _ = Reduce.GraphFromAll<
            TSuccessors, TVertices, TVertex, TChildren,
            NaturalChildOrder<TVertex, TChildren>, TChildren,
            BreadthFirstReduceOrder<TVertex>,
            VertexMapDistanceAlgebra<TVertex, TDistances>, TDistances>(successors, vertices, roots, distances);

    // The search for one node: what is sought, and its depth once the walk has entered it.
    private readonly record struct TargetSearch<TNode>(TNode Target, int? Distance);

    // Records the target's depth when the walk enters it, and is done from then on.
    private readonly struct DistanceToTarget<TNode> : IReduceAlgebra<TNode, TargetSearch<TNode>>
    {
        public static TargetSearch<TNode> Seed => default;

        public static bool StopsEarly => true;

        public static TargetSearch<TNode> Enter(TargetSearch<TNode> state, TNode node, int depth)
        {
            if (EqualityComparer<TNode>.Default.Equals(node, state.Target))
            {
                return state with { Distance = depth };
            }

            return state;
        }

        public static bool IsDone(TargetSearch<TNode> state) => state.Distance is not null;
    }
}
