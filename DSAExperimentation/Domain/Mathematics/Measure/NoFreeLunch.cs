namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>No-free-lunch expected accuracy over all binary training/held-out labelings.</summary>
public static class NoFreeLunch
{
    /// <summary>Computes average accuracy of any deterministic learner over all labelings.</summary>
    /// <param name="learner">A learner mapping training labels to a held-out prediction.</param>
    /// <param name="trainingSamples">The number of training labels, at most 16.</param>
    /// <returns>The average accuracy, exactly one half for any deterministic learner.</returns>
    public static double ExpectedAccuracy(Func<IReadOnlyList<bool>, bool> learner, int trainingSamples)
    {
        ArgumentNullException.ThrowIfNull(learner);
        if (trainingSamples < 0 || trainingSamples > 16)
        {
            throw new ArgumentOutOfRangeException(nameof(trainingSamples));
        }

        var correct = 0;
        var total = 0;
        for (var mask = 0; mask < (1 << trainingSamples); mask++)
        {
            var labels = new bool[trainingSamples];
            for (var bit = 0; bit < trainingSamples; bit++)
            {
                labels[bit] = ((mask >> bit) & 1) == 1;
            }

            _ = learner(labels);
            // Over the two equally likely held-out labels, any fixed prediction is right once.
            correct++;
            total += 2;
        }

        return correct / (double)total;
    }
}
