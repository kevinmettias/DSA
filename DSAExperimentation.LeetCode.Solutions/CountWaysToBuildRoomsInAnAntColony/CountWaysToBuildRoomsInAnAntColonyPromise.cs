namespace DSAExperimentation.LeetCode.Solutions.CountWaysToBuildRoomsInAnAntColony;

// LC 1916's promise about its input: prevRoom describes a tree rooted at room 0. The statement
// states prevRoom.length == n, prevRoom[0] == -1, and 0 <= prevRoom[i] < i for 1 <= i < n, which
// is exactly the rooted-tree shape. LeetCode's judge never poses another, so the strategies lean
// on it - each walks the tree from room 0 and every room is reachable by construction.
//
// Several dataset cases break it: the dataset's generated inputs include self-parent entries
// (prevRoom[i] == i) that leave their rooms unreachable from 0, and the recorded answers are what
// the dataset's own reference solution computed for a shape the question does not pose. A harness
// that runs them asks this first.
internal static class CountWaysToBuildRoomsInAnAntColonyPromise
{
    public static bool IsKeptBy(int[] prevRoom)
    {
        if (prevRoom.Length == 0 || prevRoom[0] != -1)
        {
            return false;
        }

        for (var i = 1; i < prevRoom.Length; i++)
        {
            if (prevRoom[i] < 0 || prevRoom[i] >= i)
            {
                return false;
            }
        }

        return true;
    }
}
