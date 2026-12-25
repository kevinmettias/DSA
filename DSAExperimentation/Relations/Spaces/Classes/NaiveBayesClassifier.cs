namespace DSAExperimentation.Relations.Spaces.Classes;

/// <summary>Categorical naive Bayes with Laplace smoothing.</summary>
public sealed class NaiveBayesClassifier
{
    private int[][,] _counts = [];
    private int[] _classCounts = [];
    private int _classCount;
    private int _valueCount;

    /// <summary>Fits the classifier from discrete feature rows.</summary>
    /// <param name="samples">The feature rows.</param>
    /// <param name="labels">The class labels in 0..classCount-1.</param>
    /// <param name="classCount">The number of classes.</param>
    /// <param name="valueCount">The number of values each feature takes, in 0..valueCount-1.</param>
    public void Fit(int[][] samples, int[] labels, int classCount, int valueCount)
    {
        ArgumentNullException.ThrowIfNull(samples);
        ArgumentNullException.ThrowIfNull(labels);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(classCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(valueCount);
        if (samples.Length == 0 || samples.Length != labels.Length)
        {
            throw new ArgumentException("Samples and labels must be nonempty and of equal length.");
        }

        _classCount = classCount;
        _valueCount = valueCount;
        _classCounts = new int[classCount];
        _counts = new int[classCount][,];
        var featureCount = samples[0].Length;

        for (var label = 0; label < classCount; label++)
        {
            _counts[label] = new int[featureCount, valueCount];
        }

        for (var index = 0; index < samples.Length; index++)
        {
            var label = labels[index];
            _classCounts[label]++;
            for (var feature = 0; feature < featureCount; feature++)
            {
                _counts[label][feature, samples[index][feature]]++;
            }
        }
    }

    /// <summary>Predicts the maximum-posterior class.</summary>
    /// <param name="sample">The feature row.</param>
    /// <returns>The predicted class label.</returns>
    public int Predict(int[] sample)
    {
        ArgumentNullException.ThrowIfNull(sample);
        if (_classCounts.Length == 0)
        {
            throw new InvalidOperationException("The classifier has not been fitted.");
        }

        var total = _classCounts.Sum();
        var bestLabel = 0;
        var bestScore = double.NegativeInfinity;

        for (var label = 0; label < _classCount; label++)
        {
            if (_classCounts[label] == 0)
            {
                continue;
            }

            var score = Math.Log(_classCounts[label] / (double)total);
            for (var feature = 0; feature < sample.Length; feature++)
            {
                score += Math.Log((_counts[label][feature, sample[feature]] + 1.0)
                    / (_classCounts[label] + _valueCount));
            }

            if (score > bestScore)
            {
                bestScore = score;
                bestLabel = label;
            }
        }

        return bestLabel;
    }
}
