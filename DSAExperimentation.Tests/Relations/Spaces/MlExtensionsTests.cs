using DSAExperimentation.Relations.Spaces;
using DSAExperimentation.Relations.Spaces.Classes;

namespace DSAExperimentation.Tests.Relations.Spaces;

// Kernels, the kernelized perceptron and the random forest.
public sealed class MlExtensionsTests
{
    [Fact]
    public void Kernels_HaveTheirKnownValues()
    {
        double[] left = [1.0, 2.0];
        double[] right = [3.0, -1.0];

        Assert.Equal(1.0, Kernels.Linear(left, right), 12);
        Assert.Equal(4.0, Kernels.Polynomial(left, right, degree: 2, constant: 1.0), 12);
        Assert.Equal(1.0, Kernels.GaussianRbf(left, left, gamma: 0.5), 12);
        Assert.True(Kernels.GaussianRbf(left, right, gamma: 0.5) < 1.0);
    }

    [Fact]
    public void KernelPerceptron_SeparatesASeparableLine()
    {
        double[][] features = [[-2.0], [-1.0], [1.0], [2.0]];
        int[] labels = [-1, -1, 1, 1];
        var perceptron = new KernelPerceptron(Kernels.Linear);
        perceptron.Train(features, labels);

        for (var index = 0; index < features.Length; index++)
        {
            Assert.Equal(labels[index], perceptron.Predict(features[index]));
        }
    }

    [Fact]
    public void RandomForest_LearnsASimpleFeatureRule()
    {
        int[][] samples =
        [
            [0, 0], [0, 0], [0, 1], [0, 1],
            [1, 0], [1, 0], [1, 1], [1, 1],
        ];
        int[] labels = [0, 0, 0, 0, 1, 1, 1, 1];
        var forest = RandomForest.Train(samples, labels, treeCount: 8);

        Assert.Equal(0, forest.Predict([0, 0]));
        Assert.Equal(0, forest.Predict([0, 1]));
        Assert.Equal(1, forest.Predict([1, 0]));
        Assert.Equal(1, forest.Predict([1, 1]));
    }
}
