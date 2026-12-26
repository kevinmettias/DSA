using DSAExperimentation.Relations.Maps;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Tries;

// HashedChildren and HashedNodeChildren are two types because each has to name the class of its nodes. Both find a child by
// number in this way.
internal static class HashedRanks
{
    // The child that the map lists after rank others.
    public static TNode ChildOfRank<TNode>(this HashMap<char, TNode> children, int rank)
    {
        var index = 0;

        foreach (var (_, child) in children.LiveEntries)
        {
            if (index == rank)
            {
                return child;
            }

            index++;
        }

        throw new ArgumentOutOfRangeException(nameof(rank), rank, "The rank must be below the child count.");
    }
}
