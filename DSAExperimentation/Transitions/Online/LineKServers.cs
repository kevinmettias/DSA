namespace DSAExperimentation.Transitions.Online;

/// <summary>Double coverage and exact work-function k-server on a line.</summary>
public static class LineKServers
{
    // A request beyond both servers is served by the nearer one alone. Between them both set out towards it at the same
    // speed until one arrives.
    /// <summary>Double coverage for two servers on an integer line.</summary>
    /// <param name="initial">The two initial positions, sorted.</param>
    /// <param name="requests">The request positions.</param>
    /// <returns>The total movement cost.</returns>
    public static int DoubleCoverage(int[] initial, IReadOnlyList<int> requests)
    {
        var first = Math.Min(initial[0], initial[1]);
        var second = Math.Max(initial[0], initial[1]);
        var cost = 0;

        foreach (var request in requests)
        {
            if (request <= first)
            {
                cost += first - request;
                first = request;
            }
            else if (request >= second)
            {
                cost += request - second;
                second = request;
            }
            else
            {
                var step = Math.Min(request - first, second - request);
                cost += 2 * step;
                first += step;
                second -= step;
            }
        }

        return cost;
    }

    /// <summary>Exact work-function offline optimum for two servers on a line.</summary>
    /// <param name="initial">The initial positions.</param>
    /// <param name="requests">The request positions.</param>
    /// <returns>The minimum total movement.</returns>
    public static int WorkFunctionOptimal(int[] initial, IReadOnlyList<int> requests)
    {
        var dp = new Dictionary<(int First, int Second), int>
        {
            [(Math.Min(initial[0], initial[1]), Math.Max(initial[0], initial[1]))] = 0,
        };

        foreach (var request in requests)
        {
            var next = new Dictionary<(int First, int Second), int>();

            foreach (var pair in dp)
            {
                var (first, second) = pair.Key;
                Relax(next, (Math.Min(request, second), Math.Max(request, second)), pair.Value + Math.Abs(first - request));
                Relax(next, (Math.Min(first, request), Math.Max(first, request)), pair.Value + Math.Abs(second - request));
            }

            dp = next;
        }

        return dp.Values.Min();
    }

    /// <summary>Two-server work-function online algorithm minimizing work function plus move distance.</summary>
    /// <param name="initial">The initial server positions.</param>
    /// <param name="requests">The online request sequence.</param>
    /// <returns>The total online movement cost.</returns>
    public static int WorkFunctionOnline(int[] initial, IReadOnlyList<int> requests)
    {
        ArgumentNullException.ThrowIfNull(initial);
        ArgumentNullException.ThrowIfNull(requests);
        if (initial.Length != 2)
        {
            throw new ArgumentException("Exactly two initial server positions are required.", nameof(initial));
        }

        var current = (First: Math.Min(initial[0], initial[1]), Second: Math.Max(initial[0], initial[1]));
        var workFunction = new Dictionary<(int First, int Second), int> { [current] = 0 };
        var movement = 0;

        foreach (var request in requests)
        {
            var nextWork = new Dictionary<(int First, int Second), int>();
            foreach (var pair in workFunction)
            {
                var (first, second) = pair.Key;
                Relax(nextWork, (Math.Min(request, second), Math.Max(request, second)),
                    pair.Value + Math.Abs(first - request));
                Relax(nextWork, (Math.Min(first, request), Math.Max(first, request)),
                    pair.Value + Math.Abs(second - request));
            }

            var bestState = current;
            var bestScore = int.MaxValue;
            foreach (var state in nextWork.Keys)
            {
                var distance = MoveDistance(current, state);
                var score = nextWork[state] + distance;
                if (score < bestScore)
                {
                    bestScore = score;
                    bestState = state;
                }
            }

            movement += MoveDistance(current, bestState);
            current = bestState;
            workFunction = nextWork;
        }

        return movement;
    }

    private static int MoveDistance((int First, int Second) from, (int First, int Second) to)
    {
        var direct = Math.Abs(from.First - to.First) + Math.Abs(from.Second - to.Second);
        var swapped = Math.Abs(from.First - to.Second) + Math.Abs(from.Second - to.First);
        return Math.Min(direct, swapped);
    }

    private static void Relax(Dictionary<(int First, int Second), int> next, (int First, int Second) state, int value)
    {
        if (!next.TryGetValue(state, out var current) || value < current)
        {
            next[state] = value;
        }
    }
}
