namespace DSAExperimentation.LeetCode.Solutions.CountWaysToBuildRoomsInAnAntColony;

// LC 1916's promise about its input: prevRoom describes a tree rooted at room 0. The statement
// states prevRoom.length == n, prevRoom[0] == -1, 0 <= prevRoom[i] < n for 1 <= i < n, and that
// every room is reachable from room 0; it puts no order between a room's id and its previous
// room's, so a room may name a larger id. LeetCode's judge never poses another, so the strategies
// lean on it - each builds the tree from the array and every room is reachable by construction.
//
// Several dataset cases break it: the dataset's generated inputs include self-parent entries
// (prevRoom[i] == i) that leave their rooms unreachable from 0, and the recorded answers are what
// the dataset's own reference solution computed for a shape the question does not pose. A harness
// that runs them asks this first.
internal static class CountWaysToBuildRoomsInAnAntColonyPromise
{
    private const byte Unvisited = 0;

    private const byte OnTheWalk = 1;

    private const byte ReachesRoot = 2;

    public static bool IsKeptBy(int[] prevRoom)
    {
        if (prevRoom.Length == 0 || prevRoom[0] != -1)
        {
            return false;
        }

        for (var i = 1; i < prevRoom.Length; i++)
        {
            if (prevRoom[i] < 0 || prevRoom[i] >= prevRoom.Length)
            {
                return false;
            }
        }

        return IsTreeRootedAtZero(prevRoom);
    }

    // With room 0 the only root and every other entry in range, each room's previous links either
    // reach room 0 or close a cycle. Each room is walked once and then remembered as reaching the
    // root, so the pass is linear; a room met again while still on the current walk closes a cycle.
    private static bool IsTreeRootedAtZero(int[] prevRoom)
    {
        var state = new byte[prevRoom.Length];

        for (var i = 1; i < prevRoom.Length; i++)
        {
            if (state[i] == ReachesRoot)
            {
                continue;
            }

            var current = i;

            while (current != 0 && state[current] == Unvisited)
            {
                state[current] = OnTheWalk;
                current = prevRoom[current];
            }

            if (current != 0 && state[current] == OnTheWalk)
            {
                return false;
            }

            current = i;

            while (current != 0 && state[current] == OnTheWalk)
            {
                state[current] = ReachesRoot;
                current = prevRoom[current];
            }
        }

        return true;
    }
}
