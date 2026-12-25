using DSAExperimentation.Recursion.Backtracking;
using DSAExperimentation.Relations.Constraints.ExactCovers;
using DSAExperimentation.Tests.Relations.Constraints.ExactCovers.Fixtures;

namespace DSAExperimentation.Tests.Recursion.Backtracking;

// Exact cover by the general backtracking search against Algorithm X: they take the same column and the same rows in
// the same order, so they must report the same covers, row for row, and stop at the same one.
public sealed partial class CoverBacktrackingTests
{
    private const int Seed = 2000;
    private const int ProblemCount = 150;

    [Fact]
    public void TrySearch_RandomProblems_ReportsAlgorithmXsCoversInItsOrder()
    {
        var random = new Random(Seed);

        for (var trial = 0; trial < ProblemCount; trial++)
        {
            var problem = RandomProblem(random);
            int[] chosen = trial % 3 == 0 ? [random.Next(problem.RowCount)] : [];

            foreach (var most in new[] { 1, 2, int.MaxValue })
            {
                var expected = new Covers(most);
                var actual = new Covers(most);

                Assert.Equal(
                    AlgorithmX.TrySearch(problem, chosen, ref expected),
                    CoverBacktracking.TrySearch(problem, chosen, ref actual));
                Assert.Equal(expected.Found, actual.Found);
            }
        }
    }

    [Fact]
    public void TrySearch_KnuthsMatrix_FindsItsOneCover()
    {
        var covers = new Covers(int.MaxValue);

        Assert.False(CoverBacktracking.TrySearch(CoverMatrices.Knuth, [], ref covers));
        Assert.Equal(CoverMatrices.KnuthCover.Order(), Assert.Single(covers.Found).Split(' ').Select(int.Parse).Order());
    }

    [Fact]
    public void TrySearch_ChosenRowsThatClash_ReportsNothing()
    {
        var covers = new Covers(1);

        Assert.False(CoverBacktracking.TrySearch(CoverMatrices.Clashing, [0, 1], ref covers));
        Assert.Empty(covers.Found);
    }

    // A visitor may keep what it learns in its own fields, so the caller has to get back the one that was used.
    [Fact]
    public void TrySearch_AVisitorThatCountsInAField_IsHandedBack()
    {
        var count = new Count();

        CoverBacktracking.TrySearch(CoverMatrices.Knuth, [], ref count);

        Assert.Equal(1, count.Seen);
    }

    private static MatrixProblem RandomProblem(Random random)
    {
        var (primary, secondary) = (random.Next(1, 7), random.Next(3));

        return new(primary, secondary, [
            .. Enumerable.Range(0, random.Next(1, 10)).Select(_ =>
                Enumerable.Range(0, primary + secondary).Where(_ => random.Next(3) == 0).ToArray()),
        ]);
    }

    private struct Count : ICoverVisitor
    {
        public int Seen { get; private set; }

        public bool ShouldStopAfter(ReadOnlySpan<int> cover)
        {
            Seen++;

            return false;
        }
    }

    // The covers found, each as its rows in the order they were chosen, stopping after so many.
    private readonly struct Covers(int most) : ICoverVisitor
    {
        public List<string> Found { get; } = [];

        public bool ShouldStopAfter(ReadOnlySpan<int> cover)
        {
            Found.Add(string.Join(' ', cover.ToArray()));

            return Found.Count == most;
        }
    }
}
