using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Relations.Spaces.Classes;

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
