namespace DSAExperimentation.Operations.Measures.Hypotheses;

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
