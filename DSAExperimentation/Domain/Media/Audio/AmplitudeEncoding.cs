namespace DSAExperimentation.Domain.Media.Audio;

// Amplitude encodings of audio samples: signed 16-bit linear PCM, and the G.711 companding
// encodings mu-law and A-law as static conversion witnesses.
/// <summary>Signed 16-bit linear PCM conversion.</summary>
public static class LinearPcm
{
    /// <summary>Converts a normalized sample in [-1, 1] to signed 16-bit PCM, clipping outside the range.</summary>
    /// <param name="sample">The normalized sample.</param>
    /// <returns>The closest signed 16-bit sample.</returns>
    public static short FromNormalized(double sample)
    {
        var clipped = Math.Clamp(sample, -1.0, 1.0);
        return (short)Math.Round(clipped * short.MaxValue, MidpointRounding.AwayFromZero);
    }

    /// <summary>Converts a signed 16-bit PCM sample to the normalized interval [-1, 1].</summary>
    /// <param name="sample">The PCM sample.</param>
    /// <returns>The normalized sample.</returns>
    public static double ToNormalized(short sample) => sample / (double)short.MaxValue;
}

/// <summary>The G.711 mu-law companding encoding.</summary>
public static class MuLaw
{
    private const int Bias = 0x84;
    private const int Clip = 32635;

    /// <summary>Encodes a signed 16-bit sample to an 8-bit mu-law code.</summary>
    /// <param name="sample">The linear sample.</param>
    /// <returns>The mu-law code.</returns>
    public static byte Encode(short sample)
    {
        var sign = (sample >> 8) & 0x80;
        var magnitude = (int)sample;
        if (sign != 0)
        {
            magnitude = -magnitude;
        }

        magnitude = Math.Min(magnitude, Clip) + Bias;
        var exponent = 7;
        for (var mask = 0x4000; (magnitude & mask) == 0 && exponent > 0; exponent--, mask >>= 1)
        {
        }

        var mantissa = (magnitude >> (exponent + 3)) & 0x0F;
        return (byte)~(sign | (exponent << 4) | mantissa);
    }

    /// <summary>Decodes an 8-bit mu-law code to a signed 16-bit sample.</summary>
    /// <param name="code">The mu-law code.</param>
    /// <returns>The decoded linear sample.</returns>
    public static short Decode(byte code)
    {
        var value = ~code;
        var sign = value & 0x80;
        var exponent = (value >> 4) & 0x07;
        var mantissa = value & 0x0F;
        var magnitude = (((mantissa << 3) + Bias) << exponent) - Bias;
        return (short)(sign != 0 ? -magnitude : magnitude);
    }
}

/// <summary>The G.711 A-law companding encoding.</summary>
public static class ALaw
{
    private const int QuantMask = 0x0F;
    private const int SignBit = 0x80;
    private static readonly int[] SegmentEnds = [0x1F, 0x3F, 0x7F, 0xFF, 0x1FF, 0x3FF, 0x7FF, 0xFFF];

    /// <summary>Encodes a signed 16-bit sample to an 8-bit A-law code.</summary>
    /// <param name="sample">The linear sample.</param>
    /// <returns>The A-law code.</returns>
    public static byte Encode(short sample)
    {
        var value = (int)sample >> 3;
        int mask;
        if (value >= 0)
        {
            mask = 0xD5;
        }
        else
        {
            mask = 0x55;
            value = -value - 1;
        }

        var segment = SegmentOf(value);
        if (segment >= 8)
        {
            return (byte)(0x7F ^ mask);
        }

        var encoded = segment << 4;
        encoded |= segment < 2
            ? (value >> 1) & QuantMask
            : (value >> segment) & QuantMask;
        return (byte)(encoded ^ mask);
    }

    /// <summary>Decodes an 8-bit A-law code to a signed 16-bit sample.</summary>
    /// <param name="code">The A-law code.</param>
    /// <returns>The decoded linear sample.</returns>
    public static short Decode(byte code)
    {
        var value = code ^ 0x55;
        var magnitude = (value & QuantMask) << 4;
        var segment = (value & 0x70) >> 4;
        switch (segment)
        {
            case 0:
                magnitude += 8;
                break;
            case 1:
                magnitude += 0x108;
                break;
            default:
                magnitude += 0x108;
                magnitude <<= segment - 1;
                break;
        }

        return (short)((value & SignBit) != 0 ? magnitude : -magnitude);
    }

    private static int SegmentOf(int value)
    {
        for (var index = 0; index < SegmentEnds.Length; index++)
        {
            if (value <= SegmentEnds[index])
            {
                return index;
            }
        }

        return SegmentEnds.Length;
    }
}
