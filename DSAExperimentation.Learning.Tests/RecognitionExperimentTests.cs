using DSAExperimentation.Learning.Practice;

namespace DSAExperimentation.Learning.Tests;

// The recognition/transfer experiment over practice attempts.
public sealed class RecognitionExperimentTests
{
    [Fact]
    public void RecognitionExperiment_ReportsModelAndTransferShares()
    {
        ProgressAttempt[] attempts =
        [
            new(2, null, "Model", 3, true, true, 10, true, true, true, true),
            new(3, null, "Model", 4, false, false, 20, false, false, false, false),
        ];

        var result = RecognitionExperiment.Run(attempts);

        Assert.Equal(2, result.Attempts);
        Assert.Equal(1, result.ModelCorrectCount);
        Assert.Equal(1, result.TransferredCount);
        Assert.Equal(0.5, result.ModelCorrectShare);
        Assert.Equal(0.5, result.TransferShare);
        var empty = RecognitionExperiment.Run([]);
        Assert.Equal(0, empty.Attempts);
        Assert.Null(empty.TransferShare);
    }
}
