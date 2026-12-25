namespace DSAExperimentation.Transformations.Codes;

/// <summary>Dictionary, run-length, delta and varint columnar encodings.</summary>
public static class ColumnarEncodings
{
    /// <summary>Dictionary-encodes a sequence of values into dictionary and indices.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="values">The column values.</param>
    /// <returns>The dictionary and index sequence.</returns>
    public static (IReadOnlyList<T> Dictionary, int[] Indices) DictionaryEncode<T>(IReadOnlyList<T> values)
        where T : notnull
    {
        ArgumentNullException.ThrowIfNull(values);
        var dictionary = new List<T>();
        var map = new Dictionary<T, int>();
        var indices = new int[values.Count];

        for (var index = 0; index < values.Count; index++)
        {
            if (!map.TryGetValue(values[index], out var code))
            {
                code = dictionary.Count;
                dictionary.Add(values[index]);
                map[values[index]] = code;
            }

            indices[index] = code;
        }

        return (dictionary, indices);
    }

    /// <summary>Decodes dictionary-encoded values.</summary>
    /// <typeparam name="T">The value type.</typeparam>
    /// <param name="dictionary">The dictionary.</param>
    /// <param name="indices">The indices.</param>
    /// <returns>The decoded values.</returns>
    public static T[] DictionaryDecode<T>(IReadOnlyList<T> dictionary, IReadOnlyList<int> indices)
        where T : notnull
    {
        ArgumentNullException.ThrowIfNull(dictionary);
        ArgumentNullException.ThrowIfNull(indices);
        return [.. indices.Select(index => dictionary[index])];
    }

    /// <summary>Run-length encodes an integer column.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The runs as (value, count).</returns>
    public static IReadOnlyList<(int Value, int Count)> RunLengthEncode(IReadOnlyList<int> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Count == 0)
        {
            return [];
        }

        var runs = new List<(int Value, int Count)>();
        var current = values[0];
        var count = 1;

        for (var index = 1; index < values.Count; index++)
        {
            if (values[index] == current)
            {
                count++;
            }
            else
            {
                runs.Add((current, count));
                current = values[index];
                count = 1;
            }
        }

        runs.Add((current, count));
        return runs;
    }

    /// <summary>Decodes run-length pairs.</summary>
    /// <param name="runs">The runs.</param>
    /// <returns>The expanded values.</returns>
    public static int[] RunLengthDecode(IReadOnlyList<(int Value, int Count)> runs)
    {
        ArgumentNullException.ThrowIfNull(runs);
        var values = new List<int>();

        foreach (var (value, count) in runs)
        {
            for (var repeat = 0; repeat < count; repeat++)
            {
                values.Add(value);
            }
        }

        return [.. values];
    }

    /// <summary>Delta-encodes a sorted integer column.</summary>
    /// <param name="values">The sorted values.</param>
    /// <returns>The first value followed by adjacent deltas.</returns>
    public static int[] DeltaEncode(IReadOnlyList<int> values)
    {
        ArgumentNullException.ThrowIfNull(values);

        if (values.Count == 0)
        {
            return [];
        }

        var deltas = new int[values.Count];
        deltas[0] = values[0];

        for (var index = 1; index < values.Count; index++)
        {
            deltas[index] = values[index] - values[index - 1];
        }

        return deltas;
    }

    /// <summary>Decodes delta-encoded values.</summary>
    /// <param name="deltas">The delta sequence.</param>
    /// <returns>The reconstructed values.</returns>
    public static int[] DeltaDecode(IReadOnlyList<int> deltas)
    {
        ArgumentNullException.ThrowIfNull(deltas);

        if (deltas.Count == 0)
        {
            return [];
        }

        var values = new int[deltas.Count];
        values[0] = deltas[0];

        for (var index = 1; index < deltas.Count; index++)
        {
            values[index] = values[index - 1] + deltas[index];
        }

        return values;
    }

    /// <summary>Varint-encodes nonnegative integers in base-128</summary>
    /// <param name="values">The nonnegative integers.</param>
    /// <returns>The encoded bytes.</returns>
    public static byte[] VarintEncode(IReadOnlyList<int> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var bytes = new List<byte>();

        foreach (var value in values)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(values));
            }

            var remaining = (uint)value;

            while (remaining >= 128)
            {
                bytes.Add((byte)((remaining & 127) | 128));
                remaining >>= 7;
            }

            bytes.Add((byte)remaining);
        }

        return [.. bytes];
    }

    /// <summary>Decodes varint bytes.</summary>
    /// <param name="bytes">The encoded bytes.</param>
    /// <returns>The decoded nonnegative integers.</returns>
    public static int[] VarintDecode(IReadOnlyList<byte> bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        var values = new List<int>();
        var value = 0u;
        var shift = 0;

        foreach (var encoded in bytes)
        {
            value |= (uint)(encoded & 127) << shift;

            if ((encoded & 128) == 0)
            {
                values.Add((int)value);
                value = 0;
                shift = 0;
            }
            else
            {
                shift += 7;
            }
        }

        return [.. values];
    }
}
