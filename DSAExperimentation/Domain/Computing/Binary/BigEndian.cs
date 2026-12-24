namespace DSAExperimentation.Domain.Computing.Binary;

/// <summary>The most significant byte first, as a number is written and as network protocols send it.</summary>
public readonly struct BigEndian : IByteOrder
{
    /// <inheritdoc/>
    public static int SignificanceAt(int place, int width) => width - 1 - place;
}
