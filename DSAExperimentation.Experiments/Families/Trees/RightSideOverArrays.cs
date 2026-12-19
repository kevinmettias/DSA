namespace DSAExperimentation.Experiments.Families.Trees;

// The problem-minimal right side view (program S, rung 7): written straight against two child arrays, with no
// contract and no children view - what an interview answer writes. It runs the same level walk as
// RightToLeftBinaryTreeViews.RightSide, so what differs from the arms is the machinery around the walk, not the
// walk.
internal static class RightSideOverArrays
{
    // The first vertex of each level, each level's children listed right child first.
    public static List<int> Of(int[] left, int[] right, int root)
    {
        var side = new List<int>();
        var level = new List<int> { root };

        while (level.Count > 0)
        {
            side.Add(level[0]);
            level = NextLevel(left, right, level);
        }

        return side;
    }

    private static List<int> NextLevel(int[] left, int[] right, List<int> level)
    {
        var next = new List<int>();

        foreach (var vertex in level)
        {
            if (right[vertex] >= 0)
            {
                next.Add(right[vertex]);
            }

            if (left[vertex] >= 0)
            {
                next.Add(left[vertex]);
            }
        }

        return next;
    }
}
