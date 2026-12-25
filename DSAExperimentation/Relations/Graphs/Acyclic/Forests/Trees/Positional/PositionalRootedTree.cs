using DSAExperimentation.DataStructures.Graphs.Dags.Positional;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Positional;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Positional;

// The fourth step of the chain (Program Y, proof A): a positional forest with exactly one vertex no edge reaches.
// It is built from the forest and adds only that count, asking each vertex for its parent, so single parentage is
// not looked for twice and no edge is read.
//
// What it needs is a parent step (IParentStep) and the number of vertices, which is what a forest guarantees, and
// not this forest class: TreeShapeCheck.RootOfParents takes the contract, so any structure that answers one
// parent or none per vertex can stand in, and a counting one shows the one question per vertex.
//
// One root is all that is left to ask for, and no reachability walk is needed to be sure of it: following parents
// from any vertex cannot repeat one, since the DAG below has no cycle, so it ends at a parentless vertex, and
// when only one vertex is parentless every walk ends there. That is why the existing
// PositionalDagAsRightToLeftBinaryTree calls TreeShapeCheck.RootOfAcyclic rather than RootOf.
// Realization (ARCHITECTURE.md §21.7): validated at construction, over state that cannot change.
/// <summary>A positional forest with one root: a rooted tree over every vertex.</summary>
public sealed class PositionalRootedTree
{
    /// <summary>Gets the forest this tree adds a single root to.</summary>
    public PositionalForest Forest { get; }

    /// <summary>Gets the vertex no edge reaches.</summary>
    public int Root { get; }

    /// <summary>Gets the DAG below the forest, forwarded for the steps above.</summary>
    public PositionalDag Dag => Forest.Dag;

    /// <summary>Checks that exactly one vertex of a forest has no parent, and keeps it as a rooted tree.</summary>
    /// <param name="forest">The forest.</param>
    /// <exception cref="ArgumentNullException">The forest is null.</exception>
    /// <exception cref="ArgumentException">The forest has no root, or more than one.</exception>
    public PositionalRootedTree(PositionalForest forest)
    {
        ArgumentNullException.ThrowIfNull(forest);
        Root = TreeShapeCheck.RootOfParents(forest.VertexCount, forest, nameof(forest));
        Forest = forest;
    }
}
