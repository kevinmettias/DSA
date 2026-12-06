using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Heaps;
using DSAExperimentation.DataStructures.Graphs.ShortestPaths;

namespace DSAExperimentation.Algorithms.Graphs.ShortestPaths;

// The pair of state axes the two shortest-path searches compose (ARCHITECTURE §13.1): a caller's
// priority queue and the map the search fills with each vertex's predecessor. A named type rather
// than two parameters, so the combined overloads stay within the repository's parameter limit and a
// call site reads one search setting instead of two adjacent arguments.
//
// A class, not a struct: both members are references, and a copy of a struct would share them
// silently. It carries no invariants of its own; the searches refuse a frontier that already holds
// candidates and a null map where they take this type.
/// <summary>A search's frontier store together with the predecessor map it fills.</summary>
/// <typeparam name="TVertex">The vertex type, which is also the predecessor map's key.</typeparam>
/// <typeparam name="TWeight">The priority type the frontier orders.</typeparam>
/// <typeparam name="TFrontier">The priority-queue witness the search draws candidates from.</typeparam>
/// <param name="Frontier">An empty priority queue, filled and drained by the search.</param>
/// <param name="Predecessors">
/// The map the search fills with each relaxed vertex's predecessor; written, not cleared.
/// </param>
public sealed record FrontierAndPredecessors<TVertex, TWeight, TFrontier>(
    TFrontier Frontier,
    Dictionary<TVertex, TVertex> Predecessors)
    where TVertex : notnull
    where TWeight : IComparable<TWeight>
    where TFrontier : class, IPriorityQueue<(TVertex Node, TWeight Priority), ByPriorityOrder<TVertex, TWeight>>;
