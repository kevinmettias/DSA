namespace DSAExperimentation.Relations.Spaces.Classes;

/// <summary>Discrete AdaBoost over threshold decision stumps on real-valued features.</summary>
public sealed class AdaBoostClassifier
{
    private readonly (int Feature, double Threshold, int Polarity, double Weight)[] _stumps;

    private AdaBoostClassifier((int Feature, double Threshold, int Polarity, double Weight)[] stumps)
    {
        _stumps = stumps;
    }

    /// <summary>Trains the boosted stump ensemble on binary labels -1 and +1.</summary>
    /// <param name="features">One feature vector per example.</param>
    /// <param name="labels">One -1 or +1 label per example.</param>
    /// <param name="rounds">The number of boosting rounds.</param>
    /// <returns>The trained classifier.</returns>
    public static AdaBoostClassifier Train(double[][] features, int[] labels, int rounds)
    {
        ArgumentNullException.ThrowIfNull(features);
        ArgumentNullException.ThrowIfNull(labels);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(rounds);
        if (features.Length == 0 || features.Length != labels.Length)
        {
            throw new ArgumentException("Features and labels must be nonempty and of equal length.");
        }

        var count = features.Length;
        var weights = Enumerable.Repeat(1.0 / count, count).ToArray();
        var stumps = new List<(int Feature, double Threshold, int Polarity, double Weight)>();

        for (var round = 0; round < rounds; round++)
        {
            var (feature, threshold, polarity, error) = BestStump(features, labels, weights);

            if (error >= 0.5)
            {
                break;
            }

            var alpha = 0.5 * Math.Log((1.0 - error) / Math.Max(error, 1e-12));
            stumps.Add((feature, threshold, polarity, alpha));

            for (var index = 0; index < count; index++)
            {
                var prediction = polarity * (features[index][feature] >= threshold ? 1 : -1);
                weights[index] *= Math.Exp(-alpha * labels[index] * prediction);
            }

            var normalizer = weights.Sum();
            for (var index = 0; index < count; index++)
            {
                weights[index] /= normalizer;
            }
        }

        return new AdaBoostClassifier([.. stumps]);
    }

    /// <summary>Predicts the sign of the weighted stump vote.</summary>
    /// <param name="featureVector">The example features.</param>
    /// <returns>-1 or +1.</returns>
    public int Predict(double[] featureVector)
    {
        ArgumentNullException.ThrowIfNull(featureVector);
        var vote = 0.0;

        foreach (var (feature, threshold, polarity, weight) in _stumps)
        {
            vote += weight * polarity * (featureVector[feature] >= threshold ? 1 : -1);
        }

        return vote >= 0.0 ? 1 : -1;
    }

    private static (int Feature, double Threshold, int Polarity, double Error) BestStump(
        double[][] features, int[] labels, double[] weights)
    {
        var best = (Feature: 0, Threshold: 0.0, Polarity: 1, Error: double.PositiveInfinity);
        var featureCount = features[0].Length;

        for (var feature = 0; feature < featureCount; feature++)
        {
            var thresholds = features.Select(row => row[feature]).Distinct().Order().ToArray();

            foreach (var threshold in thresholds)
            {
                for (var polarity = -1; polarity <= 1; polarity += 2)
                {
                    var error = 0.0;

                    for (var index = 0; index < features.Length; index++)
                    {
                        var prediction = polarity * (features[index][feature] >= threshold ? 1 : -1);
                        if (prediction != labels[index])
                        {
                            error += weights[index];
                        }
                    }

                    if (error < best.Error)
                    {
                        best = (feature, threshold, polarity, error);
                    }
                }
            }
        }

        return best;
    }
}
