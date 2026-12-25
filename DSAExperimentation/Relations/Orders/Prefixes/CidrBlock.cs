namespace DSAExperimentation.Relations.Orders.Prefixes;

/// <summary>An IPv4 CIDR block.</summary>
/// <param name="Network">The network address as an unsigned integer.</param>
/// <param name="PrefixLength">The prefix length 0..32.</param>
public readonly record struct CidrBlock(uint Network, int PrefixLength)
{
    /// <summary>Parses dotted IPv4/prefix notation.</summary>
    /// <param name="notation">The CIDR text.</param>
    /// <returns>The block.</returns>
    public static CidrBlock Parse(string notation)
    {
        ArgumentNullException.ThrowIfNull(notation);
        var parts = notation.Split('/');

        if (parts.Length != 2 || !int.TryParse(parts[1], out var prefix) || prefix < 0 || prefix > 32)
        {
            throw new FormatException("Expected IPv4/prefix notation.");
        }

        var address = ParseAddress(parts[0]);
        var mask = prefix == 0 ? 0u : 0xFFFFFFFFu << (32 - prefix);
        return new CidrBlock(address & mask, prefix);
    }

    /// <summary>The subnet mask.</summary>
    public uint Mask => PrefixLength == 0 ? 0u : 0xFFFFFFFFu << (32 - PrefixLength);

    /// <summary>The broadcast address.</summary>
    public uint Broadcast => Network | ~Mask;

    /// <summary>Tests whether an IPv4 address lies in the block.</summary>
    /// <param name="address">The address as an unsigned integer.</param>
    /// <returns>True when contained.</returns>
    public bool Contains(uint address) => (address & Mask) == Network;

    /// <summary>Tests whether a dotted IPv4 address lies in the block.</summary>
    /// <param name="address">The dotted address.</param>
    /// <returns>True when contained.</returns>
    public bool Contains(string address) => Contains(ParseAddress(address));

    /// <summary>Parses dotted IPv4 notation into a 32-bit address.</summary>
    /// <param name="address">The dotted text.</param>
    /// <returns>The address.</returns>
    public static uint ParseAddress(string address)
    {
        ArgumentNullException.ThrowIfNull(address);
        var parts = address.Split('.');

        if (parts.Length != 4)
        {
            throw new FormatException("Expected dotted IPv4 notation.");
        }

        uint result = 0;

        foreach (var part in parts)
        {
            if (!byte.TryParse(part, out var octet))
            {
                throw new FormatException("Invalid IPv4 octet.");
            }

            result = (result << 8) | octet;
        }

        return result;
    }
}
