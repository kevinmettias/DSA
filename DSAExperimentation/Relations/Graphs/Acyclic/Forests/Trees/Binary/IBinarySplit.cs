namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

// A full binary tree's successor question: every vertex has two children or none, so the answer is
// a pair or nothing and needs no view to iterate. ITreeSuccessors asks the same question of any tree
// and answers it with an IChildren view a walk loops over; a structure whose every split is in two -
// a segment tree's arena, halving its range at the midpoint - is walked with two straight-line calls
// instead, which is what lets a fold over it stay as cheap as the structure's own recursion.
//
// The two children come back in order, left before right, and a fold that combines them relies on
// it: a segment tree's monoid need not commute. Unique ancestry is the law, as at the tree tier.
/// <summary>Says, for any vertex of a full binary tree, its two children, or that it has none.</summary>
/// <typeparam name="TVertex">A vertex of the tree.</typeparam>
public interface IBinarySplit<TVertex>
    where TVertex : notnull
{
    /// <summary>Finds a vertex's two children.</summary>
    /// <param name="vertex">A vertex of the tree.</param>
    /// <param name="left">The first child when the vertex has children; unspecified for a leaf.</param>
    /// <param name="right">The second child when the vertex has children; unspecified for a leaf.</param>
    /// <returns>True when the vertex has two children, false when it is a leaf.</returns>
    bool TrySplit(TVertex vertex, out TVertex left, out TVertex right);
}
