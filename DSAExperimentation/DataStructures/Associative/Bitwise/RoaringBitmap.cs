using System.Collections;
namespace DSAExperimentation.DataStructures.Associative.Bitwise;

/// <summary>A Roaring-style bitmap of nonnegative 32-bit integers with 16-bit containers.</summary>
public sealed class RoaringBitmap
{
    private readonly Dictionary<int, BitArray> _containers = [];

    /// <summary>The number of set bits.</summary>
    public int Count { get; private set; }

    /// <summary>Adds a value.</summary>
    /// <param name="value">The nonnegative integer.</param>
    /// <returns>True when newly added.</returns>
    public bool Add(int value)
    {
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }

        var high = value >> 16;
        var low = value & 0xFFFF;

        if (!_containers.TryGetValue(high, out var container))
        {
            container = new BitArray(1 << 16);
            _containers[high] = container;
        }

        if (container[low])
        {
            return false;
        }

        container[low] = true;
        Count++;
        return true;
    }

    /// <summary>Tests membership.</summary>
    /// <param name="value">The nonnegative integer.</param>
    /// <returns>True when present.</returns>
    public bool Contains(int value) =>
        value >= 0
        && _containers.TryGetValue(value >> 16, out var container)
        && container[value & 0xFFFF];

    /// <summary>Removes a value.</summary>
    /// <param name="value">The nonnegative integer.</param>
    /// <returns>True when removed.</returns>
    public bool Remove(int value)
    {
        if (value < 0 || !_containers.TryGetValue(value >> 16, out var container))
        {
            return false;
        }

        var low = value & 0xFFFF;

        if (!container[low])
        {
            return false;
        }

        container[low] = false;
        Count--;

        if (container.Cast<bool>().All(bit => !bit))
        {
            _containers.Remove(value >> 16);
        }

        return true;
    }

    /// <summary>Returns the sorted set bits.</summary>
    /// <returns>The bitmap members.</returns>
    public IReadOnlyList<int> Values()
    {
        var values = new List<int>();

        foreach (var (high, container) in _containers.OrderBy(pair => pair.Key))
        {
            for (var low = 0; low < 1 << 16; low++)
            {
                if (container[low])
                {
                    values.Add((high << 16) | low);
                }
            }
        }

        return values;
    }

    /// <summary>Computes the union with another bitmap.</summary>
    /// <param name="other">The other bitmap.</param>
    /// <returns>A new bitmap holding either input's values.</returns>
    public RoaringBitmap Union(RoaringBitmap other)
    {
        ArgumentNullException.ThrowIfNull(other);
        var result = new RoaringBitmap();

        foreach (var value in Values())
        {
            result.Add(value);
        }

        foreach (var value in other.Values())
        {
            result.Add(value);
        }

        return result;
    }
}
