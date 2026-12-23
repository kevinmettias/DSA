namespace DSAExperimentation.Domain.Computing.Prediction;

/// <summary>A two-bit saturating-counter branch predictor.</summary>
public sealed class TwoBitPredictor
{
    private readonly int[][] _table;

    /// <summary>Creates a predictor with the given number of entries, each initially weakly not-taken.</summary>
    /// <param name="entries">The table size.</param>
    public TwoBitPredictor(int entries = 16)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(entries);
        _table = Enumerable.Range(0, entries).Select(_ => new[] { 1 }).ToArray();
    }

    /// <summary>Predicts taken when the counter is weak or strong taken.</summary>
    /// <param name="address">The branch address.</param>
    /// <returns>The predicted direction.</returns>
    public bool Predict(int address) => _table[Math.Abs(address) % _table.Length][0] >= 2;

    /// <summary>Updates the saturating counter on the observed outcome.</summary>
    /// <param name="address">The branch address.</param>
    /// <param name="taken">Whether the branch was taken.</param>
    public void Update(int address, bool taken)
    {
        var entry = _table[Math.Abs(address) % _table.Length];
        entry[0] = Math.Clamp(entry[0] + (taken ? 1 : -1), 0, 3);
    }
}

/// <summary>A gshare predictor XORing the branch address with global history.</summary>
public sealed class GSharePredictor
{
    private readonly TwoBitPredictor _table = new(16);
    private readonly int _historyBits;
    private int _history;

    /// <summary>Creates a gshare predictor with the given history width.</summary>
    /// <param name="historyBits">The number of global history bits.</param>
    public GSharePredictor(int historyBits = 4)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(historyBits);
        _historyBits = historyBits;
    }

    /// <summary>Predicts using address XOR history.</summary>
    /// <param name="address">The branch address.</param>
    /// <returns>The predicted direction.</returns>
    public bool Predict(int address) => _table.Predict(Index(address));

    /// <summary>Updates the predictor and shifts the outcome into global history.</summary>
    /// <param name="address">The branch address.</param>
    /// <param name="taken">Whether the branch was taken.</param>
    public void Update(int address, bool taken)
    {
        _table.Update(Index(address), taken);
        _history = ((_history << 1) | (taken ? 1 : 0)) & ((1 << _historyBits) - 1);
    }

    private int Index(int address) => (address ^ _history) & ((1 << _historyBits) - 1);
}

/// <summary>A single-perceptron branch predictor over global history.</summary>
public sealed class PerceptronPredictor
{
    private readonly int _historyBits;
    private readonly int[] _weights;
    private int _history;

    /// <summary>Creates a perceptron predictor with the given history width.</summary>
    /// <param name="historyBits">The global history width.</param>
    public PerceptronPredictor(int historyBits = 4)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(historyBits);
        _historyBits = historyBits;
        _weights = new int[historyBits + 1];
    }

    /// <summary>Predicts the sign of the weighted history sum.</summary>
    /// <returns>The predicted direction.</returns>
    public bool Predict() => Dot() >= 0;

    /// <summary>Trains the weights by a perceptron update when the prediction was wrong.</summary>
    /// <param name="taken">Whether the branch was taken.</param>
    public void Update(bool taken)
    {
        var prediction = Predict();
        if (prediction != taken)
        {
            var delta = taken ? 1 : -1;
            for (var index = 0; index < _historyBits; index++)
            {
                _weights[index] += (((_history >> index) & 1) == 1 ? 1 : -1) * delta;
            }

            _weights[_historyBits] += delta;
        }

        _history = ((_history << 1) | (taken ? 1 : 0)) & ((1 << _historyBits) - 1);
    }

    private int Dot()
    {
        var sum = _weights[_historyBits];
        for (var index = 0; index < _historyBits; index++)
        {
            sum += ((_history >> index) & 1) == 1 ? _weights[index] : -_weights[index];
        }

        return sum;
    }
}

/// <summary>A tournament predictor choosing between a local and a global predictor.</summary>
public sealed class TournamentPredictor
{
    private readonly TwoBitPredictor _local = new(16);
    private readonly GSharePredictor _global = new(4);
    private readonly int[] _chooser = [1, 1, 1, 1];

    /// <summary>Predicts with the currently preferred component.</summary>
    /// <param name="address">The branch address.</param>
    /// <returns>The predicted direction.</returns>
    public bool Predict(int address) => _chooser[Math.Abs(address) % _chooser.Length] >= 2
        ? _global.Predict(address)
        : _local.Predict(address);

    /// <summary>Updates both components and the chooser on their agreement.</summary>
    /// <param name="address">The branch address.</param>
    /// <param name="taken">Whether the branch was taken.</param>
    public void Update(int address, bool taken)
    {
        var localRight = _local.Predict(address) == taken;
        var globalRight = _global.Predict(address) == taken;
        _local.Update(address, taken);
        _global.Update(address, taken);
        if (localRight != globalRight)
        {
            var slot = Math.Abs(address) % _chooser.Length;
            _chooser[slot] = Math.Clamp(_chooser[slot] + (globalRight ? 1 : -1), 0, 3);
        }
    }
}
