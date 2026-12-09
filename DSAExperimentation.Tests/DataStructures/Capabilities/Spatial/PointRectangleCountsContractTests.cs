using DSAExperimentation.DataStructures.Capabilities.Spatial;

namespace DSAExperimentation.Tests.DataStructures.Capabilities.Spatial;

// The range-counting laws (IPointRectangleCounts; program S), held by every implementation - the k-d tree, the grid
// buckets, counts in three point-add rectangle queries and the list - over seeded multisets of points in a small
// grid, every rectangle's count against a direct count after every add: points counted with multiplicity, a
// rectangle's edges inclusive, an inverted rectangle empty, and a rectangle reaching past the grid counting what lies
// inside it.
public abstract class PointRectangleCountsContractTests<TPoints>
    where TPoints : IPointRectangleCounts
{
    private const int Side = 8;
    private const int Seed = 3025;
    private const int Scripts = 10;
    private const int Adds = 12;

    [Fact]
    public void CountIn_AfterEveryAddOfAScript_IsTheDirectCount()
    {
        var random = new Random(Seed);

        for (var script = 0; script < Scripts; script++)
        {
            var counts = Create(Side);
            var model = new List<(int X, int Y)>();

            for (var add = 0; add < Adds; add++)
            {
                var point = (random.Next(Side), random.Next(Side));
                counts.Add(point.Item1, point.Item2);
                model.Add(point);
                AssertEveryRectangleIs(model, counts);
            }
        }
    }

    [Fact]
    public void Count_IsThePointsAddedWithMultiplicity()
    {
        var counts = Create(Side);
        counts.Add(1, 1);
        counts.Add(1, 1);

        Assert.Equal((2, 2), (counts.Count, counts.CountIn(1, 1, 1, 1)));
    }

    [Fact]
    public void CountIn_AnInvertedRectangle_IsZero()
    {
        var counts = Create(Side);
        counts.Add(2, 2);

        Assert.Equal(0, counts.CountIn(3, 0, 1, Side - 1));
    }

    [Fact]
    public void CountIn_ARectanglePastTheGrid_CountsWhatLiesInside()
    {
        var counts = Create(Side);
        counts.Add(0, 0);
        counts.Add(Side - 1, Side - 1);

        Assert.Equal(2, counts.CountIn(-Side, -Side, Side * 2, Side * 2));
    }

    // The implementation under test, empty, holding points with both coordinates in [0, side).
    protected abstract TPoints Create(int side);

    private static void AssertEveryRectangleIs(List<(int X, int Y)> model, TPoints counts)
    {
        for (var minX = 0; minX < Side; minX++)
        {
            for (var maxX = minX; maxX < Side; maxX++)
            {
                for (var minY = 0; minY < Side; minY++)
                {
                    for (var maxY = minY; maxY < Side; maxY++)
                    {
                        var expected = model.Count(point => minX <= point.X && point.X <= maxX && minY <= point.Y && point.Y <= maxY);
                        Assert.Equal(expected, counts.CountIn(minX, minY, maxX, maxY));
                    }
                }
            }
        }
    }
}
