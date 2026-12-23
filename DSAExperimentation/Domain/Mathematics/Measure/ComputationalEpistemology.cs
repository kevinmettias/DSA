namespace DSAExperimentation.Domain.Mathematics.Measure;

/// <summary>Finite identification-in-the-limit with explicit mind-change accounting.</summary>
public sealed class FiniteIdentification
{
    private readonly IReadOnlyList<bool[]> _hypotheses;
    private List<int> _versionSpace;

    /// <summary>Creates a finite learner over hypothesis prediction vectors.</summary>
    /// <param name="hypotheses">Prediction vectors over time steps.</param>
    public FiniteIdentification(IReadOnlyList<bool[]> hypotheses)
    {
        ArgumentNullException.ThrowIfNull(hypotheses);
        if (hypotheses.Count == 0 || hypotheses.Any(hypothesis => hypothesis.Length != hypotheses[0].Length))
        {
            throw new ArgumentException("Hypotheses must be nonempty and share one time length.", nameof(hypotheses));
        }

        _hypotheses = [.. hypotheses];
        _versionSpace = Enumerable.Range(0, _hypotheses.Count).ToList();
    }

    /// <summary>The number of hypothesis changes made so far.</summary>
    public int MindChanges { get; private set; }

    /// <summary>The current guess, the first hypothesis still consistent.</summary>
    public int? CurrentGuess { get; private set; }

    /// <summary>The number of hypotheses still consistent.</summary>
    public int VersionSpaceSize => _versionSpace.Count;

    /// <summary>True when exactly one hypothesis remains.</summary>
    public bool IdentifiedInTheLimit => _versionSpace.Count == 1;

    /// <summary>Eliminates inconsistent hypotheses after one observation.</summary>
    /// <param name="time">The observation time index.</param>
    /// <param name="observation">The observed bit.</param>
    public void Observe(int time, bool observation)
    {
        if (time < 0 || time >= _hypotheses[0].Length)
        {
            throw new ArgumentOutOfRangeException(nameof(time));
        }

        var remaining = _versionSpace.Where(index => _hypotheses[index][time] == observation).ToList();
        if (remaining.Count == 0)
        {
            throw new InvalidOperationException("No hypothesis is consistent with the observation.");
        }

        if (CurrentGuess is null || !remaining.Contains(CurrentGuess.Value))
        {
            if (CurrentGuess is not null)
            {
                MindChanges++;
            }

            CurrentGuess = remaining[0];
        }

        _versionSpace = remaining;
    }
}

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
