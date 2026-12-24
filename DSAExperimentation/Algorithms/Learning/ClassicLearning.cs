namespace DSAExperimentation.Algorithms.Learning;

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

/// <summary>The result of a k-means clustering.</summary>
/// <param name="Assignments">The cluster index of each point.</param>
/// <param name="Centroids">The final centroid of each cluster.</param>
public sealed record KMeansResult(int[] Assignments, double[][] Centroids);

/// <summary>Lloyd's k-means clustering.</summary>
public static class KMeans
{
    /// <summary>Clusters points by Lloyd's fixed-point iteration.</summary>
    /// <param name="points">The points to cluster.</param>
    /// <param name="clusterCount">The number of clusters.</param>
    /// <param name="maxIterations">The maximum iteration count.</param>
    /// <returns>The assignments and centroids.</returns>
    public static KMeansResult Cluster(double[][] points, int clusterCount, int maxIterations = 100)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(clusterCount);
        if (points.Length < clusterCount)
        {
            throw new ArgumentException("Need at least as many points as clusters.", nameof(points));
        }

        var centroids = points.Take(clusterCount).Select(point => (double[])point.Clone()).ToArray();
        var assignments = new int[points.Length];
        Array.Fill(assignments, -1);

        for (var iteration = 0; iteration < maxIterations; iteration++)
        {
            var changed = false;
            for (var index = 0; index < points.Length; index++)
            {
                var nearest = Nearest(points[index], centroids);
                if (assignments[index] != nearest)
                {
                    assignments[index] = nearest;
                    changed = true;
                }
            }

            if (!changed && iteration > 0)
            {
                break;
            }

            var sums = new double[clusterCount][];
            var counts = new int[clusterCount];
            for (var cluster = 0; cluster < clusterCount; cluster++)
            {
                sums[cluster] = new double[points[0].Length];
            }

            for (var index = 0; index < points.Length; index++)
            {
                var cluster = assignments[index];
                counts[cluster]++;
                for (var dimension = 0; dimension < points[index].Length; dimension++)
                {
                    sums[cluster][dimension] += points[index][dimension];
                }
            }

            for (var cluster = 0; cluster < clusterCount; cluster++)
            {
                if (counts[cluster] == 0)
                {
                    continue;
                }

                for (var dimension = 0; dimension < points[0].Length; dimension++)
                {
                    centroids[cluster][dimension] = sums[cluster][dimension] / counts[cluster];
                }
            }
        }

        return new KMeansResult(assignments, centroids);
    }

    private static int Nearest(double[] point, double[][] centroids)
    {
        var best = 0;
        var bestDistance = double.PositiveInfinity;

        for (var cluster = 0; cluster < centroids.Length; cluster++)
        {
            var distance = SquaredDistance(point, centroids[cluster]);
            if (distance < bestDistance)
            {
                bestDistance = distance;
                best = cluster;
            }
        }

        return best;
    }

    private static double SquaredDistance(double[] left, double[] right)
    {
        var sum = 0.0;
        for (var dimension = 0; dimension < left.Length; dimension++)
        {
            var difference = left[dimension] - right[dimension];
            sum += difference * difference;
        }

        return sum;
    }
}

/// <summary>The parameters of a fitted one-dimensional Gaussian mixture.</summary>
/// <param name="Weights">The mixture weights.</param>
/// <param name="Means">The component means.</param>
/// <param name="Variances">The component variances.</param>
public sealed record GaussianMixture(double[] Weights, double[] Means, double[] Variances);

/// <summary>Expectation-maximization for a one-dimensional Gaussian mixture.</summary>
public static class GaussianMixture1D
{
    private const double VarianceFloor = 1e-9;

    /// <summary>Fits a Gaussian mixture by EM iterations.</summary>
    /// <param name="data">The one-dimensional observations.</param>
    /// <param name="componentCount">The number of components.</param>
    /// <param name="maxIterations">The maximum iteration count.</param>
    /// <returns>The fitted mixture parameters.</returns>
    public static GaussianMixture Fit(double[] data, int componentCount, int maxIterations = 100)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(componentCount);
        if (data.Length < componentCount)
        {
            throw new ArgumentException("Need at least as many observations as components.", nameof(data));
        }

        var sorted = data.Order().ToArray();
        var weights = Enumerable.Repeat(1.0 / componentCount, componentCount).ToArray();
        var means = new double[componentCount];
        var variances = new double[componentCount];
        var globalVariance = data.Sum(value => (value - data.Average()) * (value - data.Average())) / data.Length;

