namespace DSAExperimentation.Algorithms.Graphs.Matching;

// A path from a free left vertex that takes an edge outside the matching and one inside it by turns, and ends at a free
// right vertex, has one more edge outside than inside: turning every edge of it round matches one vertex more, and a
// matching without such a path is a largest one (Berge, 1957). The searches of Kuhn and of Hopcroft and Karp are this one,
// and differ in which edges it may take and in when it forgets where it has been. The path may be as long as the graph is
// large, so it lies on a stack of its own.
/// <summary>A bipartite matching, and the search for a path along which it can grow.</summary>
/// <param name="adjacency">The right vertices beside each left one.</param>
/// <param name="rightCount">The number of right vertices.</param>
internal sealed class AlternatingPaths(List<int>[] adjacency, int rightCount)
{
    private readonly Stack<int> _path = new();
    private readonly int[] _next = new int[adjacency.Length];
    private readonly int[] _seenIn = new int[rightCount];
    private int _search = 1;

    /// <summary>The right vertex matched with each left one, or -1.</summary>
    public int[] LeftMatch { get; } = AllFree(adjacency.Length);

    /// <summary>The left vertex matched with each right one, or -1.</summary>
    public int[] RightMatch { get; } = AllFree(rightCount);

    /// <summary>Lets the next searches look again at the right vertices the last ones have seen.</summary>
    public void Forget() => _search++;

    /// <summary>Looks for a path that begins at a free left vertex, past no right vertex seen before, and turns it round.</summary>
    /// <param name="start">The free left vertex.</param>
    /// <param name="layers">When given, each step must lead to a left vertex one layer on.</param>
    /// <returns>Whether there was one.</returns>
    public bool TryAugment(int start, int[]? layers = null)
    {
        Enter(start);

        while (_path.TryPeek(out var left))
        {
            if (_next[left] == adjacency[left].Count)
            {
                _path.Pop();
                continue;
            }

            var right = adjacency[left][_next[left]++];
            var owner = RightMatch[right];
            var isPassable = owner < 0 || layers is null || layers[owner] == layers[left] + 1;

            if (_seenIn[right] == _search || !isPassable)
            {
                continue;
            }

            _seenIn[right] = _search;

            if (owner < 0)
            {
                TurnRound();
                return true;
            }

            Enter(owner);
        }

        return false;
    }

    private void Enter(int left)
    {
        _next[left] = 0;
        _path.Push(left);
    }

    // Each left vertex of the path takes the right one it was looking at, which the vertex after it has given up.
    private void TurnRound()
    {
        while (_path.TryPop(out var left))
        {
            var right = adjacency[left][_next[left] - 1];
            LeftMatch[left] = right;
            RightMatch[right] = left;
        }
    }

    private static int[] AllFree(int count)
    {
        var matches = new int[count];
        Array.Fill(matches, -1);
        return matches;
    }
}
