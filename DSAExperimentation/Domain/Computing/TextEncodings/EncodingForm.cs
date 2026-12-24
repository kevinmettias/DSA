namespace DSAExperimentation.Domain.Computing.TextEncodings;

/// <summary>Unicode's encodings that a byte order mark tells apart.</summary>
public enum EncodingForm
{
    /// <summary>No mark: the text does not say.</summary>
    Unmarked,

    /// <summary>UTF-8, whose mark says only that, since it has no byte order.</summary>
    Utf8,

    /// <summary>UTF-16 with the least significant byte first.</summary>
    Utf16LittleEndian,

    /// <summary>UTF-16 with the most significant byte first.</summary>
    Utf16BigEndian,

    /// <summary>UTF-32 with the least significant byte first.</summary>
    Utf32LittleEndian,

    /// <summary>UTF-32 with the most significant byte first.</summary>
    Utf32BigEndian,
}
