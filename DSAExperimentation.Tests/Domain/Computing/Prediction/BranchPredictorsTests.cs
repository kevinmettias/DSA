using DSAExperimentation.Domain.Computing.Prediction;

namespace DSAExperimentation.Tests.Domain.Computing.Prediction;

public sealed class BranchPredictorsTests
{
    [Fact]
    public void TwoBitPredictor_LearnsAlwaysTaken()
    {
        var predictor = new TwoBitPredictor();
        for (var step = 0; step < 4; step++)
        {
            predictor.Update(0, true);
        }

        Assert.True(predictor.Predict(0));
    }

    [Fact]
    public void PerceptronPredictor_LearnsAlternatingPattern()
    {
        var predictor = new PerceptronPredictor(4);
        var correct = 0;
        for (var step = 0; step < 120; step++)
        {
            var taken = step % 2 == 1;
            if (predictor.Predict() == taken)
            {
                correct++;
            }

            predictor.Update(taken);
        }

        Assert.True(correct > 90, $"Expected mostly correct predictions, got {correct} of 120.");
    }

    [Fact]
    public void GSharePredictor_AdaptsToGlobalPattern()
    {
        var predictor = new GSharePredictor(4);
        var correct = 0;
        for (var step = 0; step < 80; step++)
        {
            var taken = step % 2 == 0;
            if (predictor.Predict(0) == taken)
            {
                correct++;
            }

            predictor.Update(0, taken);
        }

        Assert.True(correct > 55, $"Expected adaptive gshare predictions, got {correct} of 80.");
    }

    [Fact]
    public void TournamentPredictor_LearnsAlwaysTaken()
    {
        var predictor = new TournamentPredictor();
        var correct = 0;
        for (var step = 0; step < 50; step++)
        {
            if (predictor.Predict(0) == true)
            {
                correct++;
            }

            predictor.Update(0, true);
        }

        Assert.True(correct > 45, $"Expected tournament predictor to learn, got {correct} of 50.");
    }
}
