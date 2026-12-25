namespace DSAExperimentation.Transitions.Online;

/// <summary>The Halving algorithm over a finite concept class on a finite bit domain.</summary>
public sealed class HalvingLearner
{
    private readonly ulong[] _hypotheses;
    private readonly bool[] _alive;

    /// <summary>Creates a learner from hypotheses represented as bitmasks over the domain.</summary>
    /// <param name="hypotheses">Each concept's truth bits over the domain.</param>
    public HalvingLearner(IReadOnlyList<ulong> hypotheses)
    {
        ArgumentNullException.ThrowIfNull(hypotheses);
        _hypotheses = [.. hypotheses];
        _alive = [.. Enumerable.Repeat(true, _hypotheses.Length)];
    }

    /// <summary>The number of hypotheses still consistent with every observation.</summary>
    public int VersionSpaceSize => _alive.Count(value => value);

    /// <summary>Predicts the label by majority vote of the remaining hypotheses.</summary>
    /// <param name="point">The domain point index.</param>
    /// <returns>The majority label.</returns>
    public bool Predict(int point)
    {
        var bit = 1UL << point;
        var positives = 0;
        var negatives = 0;

        for (var index = 0; index < _hypotheses.Length; index++)
        {
            if (!_alive[index])
            {
                continue;
            }

            if ((_hypotheses[index] & bit) != 0)
            {
                positives++;
            }
            else
            {
                negatives++;
            }
        }

        return positives > negatives;
    }

    /// <summary>Eliminates every remaining hypothesis that disagrees with the observation.</summary>
    /// <param name="point">The domain point index.</param>
    /// <param name="label">The observed label.</param>
    public void Update(int point, bool label)
    {
        var bit = 1UL << point;

        for (var index = 0; index < _hypotheses.Length; index++)
        {
            var predicts = (_hypotheses[index] & bit) != 0;
            if (_alive[index] && predicts != label)
            {
                _alive[index] = false;
            }
        }
    }
}
