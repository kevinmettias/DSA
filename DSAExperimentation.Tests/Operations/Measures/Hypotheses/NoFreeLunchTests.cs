using DSAExperimentation.Operations.Measures.Hypotheses;

namespace DSAExperimentation.Tests.Operations.Measures.Hypotheses;

public sealed class NoFreeLunchTests
{
    private const int DomainSize = 6;

    private static readonly int[] TrainingPoints = [0, 2, 5];

    [Fact]
    public void NoFreeLunch_EveryLearnerIsRightHalfTheTimeOnUntrainedPoints()
    {
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(Majority, TrainingPoints, DomainSize), 12);
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(Minority, TrainingPoints, DomainSize), 12);
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy(Nearest, TrainingPoints, DomainSize), 12);
        Assert.Equal(0.5, NoFreeLunch.ExpectedAccuracy((_, point) => point % 2 == 0, [], DomainSize), 12);
    }

    // All labels equal: following the sample is always right, and going against it always wrong.
    [Fact]
    public void OverConstantLabellings_TheLearnersDiffer()
    {
        int[] constant = [0, (1 << DomainSize) - 1];

        Assert.Equal(1.0, NoFreeLunch.AccuracyOver(Majority, TrainingPoints, DomainSize, constant), 12);
        Assert.Equal(0.0, NoFreeLunch.AccuracyOver(Minority, TrainingPoints, DomainSize, constant), 12);
    }

    // The labels 0,0,0,1,1,1 with points 0, 2 and 5 known: the nearest neighbours of 1, 3 and 4 have the labels
    // 0, 0 and 1, so the prediction for 3 is wrong.
    [Fact]
    public void Learner_SeesTheLabelsOfItsTrainingPoints() =>
        Assert.Equal(2.0 / 3.0, NoFreeLunch.AccuracyOver(Nearest, TrainingPoints, DomainSize, [0b111000]), 12);

    [Fact]
    public void Training_MustLeaveAPointOut()
    {
        Assert.Throws<ArgumentException>(() => NoFreeLunch.ExpectedAccuracy(Majority, [0, 1], 2));
        Assert.Throws<ArgumentException>(() => NoFreeLunch.ExpectedAccuracy(Majority, [2], 2));
    }

    private static bool Majority(IReadOnlyList<(int Point, bool Label)> sample, int point) =>
        2 * sample.Count(example => example.Label) > sample.Count;

    private static bool Minority(IReadOnlyList<(int Point, bool Label)> sample, int point) => !Majority(sample, point);

    private static bool Nearest(IReadOnlyList<(int Point, bool Label)> sample, int point) =>
        sample.MinBy(example => Math.Abs(example.Point - point)).Label;
}