        for (var component = 0; component < componentCount; component++)
        {
            means[component] = sorted[(int)((component + 0.5) * data.Length / componentCount) % data.Length];
            variances[component] = Math.Max(globalVariance, VarianceFloor);
        }

        var responsibilities = new double[data.Length][];

        for (var iteration = 0; iteration < maxIterations; iteration++)
        {
            for (var index = 0; index < data.Length; index++)
            {
                responsibilities[index] = new double[componentCount];
                var total = 0.0;

                for (var component = 0; component < componentCount; component++)
                {
                    var value = weights[component] * Gaussian(data[index], means[component], variances[component]);
                    responsibilities[index][component] = value;
                    total += value;
                }

                if (total <= 0.0)
                {
                    responsibilities[index][0] = 1.0;
                }
                else
                {
                    for (var component = 0; component < componentCount; component++)
                    {
                        responsibilities[index][component] /= total;
                    }
                }
            }

            for (var component = 0; component < componentCount; component++)
            {
                var mass = 0.0;
                var mean = 0.0;

                for (var index = 0; index < data.Length; index++)
                {
                    mass += responsibilities[index][component];
                    mean += responsibilities[index][component] * data[index];
                }

                if (mass <= 1e-12)
                {
                    continue;
                }

                mean /= mass;
                var variance = 0.0;
                for (var index = 0; index < data.Length; index++)
                {
                    var difference = data[index] - mean;
                    variance += responsibilities[index][component] * difference * difference;
                }

                weights[component] = mass / data.Length;
                means[component] = mean;
                variances[component] = Math.Max(variance / mass, VarianceFloor);
            }
        }

        return new GaussianMixture(weights, means, variances);
    }

    private static double Gaussian(double value, double mean, double variance)
    {
        var difference = value - mean;
        return Math.Exp(-(difference * difference) / (2.0 * variance))
            / Math.Sqrt(2.0 * Math.PI * variance);
    }
}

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

/// <summary>Apriori frequent-itemset mining over transaction item sets.</summary>
public static class Apriori
{
    /// <summary>Finds all itemsets occurring in at least the minimum number of transactions.</summary>
    /// <param name="transactions">Each transaction's item ids.</param>
    /// <param name="minimumSupport">The minimum transaction count.</param>
    /// <returns>The frequent itemsets, sorted by length and then lexicographically.</returns>
    public static IReadOnlyList<int[]> FrequentItemsets(IReadOnlyList<int[]> transactions, int minimumSupport)
    {
        ArgumentNullException.ThrowIfNull(transactions);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minimumSupport);
        var frequent = new List<int[]>();
        var previous = new List<int[]>();

        foreach (var item in transactions.SelectMany(transaction => transaction).Distinct().Order())
        {
            var candidate = new[] { item };
            if (Support(transactions, candidate) >= minimumSupport)
            {
                previous.Add(candidate);
                frequent.Add(candidate);
            }
        }

        while (previous.Count > 0)
        {
            var candidates = new List<int[]>();

            for (var first = 0; first < previous.Count; first++)
            {
                for (var second = first + 1; second < previous.Count; second++)
                {
                    var joined = Join(previous[first], previous[second]);
                    if (joined is null || candidates.Any(existing => existing.SequenceEqual(joined)))
                    {
                        continue;
                    }

                    if (AllSubsetsFrequent(joined, previous) && Support(transactions, joined) >= minimumSupport)
                    {
                        candidates.Add(joined);
                    }
                }
            }

            previous = candidates;
            frequent.AddRange(candidates);
        }

        return frequent;
    }

    private static int[]? Join(int[] left, int[] right)
    {
        if (left.Length != right.Length)
        {
            return null;
        }

        for (var index = 0; index < left.Length - 1; index++)
        {
            if (left[index] != right[index])
            {
                return null;
            }
        }

        var joined = new int[left.Length + 1];
        Array.Copy(left, joined, left.Length);
        joined[^1] = right[^1];
        return joined;
    }

    private static bool AllSubsetsFrequent(int[] candidate, List<int[]> previous)
    {
        for (var omitted = 0; omitted < candidate.Length; omitted++)
        {
            var subset = candidate.Where((_, index) => index != omitted).ToArray();
            if (!previous.Any(existing => existing.SequenceEqual(subset)))
            {
                return false;
            }
        }

        return true;
    }

    private static int Support(IReadOnlyList<int[]> transactions, int[] itemset)
    {
        var count = 0;
        foreach (var transaction in transactions)
        {
            if (itemset.All(item => transaction.Contains(item)))
            {
                count++;
            }
        }

        return count;
    }
}

