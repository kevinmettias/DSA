namespace DSAExperimentation.Relations.Spaces.Classes;

/// <summary>A kernelized online perceptron over a supplied kernel function.</summary>
public sealed class KernelPerceptron
{
    private readonly Func<double[], double[], double> _kernel;
    private readonly List<(double[] Feature, int Label, double Weight)> _examples = [];

    /// <summary>Creates a perceptron with the given kernel.</summary>
    /// <param name="kernel">The kernel function.</param>
    public KernelPerceptron(Func<double[], double[], double> kernel)
    {
        _kernel = kernel;
    }

    /// <summary>Trains the dual weights online over the labelled examples.</summary>
    /// <param name="features">The training feature vectors.</param>
    /// <param name="labels">Labels in {-1, +1}.</param>
    /// <param name="epochs">The number of passes.</param>
    public void Train(IReadOnlyList<double[]> features, IReadOnlyList<int> labels, int epochs = 100)
    {
        ArgumentNullException.ThrowIfNull(features);
        ArgumentNullException.ThrowIfNull(labels);
        if (features.Count != labels.Count || features.Count == 0)
        {
            throw new ArgumentException("Features and labels must be nonempty and equally sized.");
        }

        for (var epoch = 0; epoch < epochs; epoch++)
        {
            for (var index = 0; index < features.Count; index++)
            {
                var prediction = Predict(features[index]);
                if (prediction == labels[index])
                {
                    continue;
                }

                _examples.Add((features[index], labels[index], 1.0));
            }
        }
    }

    /// <summary>Predicts the sign of the dual kernel expansion.</summary>
    /// <param name="featureVector">The query vector.</param>
    /// <returns>-1 or +1.</returns>
    public int Predict(double[] featureVector)
    {
        ArgumentNullException.ThrowIfNull(featureVector);
        var score = 0.0;
        foreach (var (feature, label, weight) in _examples)
        {
            score += weight * label * _kernel(feature, featureVector);
        }

        return score >= 0.0 ? 1 : -1;
    }
}
