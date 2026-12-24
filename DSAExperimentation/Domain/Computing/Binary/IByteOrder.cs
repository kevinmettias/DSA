namespace DSAExperimentation.Domain.Computing.Binary;

// A number wider than a byte is stored a byte to an address, and which end comes first is a convention:
// the little end on x86 and most ARM systems, the big end in the Internet's protocols ("network order").
// Cohen's "On holy wars and a plea for peace" (1980) named the two after Swift's egg-breakers.
/// <summary>The order a number's bytes are stored in.</summary>
public interface IByteOrder
{
    /// <summary>Finds which byte of a number is stored at a place.</summary>
    /// <param name="place">The place, from 0 at the lowest address.</param>
    /// <param name="width">How many bytes the number has.</param>
    /// <returns>The byte's significance, 0 for the one that counts ones.</returns>
    static abstract int SignificanceAt(int place, int width);
}
