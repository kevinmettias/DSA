namespace DSAExperimentation.Benchmarks.StrategySwaps;

// Seeded points in a 256-wide square and one seeded rectangle per point, asked after the point arrives (program S).
// Built while the workload is made, outside any timed call.
internal sealed class SpatialCountWorkload((int X, int Y)[] points, (int MinX, int MinY, int MaxX, int MaxY)[] rectangles)
{
    public const int Side = 256;

    private const int Seed = 3025;

    public (int X, int Y)[] Points { get; } = points;

    public (int MinX, int MinY, int MaxX, int MaxY)[] Rectangles { get; } = rectangles;

    public static SpatialCountWorkload Build(int count)
    {
        var random = new Random(Seed);
        var points = Enumerable.Range(0, count).Select(_ => (random.Next(Side), random.Next(Side))).ToArray();
        var rectangles = Enumerable.Range(0, count).Select(_ => RectangleOf(random)).ToArray();

        return new(points, rectangles);
    }

    // Two seeded corners, each axis ordered.
    private static (int MinX, int MinY, int MaxX, int MaxY) RectangleOf(Random random)
    {
        var (firstX, secondX, firstY, secondY) = (random.Next(Side), random.Next(Side), random.Next(Side), random.Next(Side));

        return (Math.Min(firstX, secondX), Math.Min(firstY, secondY), Math.Max(firstX, secondX), Math.Max(firstY, secondY));
    }
}
