using System.Numerics;

namespace DSAExperimentation.DataStructures.Associative.Bitwise;

/// <summary>A succinct bit vector with word-level rank and select support.</summary>
public sealed class RankSelectBitVector
{
    private readonly ulong[] _words;
    private readonly int[] _prefix;
    private readonly int _length;

    /// <summary>Builds a bit vector from bits indexed 0..n-1.</summary>
    /// <param name="bits">The bit values.</param>
    public RankSelectBitVector(IReadOnlyList<bool> bits)
    {
        ArgumentNullException.ThrowIfNull(bits);
        _length = bits.Count;
        _words = new ulong[(_length + 63) / 64];
        _prefix = new int[_words.Length + 1];

        for (var index = 0; index < _length; index++)
        {
            if (bits[index])
            {
                _words[index / 64] |= 1UL << (index % 64);
            }
        }

        for (var word = 0; word < _words.Length; word++)
        {
            _prefix[word + 1] = _prefix[word] + BitOperations.PopCount(_words[word]);
        }
    }

    /// <summary>The number of bits.</summary>
    public int Length => _length;

    /// <summary>The number of one bits in the prefix [0, position).</summary>
    /// <param name="position">The exclusive prefix boundary.</param>
    /// <returns>The count of ones.</returns>
    public int Rank1(int position)
    {
        if (position < 0 || position > _length)
        {
            throw new ArgumentOutOfRangeException(nameof(position));
        }

        var word = position / 64;
        var bit = position % 64;
        var count = _prefix[word];

        if (bit > 0 && word < _words.Length)
        {
            var mask = (1UL << bit) - 1;
            count += BitOperations.PopCount(_words[word] & mask);
        }

        return count;
    }

    /// <summary>The zero-based position of the k-th one bit (k is one-based).</summary>
    /// <param name="rank">The one-based select rank.</param>
    /// <returns>The bit position, or -1 when absent.</returns>
    public int Select1(int rank)
    {
        if (rank <= 0 || rank > _prefix[^1])
        {
            return -1;
        }

        var low = 0;
        var high = _words.Length;

        while (low < high)
        {
            var middle = (low + high) / 2;

            if (_prefix[middle + 1] < rank)
            {
                low = middle + 1;
            }
            else
            {
                high = middle;
            }
        }

        var remaining = rank - _prefix[low];
        var word = _words[low];

        for (var bit = 0; bit < 64; bit++)
        {
            if (((word >> bit) & 1UL) != 0 && --remaining == 0)
            {
                return (low * 64) + bit;
            }
        }

        return -1;
    }
}

/// <summary>A wavelet tree over a bounded integer sequence with rank and range-count queries.</summary>
public sealed class WaveletTree
{
    private readonly int _minimum;
    private readonly int _maximum;
    private readonly WaveletTree? _left;
    private readonly WaveletTree? _right;
    private readonly RankSelectBitVector _middleBits;
    private readonly int _leftSize;

    /// <summary>Builds a wavelet tree over values in [minimum, maximum].</summary>
    /// <param name="values">The sequence.</param>
    /// <param name="minimum">The minimum value.</param>
    /// <param name="maximum">The maximum value.</param>
    public WaveletTree(IReadOnlyList<int> values, int minimum, int maximum)
    {
        ArgumentNullException.ThrowIfNull(values);
        _minimum = minimum;
        _maximum = maximum;

        if (minimum == maximum || values.Count == 0)
        {
            _middleBits = new RankSelectBitVector(new bool[values.Count]);
            return;
        }

        var middle = minimum + ((maximum - minimum) / 2);
        var bits = values.Select(value => value > middle).ToArray();
        _middleBits = new RankSelectBitVector(bits);
        var leftValues = values.Where(value => value <= middle).ToArray();
        var rightValues = values.Where(value => value > middle).ToArray();
        _leftSize = leftValues.Length;

        if (leftValues.Length > 0)
        {
            _left = new WaveletTree(leftValues, minimum, middle);
        }

        if (rightValues.Length > 0)
        {
            _right = new WaveletTree(rightValues, middle + 1, maximum);
        }
    }

    /// <summary>Counts values strictly less than upper in the half-open range [left, right).</summary>
    /// <param name="left">The inclusive start position.</param>
    /// <param name="right">The exclusive end position.</param>
    /// <param name="upper">The strict upper bound.</param>
    /// <returns>The count of values below upper.</returns>
    public int CountLessThan(int left, int right, int upper)
    {
        if (left >= right || upper <= _minimum)
        {
            return 0;
        }

        if (upper > _maximum)
        {
            return right - left;
        }

        if (_minimum == _maximum)
        {
            return 0;
        }

        var middle = _minimum + ((_maximum - _minimum) / 2);
        var leftOnesBefore = _middleBits.Rank1(left);
        var leftOnesWithin = _middleBits.Rank1(right) - leftOnesBefore;
        var leftZeros = (right - left) - leftOnesWithin;
        var leftZeroStart = left - _middleBits.Rank1(left);
        var rightZeroStart = right - _middleBits.Rank1(right);

        if (upper <= middle + 1)
        {
            return _left?.CountLessThan(leftZeroStart, rightZeroStart, upper) ?? 0;
        }

        return leftZeros
            + (_right?.CountLessThan(leftOnesBefore, leftOnesBefore + leftOnesWithin, upper) ?? 0);
    }
}
