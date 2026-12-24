using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;

namespace DSAExperimentation.Algorithms.Sequences.Filtering;

// Each value that comes out is a mix of the last values that went in and the last that came out. Without the
// second the filter forgets everything after as many samples as it has numbers; with it, a few numbers go a long way,
// but what comes out may feed on itself. The sums are kept in the transposed order, one delay for both.
/// <summary>A filter that mixes what went into it with what came out of it, one sample at a time.</summary>
public sealed class RecursiveFilter
{
    private readonly double[] _fromInputs;
    private readonly double[] _fromOutputs;
    private readonly double[] _delayed;

    /// <summary>Creates a filter: a₀·y(n) = Σ bₖ·x(n-k) - Σ aₖ·y(n-k), the second sum from k = 1.</summary>
    /// <param name="fromInputs">What the inputs count for, the newest first: b.</param>
    /// <param name="fromOutputs">What the outputs count for, the first being the new one's own: a. One number for a filter without memory of them.</param>
    /// <exception cref="ArgumentException">There are no numbers of a kind, or the new output counts for nothing.</exception>
    public RecursiveFilter(IReadOnlyList<double> fromInputs, IReadOnlyList<double> fromOutputs)
    {
        ArgumentNullException.ThrowIfNull(fromInputs);
        ArgumentNullException.ThrowIfNull(fromOutputs);

        if (fromInputs.Count == 0 || fromOutputs.Count == 0 || fromOutputs[0] == 0)
        {
            throw new ArgumentException("There must be numbers for both, and the new output must count.", nameof(fromOutputs));
        }

        var length = Math.Max(fromInputs.Count, fromOutputs.Count);
        _fromInputs = [.. fromInputs.Select(entry => entry / fromOutputs[0]), .. new double[length - fromInputs.Count]];
        _fromOutputs = [.. fromOutputs.Select(entry => entry / fromOutputs[0]), .. new double[length - fromOutputs.Count]];
        _delayed = new double[length];
    }

    /// <summary>Takes the next sample.</summary>
    /// <param name="sample">What goes in.</param>
    /// <returns>What comes out.</returns>
    public double Next(double sample)
    {
        var output = (_fromInputs[0] * sample) + _delayed[0];

        for (var index = 1; index < _fromInputs.Length; index++)
        {
            _delayed[index - 1] = _delayed[index] + (_fromInputs[index] * sample) - (_fromOutputs[index] * output);
        }

        return output;
    }

    /// <summary>Forgets all samples taken.</summary>
    public void Reset() => Array.Clear(_delayed);

    /// <summary>Reads what the filter makes of a steady wave.</summary>
    /// <param name="frequency">The wave's frequency as a part of the sample rate, up to a half.</param>
    /// <returns>How many times larger the wave comes out, and by how much later.</returns>
    public Complex Response(double frequency) => ZTransform.FrequencyResponse(_fromInputs, _fromOutputs, 2 * Math.PI * frequency);
}
