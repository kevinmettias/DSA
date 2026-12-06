using DSAExperimentation.Algorithms.Search.Backtracking;

namespace DSAExperimentation.Tests.Algorithms.Search.Backtracking;

// The review's constraint-satisfaction family, its choose/explore/unchoose engine: on seeded
// assignment problems - up to five positions over up to four values, with a random binary constraint
// between every pair - the engine's enumeration must equal the exhaustive one, its first-solution
// search must answer whether any solution exists, and a solution it reports must satisfy every
// constraint. The exhaustive side assigns every combination directly; the engine's pruning lives only
// in its candidates, so the two share no search.
public sealed partial class BacktrackingDifferentialTests
{
    private const int TrialCount = 100;

    [Fact]
    public void Search_EnumeratesExactlyTheExhaustiveSolutions_AndTrySearchAnswersExistence()
    {
        var random = new Random(102030);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var positions = random.Next(1, 6);
            var domain = random.Next(1, 5);
            var allowed = RandomConstraints(random, positions, domain);
            var expected = BruteSolutions(positions, domain, allowed).Select(Signature).Order().ToList();
            var scenario = new AssignmentScenario(positions, domain, allowed);
            var found = new List<int[]>();

            Backtrack.Search(
                scenario,
                state => state.IsComplete,
                state => state.Candidates(),
                (state, value) => state.Choose(value),
                (state, _) => state.Unchoose(),
                state => found.Add(state.Snapshot()));

            Assert.Equal(expected, found.Select(Signature).Order().ToList());

            var first = FirstSolutionOf(positions, domain, allowed);

            Assert.Equal(expected.Count > 0, first is not null);

            if (first is not null)
            {
                Assert.True(IsSatisfying(positions, domain, allowed, first));
            }
        }
    }

    private static int[]? FirstSolutionOf(int positions, int domain, bool[,,,] allowed)
    {
        var scenario = new AssignmentScenario(positions, domain, allowed);
        int[]? solution = null;

        var stopped = Backtrack.TrySearch(
            scenario,
            new BacktrackingSteps<AssignmentScenario, int>(
                state => state.IsComplete,
                state => state.Candidates(),
                (state, value) => state.Choose(value),
                (state, _) => state.Unchoose(),
                state => { solution = state.Snapshot(); return true; }));

        Assert.Equal(solution is not null, stopped);

        return solution;
    }

    private static bool[,,,] RandomConstraints(Random random, int positions, int domain)
    {
        var allowed = new bool[positions, positions, domain, domain];

        for (var first = 0; first < positions; first++)
        {
            for (var second = first + 1; second < positions; second++)
            {
                FillPairs((random, allowed, domain), first, second);
            }
        }

        return allowed;
    }

    private static void FillPairs((Random Random, bool[,,,] Allowed, int Domain) context, int first, int second)
    {
        for (var left = 0; left < context.Domain; left++)
        {
            for (var right = 0; right < context.Domain; right++)
            {
                context.Allowed[first, second, left, right] = context.Random.Next(2) == 0;
            }
        }
    }

    private static List<int[]> BruteSolutions(int positions, int domain, bool[,,,] allowed)
    {
        var solutions = new List<int[]>();
        var context = (Positions: positions, Domain: domain, Allowed: allowed, Solutions: solutions);
        BruteFrom(context, new int[positions], 0);

        return solutions;
    }

    private static void BruteFrom(
        (int Positions, int Domain, bool[,,,] Allowed, List<int[]> Solutions) context,
        int[] assignment,
        int position)
    {
        if (position == context.Positions)
        {
            if (IsSatisfying(context.Positions, context.Domain, context.Allowed, assignment))
            {
                context.Solutions.Add((int[])assignment.Clone());
            }

            return;
        }

        for (var value = 0; value < context.Domain; value++)
        {
            assignment[position] = value;
            BruteFrom(context, assignment, position + 1);
        }
    }

    private static bool IsSatisfying(int positions, int domain, bool[,,,] allowed, int[] assignment)
    {
        for (var first = 0; first < positions; first++)
        {
            for (var second = first + 1; second < positions; second++)
            {
                if (!allowed[first, second, assignment[first], assignment[second]])
                {
                    return false;
                }
            }
        }

        return true;
    }

    private static string Signature(int[] assignment) => string.Join(",", assignment);

    private sealed class AssignmentScenario(int positions, int domain, bool[,,,] allowed)
    {
        private readonly int _positions = positions;
        private readonly int _domain = domain;
        private readonly bool[,,,] _allowed = allowed;
        private readonly int[] _assignment = new int[positions];

        public bool IsComplete => Depth == _positions;

        private int Depth { get; set; }

        public IEnumerable<int> Candidates()
        {
            // A complete assignment has no position left to choose for; the engine offers a solution
            // state its candidates too, and they must run out.
            if (IsComplete)
            {
                yield break;
            }

            for (var value = 0; value < _domain; value++)
            {
                if (IsAllowedAt(Depth, value))
                {
                    yield return value;
                }
            }
        }

        public void Choose(int value)
        {
            _assignment[Depth] = value;
            Depth++;
        }

        public void Unchoose() => Depth--;

        public int[] Snapshot() => (int[])_assignment.Clone();

        private bool IsAllowedAt(int position, int value)
        {
            for (var earlier = 0; earlier < position; earlier++)
            {
                if (!_allowed[earlier, position, _assignment[earlier], value])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
