using DSAExperimentation.Relations.Spaces.Classes;
using DSAExperimentation.Transitions.Online;

namespace DSAExperimentation.Tests.Transitions.Online;

// Algorithmic learning theory: the Halving algorithm, discrete AdaBoost and the UCB1 bandit.
public sealed class LearningTheoryTests
{
    [Fact]
    public void Halving_EliminatesDisagreeingHypotheses()
    {
        ulong[] hypotheses = [0b000, 0b100, 0b010, 0b001, 0b111];
        var learner = new HalvingLearner(hypotheses);

        Assert.False(learner.Predict(0));
        learner.Update(0, true);
        Assert.Equal(2, learner.VersionSpaceSize);
        Assert.True(learner.Predict(0));
        learner.Update(1, true);
        Assert.Equal(1, learner.VersionSpaceSize);
    }

    [Fact]
    public void AdaBoost_FitsAThresholdDataset()
    {
        double[][] features = [[-2.0], [-1.0], [1.0], [2.0]];
        int[] labels = [-1, -1, 1, 1];
        var classifier = AdaBoostClassifier.Train(features, labels, 10);

        for (var index = 0; index < features.Length; index++)
        {
            Assert.Equal(labels[index], classifier.Predict(features[index]));
        }
    }

    [Fact]
    public void Ucb1_TriesEveryArmThenFavoursTheBest()
    {
        var bandit = new Ucb1(2);
        Assert.Equal(0, bandit.Select());
        bandit.Update(0, 1.0);
        Assert.Equal(1, bandit.Select());
        bandit.Update(1, 0.0);

        for (var pull = 0; pull < 200; pull++)
        {
            var arm = bandit.Select();
            bandit.Update(arm, arm == 0 ? 1.0 : 0.0);
        }

        Assert.True(bandit.Pulls(0) > bandit.Pulls(1));
    }
}
