namespace DSAExperimentation.Learning.Practice;

/// <summary>Outcome of the recognition/transfer experiment over practice attempts.</summary>
/// <param name="Attempts">The number of attempts observed.</param>
/// <param name="ModelCorrectCount">Attempts whose named model was correct.</param>
/// <param name="TransferredCount">Attempts that transferred a studied concept.</param>
/// <param name="ModelCorrectShare">Share correct, or null with no attempts.</param>
/// <param name="TransferShare">Share transferred, or null with no attempts.</param>
internal sealed record RecognitionExperimentResult(
    int Attempts,
    int ModelCorrectCount,
    int TransferredCount,
    double? ModelCorrectShare,
    double? TransferShare);

// The recognition objective's transfer experiment: reads the practice log and reports whether the
// studied model was named correctly and whether it transferred to an unfamiliar application. It is
// a measurement over the owner's logged attempts, not a count of solved problems.
internal static class RecognitionExperiment
{
    internal static RecognitionExperimentResult Run(IReadOnlyList<ProgressAttempt> attempts)
    {
        ArgumentNullException.ThrowIfNull(attempts);
        var correct = attempts.Count(attempt => attempt.ModelCorrect);
        var transferred = attempts.Count(attempt => attempt.Transfer);
        var count = attempts.Count;
        return new RecognitionExperimentResult(
            count,
            correct,
            transferred,
            count == 0 ? null : correct / (double)count,
            count == 0 ? null : transferred / (double)count);
    }

    internal static RecognitionExperimentResult RunForRepository(string root)
    {
        var path = Path.Combine(root, ProgressLog.RelativePath);
        var attempts = File.Exists(path)
            ? ProgressLog.Parse(File.ReadAllText(path))
            : [];
        return Run(attempts);
    }
}
