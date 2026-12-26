using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.LeetCode.Solutions.LongestPathWithDifferentAdjacentCharacters;

// The height of a tree in which an edge between equal labels does not count. RootedTreeNode
// carries only a dense id, so the algebra holds the labels and indexes them by that id:
// labels[i] is node i's character, and ParentArrayTree numbers its nodes by the same index.
internal readonly struct LongestArmAlgebra(string labels) : IFoldAlgebra<RootedTreeNode, Arm>
{
    // No node carries this label, so an Empty arm never matches a real one.
    private const char NoLabel = '\0';

    public Arm Empty => new(0, NoLabel);

    public Arm Combine(RootedTreeNode node, ReadOnlySpan<Arm> children)
    {
        var label = labels[node.Id];
        var longest = 0;

        foreach (var child in children)
        {
            if (child.Label != label)
            {
                longest = Math.Max(longest, child.Length);
            }
        }

        return new Arm(1 + longest, label);
    }
}
