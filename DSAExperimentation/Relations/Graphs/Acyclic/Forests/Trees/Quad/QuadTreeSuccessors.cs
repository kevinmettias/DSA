using DSAExperimentation.DataStructures;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Quad;

// QuadTreeNode as a tree successor topology (AR2.4): an internal node's successors are its four
// quadrants in reading order - top-left, top-right, bottom-left, bottom-right - and a leaf has none.
// It is how the quad tree reaches the general engines, TreeFold and the reduces, which no topology
// reached before. Stateless, because the nodes carry their own edges.
//
// Realization (ARCHITECTURE.md 21.7): the tree promise is trusted, the caller's precondition as
// BinaryTreeTopology's is - a hand-built QuadTreeNode can share a subtree by reference or point back at
// an ancestor, and nothing here looks. Full-or-none, the shape QuadTreeGrid presumes and the LeetCode
// tier's builders keep, is checked where it is read instead: a node that is not a leaf but lacks a
// quadrant, or a leaf that holds one, is refused with ArgumentException when its successors are asked
// for - an O(1) test per visit that turns QuadTreeGrid's presumption into a refusal. A walk that never
// reaches a malformed node never sees it.
//
// Identity is the record's: two structurally equal subtrees are equal values. A tree-tier walk keeps no
// visited set or memo, so it visits both; a DAG-tier walk keyed on equality would take them for one
// vertex - sound for a pure fold, in effect hash-consing, but paying a structural comparison per
// lookup. The witness leaves QuadTreeNode's equality as it is. A walk that must count every place a
// subtree hangs, shared or not, reads QuadTreeOccurrenceSuccessors, whose vertices are identified by path.
/// <summary>A quad tree as a tree successor topology: each internal node's four quadrants, and a leaf's none.</summary>
[Represents(typeof(QuadTreeNode), "full-or-none 4-ary tree")]
public readonly struct QuadTreeSuccessors : ITreeSuccessors<QuadTreeNode, QuadTreeChildren>
{
    private const string FullOrNoneMessage =
        "A quad tree node holds all four quadrants or none: an internal node needs every quadrant, and a leaf holds none.";

    /// <inheritdoc/>
    /// <exception cref="ArgumentException">
    /// The node breaks full-or-none: it is not a leaf and lacks a quadrant, or it is a leaf and holds one.
    /// </exception>
    public QuadTreeChildren Successors(QuadTreeNode vertex)
    {
        var held = Held(vertex.TopLeft) + Held(vertex.TopRight) + Held(vertex.BottomLeft) + Held(vertex.BottomRight);

        if (held != (vertex.IsLeaf ? 0 : QuadTreeChildren.QuadrantCount))
        {
            throw new ArgumentException(FullOrNoneMessage, nameof(vertex));
        }

        return new QuadTreeChildren(vertex.IsLeaf ? null : vertex);
    }

    private static int Held(QuadTreeNode? quadrant) => quadrant is null ? 0 : 1;
}
