namespace DSAExperimentation.Relations.Spaces.Classes;

/// <summary>The split criterion a decision tree uses.</summary>
public enum SplitCriterion
{
    /// <summary>Information gain (ID3).</summary>
    InformationGain,

    /// <summary>Information gain divided by split information (C4.5).</summary>
    GainRatio,

    /// <summary>Gini impurity reduction (CART).</summary>
    Gini,
}

/// <summary>A decision tree over discrete integer-valued features.</summary>
public sealed class DecisionTree
{
    private readonly Node _root;

    private DecisionTree(Node root)
    {
        _root = root;
    }

    /// <summary>Trains a decision tree by greedy impurity reduction.</summary>
    /// <param name="samples">One feature-value row per example.</param>
    /// <param name="labels">The class label of each example.</param>
    /// <param name="featureCount">The number of features in each row.</param>
    /// <param name="maxDepth">The maximum tree depth.</param>
    /// <param name="criterion">The split criterion.</param>
    /// <returns>The trained tree.</returns>
    public static DecisionTree Train(
        int[][] samples,
        int[] labels,
        int featureCount,
        int maxDepth = 10,
        SplitCriterion criterion = SplitCriterion.InformationGain)
    {
        ArgumentNullException.ThrowIfNull(samples);
        ArgumentNullException.ThrowIfNull(labels);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(featureCount);
        ArgumentOutOfRangeException.ThrowIfNegative(maxDepth);
        if (samples.Length == 0 || samples.Length != labels.Length)
        {
            throw new ArgumentException("Samples and labels must be nonempty and of equal length.");
        }

        var indices = Enumerable.Range(0, samples.Length).ToArray();
        return new DecisionTree(Build(samples, labels, indices, new bool[featureCount], 0, maxDepth, criterion));
    }

    /// <summary>Predicts the majority leaf label for a feature row.</summary>
    /// <param name="sample">The feature row.</param>
    /// <returns>The predicted class label.</returns>
    public int Predict(int[] sample)
    {
        ArgumentNullException.ThrowIfNull(sample);
        var node = _root;

        while (node.Feature >= 0)
        {
            if (!node.Children.TryGetValue(sample[node.Feature], out var next))
            {
                return node.Label;
            }

            node = next;
        }

        return node.Label;
    }

    private static Node Build(
        int[][] samples, int[] labels, int[] indices, bool[] usedFeatures, int depth, int maxDepth, SplitCriterion criterion)
    {
        var majority = Majority(labels, indices);

        if (indices.All(index => labels[index] == labels[indices[0]])
            || depth == maxDepth
            || usedFeatures.All(value => value))
        {
            return new Node(-1, majority, new Dictionary<int, Node>());
        }

        var featureCount = samples[0].Length;
        var parentImpurity = Impurity(criterion, labels, indices);
        var bestFeature = -1;
        var bestGain = double.NegativeInfinity;

        for (var feature = 0; feature < featureCount; feature++)
        {
            if (usedFeatures[feature])
            {
                continue;
            }

            var groups = indices.GroupBy(index => samples[index][feature]).ToArray();

            // A feature that leaves the examples together also has gain 0, but XOR needs the other ties.
            if (groups.Length == 1)
            {
                continue;
            }

            var weighted = groups.Sum(group => (group.Count() / (double)indices.Length)
                * Impurity(criterion, labels, [.. group]));
            var gain = parentImpurity - weighted;

            if (criterion == SplitCriterion.GainRatio)
            {
                var splitInformation = groups.Sum(group =>
                {
                    var probability = group.Count() / (double)indices.Length;
                    return probability > 0.0 ? -probability * Math.Log2(probability) : 0.0;
                });
                gain /= splitInformation;
            }

            if (gain > bestGain)
            {
                bestGain = gain;
                bestFeature = feature;
            }
        }

        if (bestFeature < 0)
        {
            return new Node(-1, majority, new Dictionary<int, Node>());
        }

        var children = new Dictionary<int, Node>();
        foreach (var group in indices.GroupBy(index => samples[index][bestFeature]))
        {
            var nextUsed = (bool[])usedFeatures.Clone();
            nextUsed[bestFeature] = true;
            children[group.Key] = Build(samples, labels, [.. group], nextUsed, depth + 1, maxDepth, criterion);
        }

        return new Node(bestFeature, majority, children);
    }

    private static double Impurity(SplitCriterion criterion, int[] labels, int[] indices) =>
        criterion == SplitCriterion.Gini ? Gini(labels, indices) : Entropy(labels, indices);

    private static double Gini(int[] labels, int[] indices)
    {
        var counts = new Dictionary<int, int>();
        foreach (var index in indices)
        {
            counts[labels[index]] = counts.GetValueOrDefault(labels[index]) + 1;
        }

        var sum = 0.0;
        foreach (var count in counts.Values)
        {
            var probability = count / (double)indices.Length;
            sum += probability * probability;
        }

        return 1.0 - sum;
    }

    private static int Majority(int[] labels, int[] indices)
    {
        var counts = new Dictionary<int, int>();
        foreach (var index in indices)
        {
            counts[labels[index]] = counts.GetValueOrDefault(labels[index]) + 1;
        }

        return counts.OrderByDescending(pair => pair.Value).ThenBy(pair => pair.Key).First().Key;
    }

    private static double Entropy(int[] labels, int[] indices)
    {
        var counts = new Dictionary<int, int>();
        foreach (var index in indices)
        {
            counts[labels[index]] = counts.GetValueOrDefault(labels[index]) + 1;
        }

        var entropy = 0.0;
        foreach (var count in counts.Values)
        {
            var probability = count / (double)indices.Length;
            entropy -= probability * Math.Log2(probability);
        }

        return entropy;
    }

    private sealed record Node(int Feature, int Label, IReadOnlyDictionary<int, Node> Children);
}
