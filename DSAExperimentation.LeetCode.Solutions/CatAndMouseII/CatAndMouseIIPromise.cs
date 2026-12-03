namespace DSAExperimentation.LeetCode.Solutions.CatAndMouseII;

// LC 1728's promise about its input: the grid is a rectangle holding exactly one 'C', one 'M' and one
// 'F'. The statement gives the environment as a "grid" "of size rows x cols", states "rows == grid.length"
// and "cols = grid[i].length", so every row is the same width, and states "There is only one of each
// character 'C', 'M', and 'F' in grid". LeetCode's judge never poses another shape or another count.
// Eight of the dataset's cases break that: cases 12 and 46 are ragged (rows of 5, 5 and 6 cells, and of
// 7, 7, 7, 8 and 8), and cases 5, 14, 29, 31, 45 and 51 do not hold one of each mark - 5 and 29 have no
// food, 31 and 45 no cat, 14 only a cat, and 51 only the food. Every strategy reads the grid as a
// rectangular board and finds each mark's cell by Locate, which returns the origin cell (0, 0) for a mark
// it cannot find: a short row runs off the end, and a missing mark stands its animal or the food there.
// A harness that runs them asks this first.
internal static class CatAndMouseIIPromise
{
    public static bool IsKeptBy(string[] grid, int catJump, int mouseJump) =>
        grid.Length > 0
        && grid.All(row => row.Length == grid[0].Length)
        && CountOf(grid, 'C') == 1
        && CountOf(grid, 'M') == 1
        && CountOf(grid, 'F') == 1;

    private static int CountOf(string[] grid, char mark) => grid.Sum(row => row.Count(cell => cell == mark));
}
