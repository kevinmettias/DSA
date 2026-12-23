using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Algorithms.Learning;

/// <summary>Kernel functions over real feature vectors.</summary>
public static class Kernels
{
    /// <summary>The linear kernel, the inner product.</summary>
    /// <param name="left">One vector.</param>
    /// <param name="right">The other vector.</param>
    /// <returns>Their dot product.</returns>
    public static double Linear(double[] left, double[] right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        var sum = 0.0;
        for (var index = 0; index < left.Length; index++)
        {
            sum += left[index] * right[index];
        }

        return sum;
    }

    /// <summary>The polynomial kernel (x·y + c)^degree.</summary>
    /// <param name="left">One vector.</param>
    /// <param name="right">The other vector.</param>
    /// <param name="degree">The polynomial degree.</param>
    /// <param name="constant">The additive constant c.</param>
    /// <returns>The kernel value.</returns>
    public static double Polynomial(double[] left, double[] right, int degree, double constant) =>
        Math.Pow(Linear(left, right) + constant, degree);

    /// <summary>The Gaussian RBF kernel exp(−γ‖x − y‖²).</summary>
    /// <param name="left">One vector.</param>
    /// <param name="right">The other vector.</param>
    /// <param name="gamma">The positive scale γ.</param>
    /// <returns>The kernel value.</returns>
    public static double GaussianRbf(double[] left, double[] right, double gamma)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        if (gamma <= 0.0)
        {
            throw new ArgumentOutOfRangeException(nameof(gamma));
        }

        var squaredDistance = 0.0;
        for (var index = 0; index < left.Length; index++)
        {
            var difference = left[index] - right[index];
            squaredDistance += difference * difference;
        }

        return Math.Exp(-gamma * squaredDistance);
    }
}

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

/// <summary>A bootstrap-aggregated forest of ID3 decision trees.</summary>
public sealed class RandomForest
{
    private readonly IReadOnlyList<DecisionTree> _trees;

    private RandomForest(IReadOnlyList<DecisionTree> trees)
    {
        _trees = trees;
    }

    /// <summary>Trains the forest on bootstrap resamples of the training rows.</summary>
    /// <param name="samples">The feature rows.</param>
    /// <param name="labels">Their labels.</param>
    /// <param name="treeCount">The number of trees.</param>
    /// <param name="seed">The deterministic bootstrap seed.</param>
    /// <returns>The trained forest.</returns>
    public static RandomForest Train(int[][] samples, int[] labels, int treeCount, ulong seed = 1)
    {
        ArgumentNullException.ThrowIfNull(samples);
        ArgumentNullException.ThrowIfNull(labels);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(treeCount);
        if (samples.Length == 0 || samples.Length != labels.Length)
        {
            throw new ArgumentException("Samples and labels must be nonempty and equally sized.");
        }

        var featureCount = samples[0].Length;
        var mixer = new SplitMix64(seed);
        var trees = new List<DecisionTree>();

        for (var tree = 0; tree < treeCount; tree++)
        {
            var bootstrapSamples = new int[samples.Length][];
            var bootstrapLabels = new int[samples.Length];
            for (var index = 0; index < samples.Length; index++)
            {
                var chosen = (int)(mixer.Next() % (ulong)samples.Length);
                bootstrapSamples[index] = samples[chosen];
                bootstrapLabels[index] = labels[chosen];
            }

            trees.Add(DecisionTree.Train(bootstrapSamples, bootstrapLabels, featureCount));
        }

        return new RandomForest(trees);
    }

    /// <summary>Predicts by majority vote of the trees.</summary>
    /// <param name="sample">The feature row.</param>
    /// <returns>The majority label.</returns>
    public int Predict(int[] sample)
    {
        ArgumentNullException.ThrowIfNull(sample);
        return _trees.GroupBy(tree => tree.Predict(sample))
            .OrderByDescending(group => group.Count())
            .ThenBy(group => group.Key)
            .First()
            .Key;
    }
}
