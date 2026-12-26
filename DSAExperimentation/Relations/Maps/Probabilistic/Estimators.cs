using System.Numerics;
using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.Relations.Maps.Probabilistic;

/// <summary>A HyperLogLog cardinality estimator with m power-of-two registers.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public sealed class HyperLogLog<TItem> : ICardinalityEstimator<TItem>
{
    private readonly int[] _registers;
    private readonly int _registerBits;

    /// <summary>Builds a HyperLogLog estimator with the given register count.</summary>
    /// <param name="registerCount">A power of two, at least 16.</param>
    public HyperLogLog(int registerCount = 64)
    {
        if (registerCount < 16 || (registerCount & (registerCount - 1)) != 0)
        {
            throw new ArgumentOutOfRangeException(nameof(registerCount));
        }

        _registers = new int[registerCount];
        _registerBits = BitOperations.TrailingZeroCount((uint)registerCount);
    }

    /// <inheritdoc/>
    public long Estimate
    {
        get
        {
            var m = _registers.Length;
            var zeros = _registers.Count(register => register == 0);

            if (zeros > 0)
            {
                return (long)Math.Round(m * Math.Log((double)m / zeros));
            }

            var alpha = 0.7213 / (1.0 + (1.079 / m));
            var sum = _registers.Sum(register => Math.Pow(2.0, -register));
            return (long)Math.Round(alpha * m * m / sum);
        }
    }

    /// <inheritdoc/>
    public void Add(TItem item)
    {
        var hash = StableHash.Of(item);
        var index = (int)(hash >> (32 - _registerBits));
        var remaining = hash << _registerBits;
        var rank = remaining == 0 ? 32 - _registerBits : BitOperations.LeadingZeroCount(remaining) + 1;
        _registers[index] = Math.Max(_registers[index], Math.Min(rank, 32 - _registerBits));
    }
}
