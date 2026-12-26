using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees;
using DSAExperimentation.Relations.Graphs.Folding;

namespace DSAExperimentation.LeetCode.Solutions.LongestPathWithDifferentAdjacentCharacters;

// The longest path whose topmost node is the given one: the node itself and the two longest arms below it.
internal readonly struct TwoLongestArms : IVertexShare<RootedTreeNode, Arm, int>
{
    public int Of(RootedTreeNode vertex, Arm help, ReadOnlySpan<Arm> childHelps)
    {
        var (longest, second) = (0, 0);

        foreach (var arm in childHelps)
        {
            if (arm.Label == help.Label)
            {
                continue;
            }

            (longest, second) = arm.Length > longest ? (arm.Length, longest) : (longest, Math.Max(second, arm.Length));
        }

        return 1 + longest + second;
    }
}