/// <summary>Single-linkage agglomerative clustering.</summary>
public static class HierarchicalClustering
{
    /// <summary>Clusters points by repeatedly merging the closest single-linkage pair.</summary>
    /// <param name="points">The points to cluster.</param>
    /// <param name="clusterCount">The final number of clusters.</param>
    /// <returns>The cluster index of each point.</returns>
    public static int[] SingleLinkage(double[][] points, int clusterCount)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(clusterCount);
        if (points.Length < clusterCount)
        {
            throw new ArgumentException("Need at least as many points as clusters.", nameof(points));
        }

        var clusters = points.Select((_, index) => new List<int> { index }).ToList();

        while (clusters.Count > clusterCount)
        {
            var bestFirst = 0;
            var bestSecond = 1;
            var bestDistance = double.PositiveInfinity;

            for (var first = 0; first < clusters.Count; first++)
            {
                for (var second = first + 1; second < clusters.Count; second++)
                {
                    var distance = clusters[first].Min(left => clusters[second].Min(right => Distance(points[left], points[right])));
                    if (distance < bestDistance)
                    {
                        bestDistance = distance;
                        bestFirst = first;
                        bestSecond = second;
                    }
                }
            }

            clusters[bestFirst].AddRange(clusters[bestSecond]);
            clusters.RemoveAt(bestSecond);
        }

        var labels = new int[points.Length];
        for (var cluster = 0; cluster < clusters.Count; cluster++)
        {
            foreach (var index in clusters[cluster])
            {
                labels[index] = cluster;
            }
        }

        return labels;
    }

    private static double Distance(double[] left, double[] right)
    {
        var sum = 0.0;
        for (var dimension = 0; dimension < left.Length; dimension++)
        {
            var difference = left[dimension] - right[dimension];
            sum += difference * difference;
        }

        return Math.Sqrt(sum);
    }
}

/// <summary>Density-based spatial clustering of applications with noise (DBSCAN).</summary>
public static class Dbscan
{
    /// <summary>Clusters points by density reachability, labelling noise -1.</summary>
    /// <param name="points">The points to cluster.</param>
    /// <param name="epsilon">The neighbourhood radius.</param>
    /// <param name="minimumPoints">The minimum neighbourhood size for a core point.</param>
    /// <returns>The cluster label of each point; -1 for noise.</returns>
    public static int[] Cluster(double[][] points, double epsilon, int minimumPoints)
    {
        ArgumentNullException.ThrowIfNull(points);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(epsilon);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(minimumPoints);

        var labels = Enumerable.Repeat(-1, points.Length).ToArray();
        var visited = new bool[points.Length];
        var cluster = 0;

        for (var index = 0; index < points.Length; index++)
        {
            if (visited[index])
            {
                continue;
            }

            visited[index] = true;
            var neighbors = Neighbors(points, index, epsilon);

            if (neighbors.Count < minimumPoints)
            {
                continue;
            }

            labels[index] = cluster;
            var queue = new Queue<int>(neighbors);
            var inQueue = new HashSet<int>(neighbors);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                if (!visited[current])
                {
                    visited[current] = true;
                    var currentNeighbors = Neighbors(points, current, epsilon);

                    if (currentNeighbors.Count >= minimumPoints)
                    {
                        foreach (var neighbor in currentNeighbors.Where(inQueue.Add))
                        {
                            queue.Enqueue(neighbor);
                        }
                    }
                }

                if (labels[current] == -1)
                {
                    labels[current] = cluster;
                }
            }

            cluster++;
        }

        return labels;
    }

    private static List<int> Neighbors(double[][] points, int index, double epsilon)
    {
        var neighbors = new List<int>();
        for (var other = 0; other < points.Length; other++)
        {
            var sum = 0.0;
            for (var dimension = 0; dimension < points[index].Length; dimension++)
            {
                var difference = points[index][dimension] - points[other][dimension];
                sum += difference * difference;
            }

            if (Math.Sqrt(sum) <= epsilon)
            {
                neighbors.Add(other);
            }
        }

        return neighbors;
    }
}
