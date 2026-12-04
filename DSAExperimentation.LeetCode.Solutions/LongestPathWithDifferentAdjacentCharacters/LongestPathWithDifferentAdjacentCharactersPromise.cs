namespace DSAExperimentation.LeetCode.Solutions.LongestPathWithDifferentAdjacentCharacters;

// LC 2246's promise about its input: parent represents a valid tree over n nodes, and the label
// string has one character per node. The statement states n == parent.length == s.length,
// parent[0] == -1, and 0 <= parent[i] < i for 1 <= i < n. LeetCode's judge never poses another, so
// the strategies lean on it - each walks the parent array from node 0 and reads the label at each
// index.
//
// Both halves are checked. One dataset case breaks the tree half with self-parent entries that
// leave its nodes unreachable, and the recorded answer is what the dataset's own reference
// solution computed for a shape the question does not pose. Most of the dataset's other cases keep
// the tree but carry labels longer than parent, breaking n == s.length; the strategies read only
// the first n letters and answer the recorded output, so they would pass, but the case tests a
// looser input than LeetCode poses (P2.8d). A harness that runs them asks this first.
internal static class LongestPathWithDifferentAdjacentCharactersPromise
{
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
            if (parent[i] < 0 || parent[i] >= i)
            {
                return false;
            }
        }

        return true;
    }
}
