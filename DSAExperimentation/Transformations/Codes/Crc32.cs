namespace DSAExperimentation.Transformations.Codes;

/// <summary>CRC-32 (IEEE reflected polynomial) over bytes and text.</summary>
public static class Crc32
{
    /// <summary>Computes the standard CRC-32 checksum.</summary>
    /// <param name="data">The bytes.</param>
    /// <returns>The unsigned 32-bit checksum.</returns>
    public static uint Compute(ReadOnlySpan<byte> data)
    {
        var crc = 0xFFFFFFFFu;

        foreach (var value in data)
        {
            crc ^= value;

            for (var bit = 0; bit < 8; bit++)
            {
                crc = (crc & 1u) != 0 ? (crc >> 1) ^ 0xEDB88320u : crc >> 1;
            }
        }

        return ~crc;
    }

    /// <summary>Computes CRC-32 over UTF-8 text.</summary>
    /// <param name="text">The text.</param>
    /// <returns>The checksum.</returns>
    public static uint Compute(string text) => Compute(System.Text.Encoding.UTF8.GetBytes(text));
}
