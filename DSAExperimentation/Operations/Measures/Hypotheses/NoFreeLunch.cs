namespace DSAExperimentation.Operations.Measures.Hypotheses;

// The theorem is about the points a learner was not trained on. Averaged over every labelling of the domain, any
// learner is right there half the time, because the labels it saw say nothing about the others. Over a smaller
// family of labellings that fails: a learner whose guesses suit the family does better, and its opposite worse.
/// <summary>The accuracy of a learner on the points it was not trained on, averaged over labellings.</summary>
public static class NoFreeLunch
{
    private const int MaximumDomainSize = 16;

    /// <summary>Averages the accuracy over every binary labelling of the domain.</summary>
    /// <param name="learner">Predicts the label of a point from the labelled training points.</param>
    /// <param name="trainingPoints">The points whose labels the learner sees.</param>
    /// <param name="domainSize">The number of points in the domain, at most 16.</param>
    /// <returns>The mean fraction of untrained points predicted correctly.</returns>
    public static double ExpectedAccuracy(
        Func<IReadOnlyList<(int Point, bool Label)>, int, bool> learner,
        IReadOnlyList<int> trainingPoints,
        int domainSize)
    {
        ArgumentOutOfRangeException.ThrowIfGreaterThan(domainSize, MaximumDomainSize);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(domainSize);
        return AccuracyOver(learner, trainingPoints, domainSize, Enumerable.Range(0, 1 << domainSize));
    }

    /// <summary>Averages the accuracy over a family of binary labellings of the domain.</summary>
    /// <param name="learner">Predicts the label of a point from the labelled training points.</param>
    /// <param name="trainingPoints">The points whose labels the learner sees.</param>
    /// <param name="domainSize">The number of points in the domain, at most 16.</param>
    /// <param name="labellings">The labellings, each with bit p set when point p is labelled true.</param>
    /// <returns>The mean fraction of untrained points predicted correctly.</returns>
    public static double AccuracyOver(
        Func<IReadOnlyList<(int Point, bool Label)>, int, bool> learner,
        IReadOnlyList<int> trainingPoints,
        int domainSize,
        IEnumerable<int> labellings)
    {
        ArgumentNullException.ThrowIfNull(learner);
        ArgumentNullException.ThrowIfNull(trainingPoints);
        ArgumentNullException.ThrowIfNull(labellings);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(domainSize, MaximumDomainSize);

        if (trainingPoints.Any(point => point < 0 || point >= domainSize))
        {
            throw new ArgumentException("Every training point must lie in the domain.", nameof(trainingPoints));
        }

        var untrained = Enumerable.Range(0, domainSize).Except(trainingPoints).ToArray();

        if (untrained.Length == 0)
        {
            throw new ArgumentException("At least one point must be left out of training.", nameof(trainingPoints));
        }

        var (correct, total) = (0L, 0L);

        foreach (var labelling in labellings)
        {
            var sample = trainingPoints.Select(point => (Point: point, Label: LabelOf(labelling, point))).ToArray();
            correct += untrained.Count(point => learner(sample, point) == LabelOf(labelling, point));
            total += untrained.Length;
        }

        return total == 0
            ? throw new ArgumentException("At least one labelling is required.", nameof(labellings))
            : correct / (double)total;
    }

    private static bool LabelOf(int labelling, int point) => ((labelling >> point) & 1) == 1;
}
