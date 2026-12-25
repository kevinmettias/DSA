namespace DSAExperimentation.Transitions.Online;

/// <summary>The UCB1 multi-armed bandit policy.</summary>
public sealed class Ucb1
{
    private readonly double[] _rewards;
    private readonly int[] _counts;
    private int _pulls;

    /// <summary>Creates a policy over the given number of arms.</summary>
    /// <param name="armCount">The number of arms.</param>
    public Ucb1(int armCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(armCount);
        _rewards = new double[armCount];
        _counts = new int[armCount];
    }

    /// <summary>Selects the arm to pull next: every unpulled arm once, then the highest index.</summary>
    /// <returns>The arm index.</returns>
    public int Select()
    {
        for (var arm = 0; arm < _counts.Length; arm++)
        {
            if (_counts[arm] == 0)
            {
                return arm;
            }
        }

        var bestArm = 0;
        var bestIndex = double.NegativeInfinity;
        var logarithm = Math.Log(_pulls);

        for (var arm = 0; arm < _counts.Length; arm++)
        {
            var mean = _rewards[arm] / _counts[arm];
            var index = mean + Math.Sqrt((2.0 * logarithm) / _counts[arm]);

            if (index > bestIndex)
            {
                bestIndex = index;
                bestArm = arm;
            }
        }

        return bestArm;
    }

    /// <summary>Records the reward of the last pulled arm.</summary>
    /// <param name="arm">The arm index.</param>
    /// <param name="reward">The observed reward.</param>
    public void Update(int arm, double reward)
    {
        _rewards[arm] += reward;
        _counts[arm]++;
        _pulls++;
    }

    /// <summary>The pull count of an arm.</summary>
    /// <param name="arm">The arm index.</param>
    /// <returns>The number of times the arm was pulled.</returns>
    public int Pulls(int arm) => _counts[arm];
}
