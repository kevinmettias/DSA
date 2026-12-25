namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// What a cutting fold computes over a full binary tree. TryCut settles a vertex without descending -
// a segment tree's query settles a node its range covers, or one it misses, from what the node
// stores - and a vertex it does not settle has its two children folded and combined. Enter runs once
// before a vertex's children are folded, which is where a lazy segment tree pushes a pending update
// down to them. Combine may write through what the algebra holds, as an update rewrites the node it
// recombines.
//
// Every leaf must be settled by TryCut: a leaf has no children to combine, so a fold that reaches an
// unsettled one has nothing to return and throws.
//
// Instance members on a struct type argument, like IFoldAlgebra's, so each algebra is its own JIT
// instantiation and every member is a direct, inlinable call.
/// <summary>What a cutting fold over a full binary tree computes at each vertex.</summary>
/// <typeparam name="TVertex">A vertex of the tree.</typeparam>
/// <typeparam name="TResult">A vertex's folded result.</typeparam>
public interface IBinaryCutAlgebra<TVertex, TResult>
{
    /// <summary>Settles a vertex without descending into its children, when it can.</summary>
    /// <param name="vertex">The vertex to settle.</param>
    /// <param name="result">The vertex's result when it is settled; unspecified otherwise.</param>
    /// <returns>True when the vertex is settled, false when its children must be folded.</returns>
    bool TryCut(TVertex vertex, out TResult result);

    /// <summary>Runs once before an unsettled vertex's children are folded.</summary>
    /// <param name="vertex">The vertex about to be descended into.</param>
    void Enter(TVertex vertex);

    /// <summary>Combines an unsettled vertex's two children's results.</summary>
    /// <param name="vertex">The vertex whose children were folded.</param>
    /// <param name="left">The first child's result.</param>
    /// <param name="right">The second child's result.</param>
    /// <returns>The vertex's result.</returns>
    TResult Combine(TVertex vertex, TResult left, TResult right);
}
