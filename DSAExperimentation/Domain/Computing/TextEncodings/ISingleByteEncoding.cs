namespace DSAExperimentation.Domain.Computing.TextEncodings;

/// <summary>A code page of at most 256 characters, a byte each.</summary>
public interface ISingleByteEncoding
{
    /// <summary>Finds what a byte stands for.</summary>
    /// <param name="value">The byte.</param>
    /// <returns>The scalar value, or -1 when the page leaves the byte undefined.</returns>
    static abstract int ScalarOf(byte value);
}
