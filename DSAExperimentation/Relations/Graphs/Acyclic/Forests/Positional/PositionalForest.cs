using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Positional;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Positional;

// The third step of the chain from a directed graph to a right-to-left binary tree (Program Y, proof A):
// PositionalGraph is any graph, PositionalDag adds that it has no cycle, and this adds that no vertex is the
// child of two edges. It is built from the DAG and checks nothing the DAG proved: a forest cannot be made from a
// graph with a cycle at all, because the DAG is its only input and the DAG refused one when it was made.
//
// Finding the parent of every vertex is the check, so the forest keeps the parents rather than leaving the next
// step to find them again. What it then is, is a parent step: IParentStep is the contract for exactly this, one
// parent or none for each vertex of an acyclic relation, and answering it is how the forest hands the next step
// what it guarantees rather than what class it is. PositionalRootedTree asks that question once per vertex and
// reads no edge.
//
// With single parentage the graph's shared descendants are gone, which is what separates a forest from a DAG, and
// what lets a walk from a root meet no vertex twice. What is still missing from a tree is a single root.
// Realization (ARCHITECTURE.md §21.7): validated at construction, and it lasts because the DAG's graph exposes no
// mutation.
/// <summary>A positional DAG in which every vertex has at most one parent: a forest of rooted trees.</summary>
public sealed class PositionalForest : IParentStep<int>
{
    private readonly int[] _parentOf;

    /// <summary>Gets the DAG this forest adds single parentage to.</summary>
    public PositionalDag Dag { get; }

    /// <summary>Gets the number of vertices, read from the DAG's graph.</summary>
    public int VertexCount => Dag.Graph.VertexCount;

    /// <summary>Checks that no vertex of a DAG is reached by two edges, and keeps it as a forest.</summary>
    /// <param name="dag">The DAG.</param>
    /// <exception cref="ArgumentNullException">The DAG is null.</exception>
    /// <exception cref="ArgumentException">A vertex is the child of two edges.</exception>
    public PositionalForest(PositionalDag dag)
    {
        ArgumentNullException.ThrowIfNull(dag);
        _parentOf = TreeShapeCheck.ParentsOf(dag.Graph.VertexCount, PositionalEdges.Of(dag.Graph), nameof(dag));
        Dag = dag;
    }

    /// <summary>Gets the parent of a vertex, or -1 where no edge reaches it.</summary>
    /// <param name="vertex">The vertex.</param>
    /// <returns>Its parent, or -1 when it is a root of the forest.</returns>
    public int ParentOf(int vertex) => _parentOf[vertex];

    /// <inheritdoc/>
    public bool TryNext(int vertex, out int next)
    {
        next = ParentOf(vertex);

        return next >= 0;
    }
}
