using DSAExperimentation.Domain.Mathematics.Topology;

namespace DSAExperimentation.Tests.Domain.Mathematics.Topology;

public sealed class SpernerLabelingTests
{
    // Labels drawn by lot, in simplexes of one to four dimensions. The corners found have all labels, and each is one step from
    // the others: no coordinate differs by more than 1.
    [Fact]
    public void CompleteCell_OfRandomLabels_HasThemAll()
    {
        var random = new Random(20261224);

        for (var round = 0; round < 400; round++)
        {
            var (dimension, grid) = (random.Next(0, 5), random.Next(1, 9));
            var labels = new Dictionary<string, int>();

            var corners = SpernerLabeling.CompleteCell(dimension, grid, LabelOf);

            Assert.Equal(Enumerable.Range(0, dimension + 1), corners.Select(LabelOf));
            Assert.All(corners, corner => Assert.Equal(grid, corner.Sum()));
            Assert.All(corners, corner => Assert.All(corner.Zip(corners[0]), pair => Assert.InRange(pair.First - pair.Second, -1, 1)));

            int LabelOf(IReadOnlyList<int> point)
            {
                var name = string.Join(' ', point);

                if (!labels.TryGetValue(name, out var label))
                {
                    int[] allowed = [.. Enumerable.Range(0, point.Count).Where(place => point[place] > 0)];
                    labels[name] = label = allowed[random.Next(allowed.Length)];
                }

                return label;
            }
        }
    }

    // On a line the labels change from 0 to 1 somewhere, and the walk stops at the first change.
    [Fact]
    public void CompleteCell_OfALine_IsWhereTheLabelFirstChanges()
    {
        var corners = SpernerLabeling.CompleteCell(1, 10, point => point[1] is >= 4 and not 7 ? 1 : 0);

        Assert.Equal([[7, 3], [6, 4]], corners);
    }

    [Fact]
    public void CompleteCell_RefusesALabelThatThePointDoesNotAllow() =>
        Assert.Throws<ArgumentException>(() => SpernerLabeling.CompleteCell(2, 4, _ => 1));
}
