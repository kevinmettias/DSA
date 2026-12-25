namespace DSAExperimentation.Relations.Spaces.Classes;

/// <summary>k-nearest-neighbour classification by majority vote.</summary>
public sealed class KNearestNeighbors
{
    private readonly double[][] _points;
    private readonly int[] _labels;
    private readonly int _neighbors;

    /// <summary>Creates a classifier from labelled points.</summary>
    /// <param name="points">The training points.</param>
    /// <param name="labels">Their labels.</param>
    /// <param name="neighbors">The number of neighbours to vote.</param>
    public KNearestNeighbors(double[][] points, int[] labels, int neighbors)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentNullException.ThrowIfNull(labels);
        if (points.Length == 0 || points.Length != labels.Length)
        {
            throw new ArgumentException("Points and labels must be nonempty and of equal length.");
        }

        if (neighbors <= 0 || neighbors > points.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(neighbors));
        }

        _points = points;
        _labels = labels;
        _neighbors = neighbors;
    }

    /// <summary>Predicts the majority label of the k nearest training points.</summary>
    /// <param name="query">The query point.</param>
    /// <returns>The predicted label.</returns>
    public int Predict(double[] query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var nearest = _points
            .Select((point, index) => (Label: _labels[index], Distance: SquaredDistance(query, point)))
            .OrderBy(item => item.Distance)
            .Take(_neighbors)
            .ToArray();
        return nearest.GroupBy(item => item.Label)
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key)
            .First()
            .Key;
    }

    private static double SquaredDistance(double[] left, double[] right) =>
        left.Select((value, index) => (value - right[index]) * (value - right[index])).Sum();
}
