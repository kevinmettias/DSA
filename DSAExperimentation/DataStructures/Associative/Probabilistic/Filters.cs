using DSAExperimentation.DataStructures.Capabilities.Probabilistic;
using DSAExperimentation.Domain.Computing.Hashing;

namespace DSAExperimentation.DataStructures.Associative.Probabilistic;

/// <summary>A Bloom filter over a fixed bit array with double hashing.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public sealed class BloomFilter<TItem> : IMembershipFilter<TItem>
{
    private readonly bool[] _bits;
    private readonly int _hashCount;

    /// <summary>Builds a Bloom filter with the requested bit count and hash count.</summary>
    /// <param name="bitCount">The number of bits, positive.</param>
    /// <param name="hashCount">The number of probe functions, positive.</param>
    public BloomFilter(int bitCount, int hashCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bitCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(hashCount);
        _bits = new bool[bitCount];
        _hashCount = hashCount;
    }

    /// <summary>The number of bits in the filter.</summary>
    public int BitCount => _bits.Length;

    /// <inheritdoc/>
    public void Add(TItem item)
    {
        foreach (var position in Positions(item))
        {
            _bits[position] = true;
        }
    }

    /// <inheritdoc/>
    public bool MightContain(TItem item)
    {
        foreach (var position in Positions(item))
        {
            if (!_bits[position])
            {
                return false;
            }
        }

        return true;
    }

    private IEnumerable<int> Positions(TItem item)
    {
        var first = StableHash.Of(item);
        var second = StableHash.Secondary(item);

        for (var index = 0; index < _hashCount; index++)
        {
            yield return (int)((first + ((uint)index * second)) % (uint)_bits.Length);
        }
    }
}

/// <summary>A counting Bloom filter with integer bucket counters.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public sealed class CountingBloomFilter<TItem> : IMembershipFilter<TItem>
{
    private readonly int[] _counts;
    private readonly int _hashCount;

    /// <summary>Builds a counting Bloom filter.</summary>
    /// <param name="bucketCount">The number of buckets, positive.</param>
    /// <param name="hashCount">The number of probe functions, positive.</param>
    public CountingBloomFilter(int bucketCount, int hashCount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bucketCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(hashCount);
        _counts = new int[bucketCount];
        _hashCount = hashCount;
    }

    /// <summary>The number of buckets.</summary>
    public int BucketCount => _counts.Length;

    /// <inheritdoc/>
    public void Add(TItem item)
    {
        foreach (var position in Positions(item))
        {
            _counts[position]++;
        }
    }

    /// <inheritdoc/>
    public bool MightContain(TItem item)
    {
        foreach (var position in Positions(item))
        {
            if (_counts[position] == 0)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Removes one occurrence, decrementing positive buckets.</summary>
    /// <param name="item">The item to remove.</param>
    public void Remove(TItem item)
    {
        foreach (var position in Positions(item))
        {
            if (_counts[position] > 0)
            {
                _counts[position]--;
            }
        }
    }

    private IEnumerable<int> Positions(TItem item)
    {
        var first = StableHash.Of(item);
        var second = StableHash.Secondary(item);

        for (var index = 0; index < _hashCount; index++)
        {
            yield return (int)((first + ((uint)index * second)) % (uint)_counts.Length);
        }
    }
}

/// <summary>A small fixed-capacity cuckoo filter with two candidate buckets per fingerprint.</summary>
/// <typeparam name="TItem">The item type.</typeparam>
public sealed class CuckooFilter<TItem> : IMembershipFilter<TItem>
{
    private readonly uint[][] _buckets;
    private readonly int _slotsPerBucket;
    private readonly int _maxKicks;

    /// <summary>Builds a cuckoo filter.</summary>
    /// <param name="bucketCount">The number of buckets, positive.</param>
    /// <param name="slotsPerBucket">The slots per bucket, positive.</param>
    /// <param name="maxKicks">The maximum relocation kicks per insertion.</param>
    public CuckooFilter(int bucketCount, int slotsPerBucket = 2, int maxKicks = 32)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(bucketCount);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(slotsPerBucket);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxKicks);
        _buckets = new uint[bucketCount][];

        for (var index = 0; index < bucketCount; index++)
        {
            _buckets[index] = new uint[slotsPerBucket];
        }

        _slotsPerBucket = slotsPerBucket;
        _maxKicks = maxKicks;
    }

    /// <inheritdoc/>
    public void Add(TItem item)
    {
        var fingerprint = Fingerprint(item);
        var first = (int)(StableHash.Of(item) % (uint)_buckets.Length);
        var second = Alternate(first, fingerprint);

        if (InsertInto(first, fingerprint) || InsertInto(second, fingerprint))
        {
            return;
        }

        var current = first;

        for (var kick = 0; kick < _maxKicks; kick++)
        {
            var slot = (int)((StableHash.Of(item) + ((uint)kick * 31u)) % (uint)_slotsPerBucket);
            var displaced = _buckets[current][slot];
            _buckets[current][slot] = fingerprint;
            fingerprint = displaced;
            current = Alternate(current, fingerprint);

            if (InsertInto(current, fingerprint))
            {
                return;
            }
        }

        throw new InvalidOperationException("The cuckoo filter is full.");
    }

    /// <inheritdoc/>
    public bool MightContain(TItem item)
    {
        var fingerprint = Fingerprint(item);
        var first = (int)(StableHash.Of(item) % (uint)_buckets.Length);
        var second = Alternate(first, fingerprint);
        return Contains(first, fingerprint) || Contains(second, fingerprint);
    }

    private bool InsertInto(int bucket, uint fingerprint)
    {
        for (var slot = 0; slot < _slotsPerBucket; slot++)
        {
            if (_buckets[bucket][slot] == 0)
            {
                _buckets[bucket][slot] = fingerprint;
                return true;
            }
        }

        return false;
    }

    private bool Contains(int bucket, uint fingerprint)
    {
        for (var slot = 0; slot < _slotsPerBucket; slot++)
        {
            if (_buckets[bucket][slot] == fingerprint)
            {
                return true;
            }
        }

        return false;
    }

    private int Alternate(int index, uint fingerprint) =>
        (int)(((uint)index ^ StableHash.Of(fingerprint)) % (uint)_buckets.Length);

    private static uint Fingerprint(TItem item)
    {
        var hash = StableHash.Of(item);
        return hash == 0 ? 1u : hash;
    }
}
