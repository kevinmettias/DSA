namespace DSAExperimentation.LeetCode.Solutions.LongestPathWithDifferentAdjacentCharacters;

// LC 2246's promise about its input: parent represents a valid tree rooted at node 0, and the label
// string has one character per node. The statement states n == parent.length == s.length,
// parent[0] == -1, 0 <= parent[i] <= n - 1 for every i >= 1, and that parent represents a valid
// tree; it puts no order between a node's id and its parent's, so a child's id may be larger than
// its parent's. LeetCode's judge never poses another, so the strategies lean on it - each builds
// the tree from the array and reads the label at each index.
//
// Both halves are checked: the length equality, and the tree law (one root at 0, every parent id in
// range, every node's parent links reaching 0). One dataset case breaks the tree half with
// self-parent entries that leave its nodes unreachable, and the recorded answer is what the
// dataset's own reference solution computed for a shape the question does not pose. Most of the
// dataset's other cases keep the tree but carry labels longer than parent, breaking n == s.length;
// the strategies read only the first n letters and answer the recorded output, so they would pass,
// but the case tests a looser input than LeetCode poses (P2.8d). A harness that runs them asks this
// first.
internal static class LongestPathWithDifferentAdjacentCharactersPromise
{
    private const byte Unvisited = 0;

    private const byte OnTheWalk = 1;

    private const byte ReachesRoot = 2;

    public static bool IsKeptBy(int[] parent, string labels)
    {
        if (parent.Length == 0 || parent[0] != -1)
        {
            return false;
        }

        if (parent.Length != labels.Length)
        {
            return false;
        }

        for (var i = 1; i < parent.Length; i++)
        {
            if (parent[i] < 0 || parent[i] >= parent.Length)
            {
                return false;
            }
        }

        return IsTreeRootedAtZero(parent);
    }

    // With node 0 the only root and every other entry in range, each node's parent links either
    // reach node 0 or close a cycle. Each node is walked once and then remembered as reaching the
    // root, so the pass is linear; a node met again while still on the current walk closes a cycle.
    private static bool IsTreeRootedAtZero(int[] parent)
    {
        var state = new byte[parent.Length];

        for (var i = 1; i < parent.Length; i++)
        {
            if (state[i] == ReachesRoot)
            {
                continue;
            }

            var current = i;

            while (current != 0 && state[current] == Unvisited)
            {
                state[current] = OnTheWalk;
                current = parent[current];
            }

            if (current != 0 && state[current] == OnTheWalk)
            {
                return false;
            }

            current = i;

            while (current != 0 && state[current] == OnTheWalk)
            {
                state[current] = ReachesRoot;
                current = parent[current];
            }
        }

        return true;
    }
}
