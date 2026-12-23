using System.Security.Cryptography;

namespace DSAExperimentation.Mechanisms.Storage;

/// <summary>An in-memory content-addressed blob store keyed by SHA-256 digest.</summary>
public sealed class ContentAddressedStore
{
    private readonly Dictionary<string, byte[]> _blobs = new(StringComparer.Ordinal);

    /// <summary>Stores bytes under their SHA-256 digest and returns that digest.</summary>
    /// <param name="content">The bytes to store.</param>
    /// <returns>The lowercase hexadecimal digest.</returns>
    public string Put(ReadOnlySpan<byte> content)
    {
        var digest = Convert.ToHexStringLower(SHA256.HashData(content));
        if (!_blobs.ContainsKey(digest))
        {
            _blobs[digest] = content.ToArray();
        }

        return digest;
    }

    /// <summary>Retrieves bytes by digest and verifies their integrity.</summary>
    /// <param name="digest">The hexadecimal SHA-256 digest.</param>
    /// <param name="content">The stored bytes when found and intact.</param>
    /// <returns>True when the blob exists and matches its digest.</returns>
    public bool TryGet(string digest, out byte[]? content)
    {
        ArgumentNullException.ThrowIfNull(digest);
        if (!_blobs.TryGetValue(digest, out var stored))
        {
            content = null;
            return false;
        }

        var actual = Convert.ToHexStringLower(SHA256.HashData(stored));
        if (!string.Equals(actual, digest, StringComparison.Ordinal))
        {
            content = null;
            return false;
        }

        content = (byte[])stored.Clone();
        return true;
    }

    /// <summary>Gets the number of distinct stored blobs.</summary>
    public int Count => _blobs.Count;
}
