using DSAExperimentation.Relations.Orders;
using DSAExperimentation.Relations.Spaces.Classes;
using DSAExperimentation.Relations.Spaces.Clusters;

namespace DSAExperimentation.Tests.Relations.Spaces.Classes;

// Classic machine-learning algorithms: decision tree, k-means, EM, k-NN, naive Bayes, Apriori,
// single-linkage clustering and DBSCAN.
public sealed class ClassicLearningTests
{
    [Fact]
    public void DecisionTree_FitsXor()
    {
        int[][] samples = [[0, 0], [0, 1], [1, 0], [1, 1]];
        int[] labels = [0, 1, 1, 0];
        var tree = DecisionTree.Train(samples, labels, 2);

        for (var index = 0; index < samples.Length; index++)
        {
            Assert.Equal(labels[index], tree.Predict(samples[index]));
        }
    }

    [Fact]
    public void DecisionTree_HandlesGiniAndGainRatioCriteria()
    {
        int[][] samples = [[0, 0], [0, 1], [1, 0], [1, 1]];
        int[] labels = [0, 1, 1, 0];

        foreach (var criterion in new[] { SplitCriterion.Gini, SplitCriterion.GainRatio })
        {
            var tree = DecisionTree.Train(samples, labels, 2, criterion: criterion);
            for (var index = 0; index < samples.Length; index++)
            {
                Assert.Equal(labels[index], tree.Predict(samples[index]));
            }
        }
    }

    [Fact]
    public void KMeans_SeparatesTwoClusters()
    {
        double[][] points = [[0.0, 0.0], [0.0, 1.0], [10.0, 10.0], [10.0, 11.0]];
        var result = KMeans.Cluster(points, 2);

        Assert.Equal(result.Assignments[0], result.Assignments[1]);
        Assert.Equal(result.Assignments[2], result.Assignments[3]);
        Assert.NotEqual(result.Assignments[0], result.Assignments[2]);
    }

    [Fact]
    public void GaussianMixture_RecoversTwoMeans()
    {
        double[] data = [-1.1, -0.9, -1.0, 1.0, 1.1, 0.9];
        var mixture = GaussianMixture1D.Fit(data, 2);
        var means = mixture.Means.Order().ToArray();

        Assert.Equal(-1.0, means[0], 1);
        Assert.Equal(1.0, means[1], 1);
        Assert.Equal(1.0, mixture.Weights.Sum(), 9);
    }

    [Fact]
    public void KNearestNeighbors_VotesAmongNearest()
    {
        double[][] points = [[0.0], [1.0], [10.0], [11.0]];
        int[] labels = [0, 0, 1, 1];
        var classifier = new KNearestNeighbors(points, labels, 3);

        Assert.Equal(0, classifier.Predict([2.0]));
        Assert.Equal(1, classifier.Predict([9.0]));
    }

    [Fact]
    public void NaiveBayes_LearnsASeparableFeature()
    {
        int[][] samples = [[0, 0], [0, 1], [1, 0], [1, 1], [0, 0], [0, 1]];
        int[] labels = [0, 0, 1, 1, 0, 0];
        var classifier = new NaiveBayesClassifier();
        classifier.Fit(samples, labels, 2, 2);

        Assert.Equal(1, classifier.Predict([1, 0]));
        Assert.Equal(0, classifier.Predict([0, 0]));
    }

    [Fact]
    public void Apriori_FindsFrequentItemsets()
    {
        int[][] transactions = [[1, 2], [1, 2, 3], [1, 3], [2, 3]];
        var frequent = Apriori.FrequentItemsets(transactions, 2);

        Assert.Contains(frequent, itemset => itemset.SequenceEqual([1, 2]));
        Assert.Contains(frequent, itemset => itemset.SequenceEqual([1, 3]));
        Assert.Contains(frequent, itemset => itemset.SequenceEqual([2, 3]));
        Assert.DoesNotContain(frequent, itemset => itemset.SequenceEqual([1, 2, 3]));
    }

    [Fact]
    public void SingleLinkage_AndDbscan_GroupDensePoints()
    {
        double[][] points = [[0.0], [1.0], [10.0], [11.0]];
        var hierarchical = HierarchicalClustering.SingleLinkage(points, 2);

        Assert.Equal(hierarchical[0], hierarchical[1]);
        Assert.Equal(hierarchical[2], hierarchical[3]);
        Assert.NotEqual(hierarchical[0], hierarchical[2]);

        double[][] density = [[0.0], [0.1], [0.2], [5.0], [5.1], [20.0]];
        var clusters = Dbscan.Cluster(density, 0.5, 2);

        Assert.Equal(clusters[0], clusters[1]);
        Assert.Equal(clusters[0], clusters[2]);
        Assert.Equal(clusters[3], clusters[4]);
        Assert.NotEqual(clusters[0], clusters[3]);
        Assert.Equal(-1, clusters[5]);
    }

    // No single feature of XOR lowers the impurity, so a constant column ties with the useful ones.
    [Theory]
    [InlineData(SplitCriterion.InformationGain)]
    [InlineData(SplitCriterion.GainRatio)]
    [InlineData(SplitCriterion.Gini)]
    public void DecisionTree_FitsXorBesideAConstantColumn(SplitCriterion criterion)
    {
        int[][] samples = [[5, 0, 0], [5, 0, 1], [5, 1, 0], [5, 1, 1]];
        int[] labels = [0, 1, 1, 0];
        var tree = DecisionTree.Train(samples, labels, 3, criterion: criterion);

        Assert.Equal(labels, samples.Select(tree.Predict));
    }
}
