using DSAExperimentation.DataStructures.Graphs.Contracts.Ordering;
using DSAExperimentation.DataStructures.Graphs.Contracts.Properties;
using DSAExperimentation.DataStructures.Graphs.Contracts.Topologies;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Algorithms.Graphs.Walking;

namespace DSAExperimentation.Algorithms.Graphs.Reducing;

// One entry point per topology tier, and the gate DepthFirstTraversal/
// BreadthFirstTraversal ride too, since each is a reduce whose state is its hook:
// which guard gets wired in is chosen by the compiler, not exposed as a
// caller-visible parameter, so an unguarded reduce over a topology that doesn't
// prove unique ancestry is unrepresentable. Tree
// only compiles against ITreeTopology and always uses UnguardedVisit; Graph is the
// only path into a cyclic/shared topology, and it always pays for a visited set
// (SetVisitGuard over a HashVertexSet, or a DenseVertexSet over a dense universe).
//
// The engines beneath these entry points take ISuccessors, an adjacency value over a
// notnull vertex. Each static-witness entry point keeps its signature and hands the
// matching Static...Successors adapter's default value down; the value-vertex overloads
// at the end of each tier hand over the topology value the caller built. Both reach the
// same order strategy and the same walk - there is one body per operation.
//
// Traversal order is the orthogonal axis, injected as a TOrderStrategy (see
// IReduceOrderStrategy) exactly the way TreeFold injects TStrategy - no default
// here (unlike TreeFold.Fold's recursive default), since order can change a
// reduce's result and callers must choose deliberately.
/// <summary>Threads one state through every node of a tree or graph walk, in a caller-chosen order.</summary>
public static partial class Reduce
{
    /// <summary>Reduces a tree in the given child order, from the algebra's seed.</summary>
    /// <param name="root">The tree's root, or null for an empty tree.</param>
    /// <returns>The state after every node has been visited; <c>TAlgebra.Seed</c> when root is null.</returns>
    public static TState Tree<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState>(
        TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        => Tree<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState>(root, TAlgebra.Seed);

    // In the topology's own child order.
    /// <summary>Reduces a tree in the topology's own child order, from the algebra's seed.</summary>
    /// <param name="root">The tree's root, or null for an empty tree.</param>
    /// <returns>The state after every node has been visited; <c>TAlgebra.Seed</c> when root is null.</returns>
    public static TState Tree<TNode, TTopology, TChildren, TOrderStrategy, TAlgebra, TState>(
        TNode? root)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        => Tree<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            TOrderStrategy, TAlgebra, TState>(
            root);

    // An explicit starting state, for a reduce whose seed belongs to the call rather than to the
    // algebra alone - a traversal threading its own hook value through the walk is one. An empty
    // walk answers with that seed, not TAlgebra.Seed: the caller's starting state is what nothing
    // was folded into.
    /// <summary>Reduces a tree in the given child order, from a caller-supplied state.</summary>
    /// <param name="root">The tree's root, or null for an empty tree.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after every node has been visited; <paramref name="seed"/> when root is null.</returns>
    public static TState Tree<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState>(
        TNode? root, TState seed)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        => root is null
            ? seed
            : TOrderStrategy.Evaluate<
                StaticTreeSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren,
                UnguardedVisit<TNode>, TAlgebra, TState>(
                root, seed, default, default);

    // In the topology's own child order.
    /// <summary>Reduces a tree in the topology's own child order, from a caller-supplied state.</summary>
    /// <param name="root">The tree's root, or null for an empty tree.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after every node has been visited; <paramref name="seed"/> when root is null.</returns>
    public static TState Tree<TNode, TTopology, TChildren, TOrderStrategy, TAlgebra, TState>(
        TNode? root, TState seed)
        where TNode : class
        where TTopology : struct, ITreeTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        => Tree<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            TOrderStrategy, TAlgebra, TState>(
            root, seed);

    /// <summary>Reduces a tree held as a topology value, in the given child order, from a caller-supplied state.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after every vertex has been visited.</returns>
    public static TState Tree<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState>(
        TSuccessors successors, TVertex root, TState seed)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => TOrderStrategy.Evaluate<
            TSuccessors, TChildren, TOrder, TOrderedChildren, UnguardedVisit<TVertex>, TAlgebra, TState>(
            root, seed, successors, default);

    // In the topology's own child order.
    /// <summary>Reduces a tree held as a topology value, in the topology's own child order, from a caller-supplied state.</summary>
    /// <param name="successors">The tree's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The root vertex, which is always visited.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after every vertex has been visited.</returns>
    public static TState Tree<TSuccessors, TVertex, TChildren, TOrderStrategy, TAlgebra, TState>(
        TSuccessors successors, TVertex root, TState seed)
        where TSuccessors : struct, ITreeSuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => Tree<
            TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TOrderStrategy, TAlgebra, TState>(successors, root, seed);

    /// <summary>Reduces each node a root reaches, in the given child order, from the algebra's seed.</summary>
    /// <param name="root">The node to start from, or null for an empty walk.</param>
    /// <returns>
    /// The state after each node the root reaches has been visited once; <c>TAlgebra.Seed</c> when root is
    /// null.
    /// </returns>
    public static TState Graph<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState>(
        TNode? root)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        => Graph<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState, HashVertexSet<TNode>>(
            root, TAlgebra.Seed, new HashVertexSet<TNode>());

    // In the topology's own child order.
    /// <summary>
    /// Reduces each node a root reaches, in the topology's own child order, from the algebra's seed.
    /// </summary>
    /// <param name="root">The node to start from, or null for an empty walk.</param>
    /// <returns>
    /// The state after each node the root reaches has been visited once; <c>TAlgebra.Seed</c> when root is
    /// null.
    /// </returns>
    public static TState Graph<TNode, TTopology, TChildren, TOrderStrategy, TAlgebra, TState>(
        TNode? root)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        => Graph<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            TOrderStrategy, TAlgebra, TState>(
            root);

    // The multi-root overload: visited is supplied by the caller instead of
    // constructed fresh, so it can be carried across several separate top-level
    // calls - what a whole-graph algorithm (counting connected components) needs,
    // and the single-root overload above structurally
    // cannot express, since that one owns its guard's backing set for the
    // duration of exactly one call. A root already present in visited is treated
    // as nothing to do (the seed, no walk) - the caller's job is deciding
    // whether that's expected (see ConnectedComponents, which checks first and
    // skips instead of calling this at all) or not.
    //
    // Several roots in one reduce, each entered at depth 0 unless an earlier one reached it first.
    // Breadth-first walks them as one frontier, which is the multi-source search: a node's depth is
    // its edge count from the nearest root. Depth-first walks them in turn. Graph tier only, since
    // two roots can reach the same node in any topology.
    /// <summary>Reduces every node the roots reach, in the given child order, walking from all of them at once.</summary>
    /// <param name="roots">The nodes to start from, each at depth 0; a repeated or already-reached root starts nothing.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after each reached node has been visited once; <paramref name="seed"/> when there are no roots.</returns>
    public static TState GraphFromAll<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState>(
        IEnumerable<TNode> roots, TState seed)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        => TOrderStrategy.EvaluateFrom<
            StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren,
            SetVisitGuard<TNode, HashVertexSet<TNode>>, TAlgebra, TState>(
            roots, seed, default, new SetVisitGuard<TNode, HashVertexSet<TNode>>(new HashVertexSet<TNode>([])));

    // In the topology's own child order.
    /// <summary>Reduces every node the roots reach, in the topology's own child order, walking from all of them at once.</summary>
    /// <param name="roots">The nodes to start from, each at depth 0; a repeated or already-reached root starts nothing.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after each reached node has been visited once; <paramref name="seed"/> when there are no roots.</returns>
    public static TState GraphFromAll<TNode, TTopology, TChildren, TOrderStrategy, TAlgebra, TState>(
        IEnumerable<TNode> roots, TState seed)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        => GraphFromAll<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            TOrderStrategy, TAlgebra, TState>(roots, seed);

    /// <summary>Reduces every vertex the roots reach, in the given child order, walking from all of them at once.</summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="roots">The vertices to start from, each at depth 0; a repeated or already-reached root starts nothing.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after each reached vertex has been visited once; <paramref name="seed"/> when there are no roots.</returns>
    public static TState GraphFromAll<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState>(
        TSuccessors successors, IEnumerable<TVertex> roots, TState seed)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => TOrderStrategy.EvaluateFrom<
            TSuccessors, TChildren, TOrder, TOrderedChildren, SetVisitGuard<TVertex, HashVertexSet<TVertex>>, TAlgebra, TState>(
            roots, seed, successors, new SetVisitGuard<TVertex, HashVertexSet<TVertex>>(new HashVertexSet<TVertex>([])));

    // In the topology's own child order.
    /// <summary>Reduces every vertex the roots reach, in the topology's own child order, walking from all of them at once.</summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="roots">The vertices to start from, each at depth 0; a repeated or already-reached root starts nothing.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after each reached vertex has been visited once; <paramref name="seed"/> when there are no roots.</returns>
    public static TState GraphFromAll<TSuccessors, TVertex, TChildren, TOrderStrategy, TAlgebra, TState>(
        TSuccessors successors, IEnumerable<TVertex> roots, TState seed)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => GraphFromAll<
            TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TOrderStrategy, TAlgebra, TState>(successors, roots, seed);

    // visited always comes last and never without a seed. A (root, visited) overload
    // beside a (root, seed) one would let C#'s tie-break bind a set-typed seed as the
    // visited set - silently, not as an ambiguity error - so neither shape exists.
    //
    // The visited set is a vertex property map (TVisited): a HashVertexSet over the
    // caller's HashSet for any vertex type, or a DenseVertexSet over a dense universe,
    // so a caller sharing one set across several walks chooses its storage too.
    /// <summary>
    /// Reduces each node a root reaches, in the given child order, sharing a visited set across calls.
    /// </summary>
    /// <param name="root">The node to start from, or null for an empty walk.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <param name="visited">
    /// Nodes walked by earlier calls, which this walk will not enter again; it adds each node it visits. Any vertex
    /// set: hashed, or dense over a universe.
    /// </param>
    /// <returns>
    /// The state after each newly reached node has been visited once; <paramref name="seed"/> when root is
    /// null or already in <paramref name="visited"/>.
    /// </returns>
    public static TState Graph<TNode, TTopology, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState, TVisited>(
        TNode? root, TState seed, TVisited visited)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrder : struct, IChildOrder<TNode, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        where TVisited : struct, IVertexSet<TNode>
        => root is null || !visited.Add(root)
            ? seed
            : TOrderStrategy.Evaluate<
                StaticGraphSuccessors<TTopology, TNode, TChildren>, TChildren, TOrder, TOrderedChildren,
                SetVisitGuard<TNode, TVisited>, TAlgebra, TState>(
                root, seed, default, new SetVisitGuard<TNode, TVisited>(visited));

    // In the topology's own child order.
    /// <summary>
    /// Reduces each node a root reaches, in the topology's own child order, sharing a visited set across calls.
    /// </summary>
    /// <param name="root">The node to start from, or null for an empty walk.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <param name="visited">
    /// Nodes walked by earlier calls, which this walk will not enter again; it adds each node it visits. Any vertex
    /// set: hashed, or dense over a universe.
    /// </param>
    /// <returns>
    /// The state after each newly reached node has been visited once; <paramref name="seed"/> when root is
    /// null or already in <paramref name="visited"/>.
    /// </returns>
    public static TState Graph<TNode, TTopology, TChildren, TOrderStrategy, TAlgebra, TState, TVisited>(
        TNode? root, TState seed, TVisited visited)
        where TNode : class
        where TTopology : struct, IGraphTopology<TNode, TChildren>
        where TChildren : struct, IChildren<TNode>
        where TOrderStrategy : struct, IReduceOrderStrategy<TNode>
        where TAlgebra : struct, IReduceAlgebra<TNode, TState>
        where TVisited : struct, IVertexSet<TNode>
        => Graph<
            TNode, TTopology, TChildren, NaturalChildOrder<TNode, TChildren>, TChildren,
            TOrderStrategy, TAlgebra, TState, TVisited>(
            root, seed, visited);

    /// <summary>
    /// Reduces each vertex a root reaches, in the given child order, sharing a visited set across calls.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to start from, which is always visited unless already in <paramref name="visited"/>.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <param name="visited">
    /// Vertices walked by earlier calls, which this walk will not enter again; it adds each vertex it visits. Any
    /// vertex set: hashed, or dense over a universe.
    /// </param>
    /// <returns>The state after each newly reached vertex has been visited once.</returns>
    public static TState Graph<TSuccessors, TVertex, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState, TVisited>(
        TSuccessors successors, TVertex root, TState seed, TVisited visited)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        where TVisited : struct, IVertexSet<TVertex>
        => !visited.Add(root)
            ? seed
            : TOrderStrategy.Evaluate<
                TSuccessors, TChildren, TOrder, TOrderedChildren, SetVisitGuard<TVertex, TVisited>, TAlgebra, TState>(
                root, seed, successors, new SetVisitGuard<TVertex, TVisited>(visited));

    // In the topology's own child order.
    /// <summary>
    /// Reduces each vertex a root reaches, in the topology's own child order, sharing a visited set across calls.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="root">The vertex to start from, which is always visited unless already in <paramref name="visited"/>.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <param name="visited">
    /// Vertices walked by earlier calls, which this walk will not enter again; it adds each vertex it visits. Any
    /// vertex set: hashed, or dense over a universe.
    /// </param>
    /// <returns>The state after each newly reached vertex has been visited once.</returns>
    public static TState Graph<TSuccessors, TVertex, TChildren, TOrderStrategy, TAlgebra, TState, TVisited>(
        TSuccessors successors, TVertex root, TState seed, TVisited visited)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        where TVisited : struct, IVertexSet<TVertex>
        => Graph<
            TSuccessors, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TOrderStrategy, TAlgebra, TState, TVisited>(successors, root, seed, visited);

    /// <summary>
    /// Reduces each vertex a root reaches, in the given child order, knowing every vertex's own index.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The graph's vertex universe, whose index is each vertex's own identity.</param>
    /// <param name="root">The vertex to start from, which must be a vertex of the universe.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after each reached vertex has been visited once.</returns>
    public static TState Graph<TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState>(
        TSuccessors successors, TVertices vertices, TVertex root, TState seed)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => GraphFromRoot<
            TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState>(
            successors, vertices, root, seed);

    // The root is marked before the walk, as the list form's own entry point marks it in its
    // visited set: Evaluate enters its root unconditionally, and only the entry point decides
    // whether the root is reached at all.
    private static TState GraphFromRoot<TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState>(
        TSuccessors successors, TVertices vertices, TVertex root, TState seed)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
    {
        var guard = new SetVisitGuard<TVertex, DenseVertexSet<TVertex, TVertices>>(new DenseVertexSet<TVertex, TVertices>(vertices));
        guard.ShouldVisit(root);

        return TOrderStrategy.Evaluate<
            TSuccessors, TChildren, TOrder, TOrderedChildren, SetVisitGuard<TVertex, DenseVertexSet<TVertex, TVertices>>, TAlgebra, TState>(
            root, seed, successors, guard);
    }

    // In the topology's own child order.
    /// <summary>
    /// Reduces each vertex a root reaches, in the topology's own child order, knowing every vertex's own index.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The graph's vertex universe, whose index is each vertex's own identity.</param>
    /// <param name="root">The vertex to start from, which must be a vertex of the universe.</param>
    /// <returns>The state after each reached vertex has been visited once.</returns>
    public static TState Graph<TSuccessors, TVertices, TVertex, TChildren, TOrderStrategy, TAlgebra, TState>(
        TSuccessors successors, TVertices vertices, TVertex root)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => Graph<
            TSuccessors, TVertices, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TOrderStrategy, TAlgebra, TState>(successors, vertices, root, TAlgebra.Seed);

    /// <summary>
    /// Reduces every vertex the roots reach, in the given child order, walking from all of them at once.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The graph's vertex universe, whose index is each vertex's own identity.</param>
    /// <param name="roots">The vertices to start from, each at depth 0 and each a vertex of the universe.</param>
    /// <param name="seed">The state the walk starts from.</param>
    /// <returns>The state after each reached vertex has been visited once; <paramref name="seed"/> when there are no roots.</returns>
    public static TState GraphFromAll<TSuccessors, TVertices, TVertex, TChildren, TOrder, TOrderedChildren, TOrderStrategy, TAlgebra, TState>(
        TSuccessors successors, TVertices vertices, IEnumerable<TVertex> roots, TState seed)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrder : struct, IChildOrder<TVertex, TChildren, TOrderedChildren>
        where TOrderedChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => TOrderStrategy.EvaluateFrom<
            TSuccessors, TChildren, TOrder, TOrderedChildren, SetVisitGuard<TVertex, DenseVertexSet<TVertex, TVertices>>, TAlgebra, TState>(
            roots, seed, successors, new SetVisitGuard<TVertex, DenseVertexSet<TVertex, TVertices>>(new DenseVertexSet<TVertex, TVertices>(vertices)));

    // In the topology's own child order.
    /// <summary>
    /// Reduces every vertex the roots reach, in the topology's own child order, walking from all of them at once.
    /// </summary>
    /// <param name="successors">The graph's adjacency, as a value carrying whatever context it needs.</param>
    /// <param name="vertices">The graph's vertex universe, whose index is each vertex's own identity.</param>
    /// <param name="roots">The vertices to start from, each at depth 0 and each a vertex of the universe.</param>
    /// <returns>The state after each reached vertex has been visited once; the algebra's seed when there are no roots.</returns>
    public static TState GraphFromAll<TSuccessors, TVertices, TVertex, TChildren, TOrderStrategy, TAlgebra, TState>(
        TSuccessors successors, TVertices vertices, IEnumerable<TVertex> roots)
        where TSuccessors : struct, ISuccessors<TVertex, TChildren>
        where TVertices : struct, IDenseVertices<TVertex>
        where TVertex : notnull
        where TChildren : struct, IChildren<TVertex>
        where TOrderStrategy : struct, IReduceOrderStrategy<TVertex>
        where TAlgebra : struct, IReduceAlgebra<TVertex, TState>
        => GraphFromAll<
            TSuccessors, TVertices, TVertex, TChildren, NaturalChildOrder<TVertex, TChildren>, TChildren,
            TOrderStrategy, TAlgebra, TState>(successors, vertices, roots, TAlgebra.Seed);
}
