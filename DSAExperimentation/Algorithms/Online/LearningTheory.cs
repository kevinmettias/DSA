namespace DSAExperimentation.Algorithms.Online;

/// <summary>The Halving algorithm over a finite concept class on a finite bit domain.</summary>
public sealed class HalvingLearner
{
    private readonly ulong[] _hypotheses;
    private readonly bool[] _alive;

    /// <summary>Creates a learner from hypotheses represented as bitmasks over the domain.</summary>
    /// <param name="hypotheses">Each concept's truth bits over the domain.</param>
    public HalvingLearner(IReadOnlyList<ulong> hypotheses)
    {
        ArgumentNullException.ThrowIfNull(hypotheses);
        _hypotheses = [.. hypotheses];
        _alive = [.. Enumerable.Repeat(true, _hypotheses.Length)];
    }

    /// <summary>The number of hypotheses still consistent with every observation.</summary>
    public int VersionSpaceSize => _alive.Count(value => value);

    /// <summary>Predicts the label by majority vote of the remaining hypotheses.</summary>
    /// <param name="point">The domain point index.</param>
    /// <returns>The majority label.</returns>
    public bool Predict(int point)
    {
        var bit = 1UL << point;
        var positives = 0;
        var negatives = 0;

        for (var index = 0; index < _hypotheses.Length; index++)
        {
            if (!_alive[index])
            {
                continue;
            }

            if ((_hypotheses[index] & bit) != 0)
            {
                positives++;
            }
            else
            {
                negatives++;
            }
        }

        return positives > negatives;
    }

    /// <summary>Eliminates every remaining hypothesis that disagrees with the observation.</summary>
    /// <param name="point">The domain point index.</param>
    /// <param name="label">The observed label.</param>
    public void Update(int point, bool label)
    {
        var bit = 1UL << point;

        for (var index = 0; index < _hypotheses.Length; index++)
        {
            var predicts = (_hypotheses[index] & bit) != 0;
            if (_alive[index] && predicts != label)
            {
                _alive[index] = false;
            }
        }
    }
}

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

/// <summary>The UCB1 multi-armed bandit policy.</summary>
public sealed class Ucb1
{
    private readonly double[] _rewards;
    private readonly int[] _counts;
    private int _pulls;

    /// <summary>Creates a policy over the given number of arms.</summary>
    /// <param name="armCount">The number of arms.</param>
    public Ucb1(int armCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(armCount);
        _rewards = new double[armCount];
        _counts = new int[armCount];
    }

    /// <summary>Selects the arm to pull next: every unpulled arm once, then the highest index.</summary>
    /// <returns>The arm index.</returns>
    public int Select()
    {
        for (var arm = 0; arm < _counts.Length; arm++)
        {
            if (_counts[arm] == 0)
            {
                return arm;
            }
        }

        var bestArm = 0;
        var bestIndex = double.NegativeInfinity;
        var logarithm = Math.Log(_pulls);

        for (var arm = 0; arm < _counts.Length; arm++)
        {
            var mean = _rewards[arm] / _counts[arm];
            var index = mean + Math.Sqrt((2.0 * logarithm) / _counts[arm]);

            if (index > bestIndex)
            {
                bestIndex = index;
                bestArm = arm;
            }
        }

        return bestArm;
    }

    /// <summary>Records the reward of the last pulled arm.</summary>
    /// <param name="arm">The arm index.</param>
    /// <param name="reward">The observed reward.</param>
    public void Update(int arm, double reward)
    {
        _rewards[arm] += reward;
        _counts[arm]++;
        _pulls++;
    }

    /// <summary>The pull count of an arm.</summary>
    /// <param name="arm">The arm index.</param>
    /// <returns>The number of times the arm was pulled.</returns>
    public int Pulls(int arm) => _counts[arm];
}
