using DSAExperimentation.Algorithms.ExactCover;
using DSAExperimentation.Domain.Mathematics.Combinatorics.ExactCovers;

namespace DSAExperimentation.Tests.Algorithms.ExactCover;

// A differential test of Algorithm X (the review's constraint-satisfaction family): on seeded small
// problems - two to six primary columns, up to two secondary, up to eight rows each meeting a random
// set of them - the search's count must equal the number of row subsets the exact cover rule accepts,
// its first cover must be one the rule accepts, and counting with a row required must equal the
// exhaustive count over the subsets containing that row. The oracle is the rule itself, applied to
// every subset; the search is what is under test.
public sealed partial class ExactCoverDifferentialTests
{
    private const int TrialCount = 100;

    [Fact]
    public void Search_AgreesWithTheExhaustiveRuleOnRandomProblems()
    {
        var random = new Random(777000);

        for (var trial = 0; trial < TrialCount; trial++)
        {
            var problem = RandomProblemOf(random);
            var expected = CountSubsets(problem, requiredRow: -1);

            var searched = AlgorithmX.CountCovers(problem, []);

            Assert.True(
                expected == searched,
                $"primary={problem.PrimaryColumnCount} secondary={problem.SecondaryColumnCount} rows={Describe(problem)} exhaustive={expected} searched={searched}");

            var found = AlgorithmX.TryFindCover(problem, [], out var cover);
            Assert.Equal(expected > 0, found);

            if (found)
            {
                Assert.True(ExactCover<RandomProblem>.IsCover(problem, cover));
            }

            AssertRequiredRow(random, problem);
        }
    }

    private static string Describe(RandomProblem problem) =>
        string.Join(" | ", Enumerable.Range(0, problem.RowCount).Select(row =>
        {
            var columns = new int[problem.ColumnCountOf(row)];
            problem.WriteColumns(row, columns);
            return string.Join(",", columns);
        }));

    private static void AssertRequiredRow(Random random, RandomProblem problem)
    {
        var required = random.Next(problem.RowCount);

        Assert.Equal(
            CountSubsets(problem, required),
            AlgorithmX.CountCovers(problem, [required]));
    }

    // Every subset of the rows, checked against the rule, counting those that contain the required
    // row when one is named.
    private static int CountSubsets(RandomProblem problem, int requiredRow)
    {
        var count = 0;

        for (var mask = 0; mask < 1 << problem.RowCount; mask++)
        {
            if (requiredRow >= 0 && (mask & (1 << requiredRow)) == 0)
            {
                continue;
            }

            var rows = RowsOf(mask, problem.RowCount);

            if (ExactCover<RandomProblem>.IsCover(problem, rows))
            {
                count++;
            }
        }

        return count;
    }

    private static int[] RowsOf(int mask, int rowCount) =>
        [.. Enumerable.Range(0, rowCount).Where(row => (mask & (1 << row)) != 0)];

    private static RandomProblem RandomProblemOf(Random random)
    {
        var primary = random.Next(2, 7);
        var secondary = random.Next(0, 3);
        var rows = new int[random.Next(1, 9)][];

        for (var row = 0; row < rows.Length; row++)
        {
            var columns = new List<int>();

            for (var column = 0; column < primary; column++)
            {
                if (random.Next(3) == 0)
                {
                    columns.Add(column);
                }
            }

            for (var column = 0; column < secondary; column++)
            {
                if (random.Next(3) == 0)
                {
                    columns.Add(primary + column);
                }
            }

            // Every row meets at least one primary column, as a reduction's rows do; a row meeting
            // only secondary columns has no agreed extension semantics, so it is not generated.
            if (!columns.Exists(column => column < primary))
            {
                columns.Add(random.Next(primary));
            }

            rows[row] = [.. columns];
        }

        return new RandomProblem(primary, secondary, rows);
    }

    private readonly struct RandomProblem(int primaryColumnCount, int secondaryColumnCount, int[][] columnsByRow)
        : IExactCoverProblem
    {
        public int PrimaryColumnCount { get; } = primaryColumnCount;

        public int SecondaryColumnCount { get; } = secondaryColumnCount;

        public int RowCount { get; } = columnsByRow.Length;

        public int ColumnCountOf(int row) => columnsByRow[row].Length;

        public void WriteColumns(int row, Span<int> columns) => columnsByRow[row].CopyTo(columns);
    }
}
