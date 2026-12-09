namespace DSAExperimentation.Benchmarks.StrategySwaps;

// One seeded square matrix and, for the dynamic experiment, one seeded step per cell - a cell's delta, then a
// rectangle to total (program S). Built while the workload is made, outside any timed call.
internal sealed class RectangleQueryWorkload(int[][] matrix, (int Row, int Column, int Delta)[] deltas, (int Top, int Left, int Bottom, int Right)[] rectangles)
{
    private const int Seed = 1314;
    private const int LargestValue = 100;

    public int[][] Matrix { get; } = matrix;

    public (int Row, int Column, int Delta)[] Deltas { get; } = deltas;

    public (int Top, int Left, int Bottom, int Right)[] Rectangles { get; } = rectangles;

    public static RectangleQueryWorkload Build(int side)
    {
        var random = new Random(Seed);
        int[][] matrix = [.. Enumerable.Range(0, side).Select(_ => Enumerable.Range(0, side).Select(_ => random.Next(LargestValue)).ToArray())];
        var steps = side * side;

        return new(
            matrix,
            [.. Enumerable.Range(0, steps).Select(_ => (random.Next(side), random.Next(side), random.Next(LargestValue)))],
            [.. Enumerable.Range(0, steps).Select(_ => RectangleOf(random, side))]);
    }

    // Two seeded rows and two seeded columns, each pair ordered.
    private static (int Top, int Left, int Bottom, int Right) RectangleOf(Random random, int side)
    {
        var (firstRow, secondRow) = (random.Next(side), random.Next(side));
        var (firstColumn, secondColumn) = (random.Next(side), random.Next(side));

        return (Math.Min(firstRow, secondRow), Math.Min(firstColumn, secondColumn), Math.Max(firstRow, secondRow), Math.Max(firstColumn, secondColumn));
    }
}
