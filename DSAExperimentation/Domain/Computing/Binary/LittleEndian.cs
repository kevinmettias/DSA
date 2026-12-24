namespace DSAExperimentation.Domain.Computing.Binary;

/// <summary>The least significant byte first.</summary>
public readonly struct LittleEndian : IByteOrder
{
    /// <inheritdoc/>
    public static int SignificanceAt(int place, int width) => place;
}
