using System.Globalization;

namespace DSAExperimentation.Benchmarks;

// FNV-1a over a canonical token stream. Written out rather than taken from System.HashCode because
// HashCode is seeded per process, and the fingerprint's whole purpose is to agree across the two
// processes that build the same workload (ARCHITECTURE 21.5): a hasher that changed with the process
// would report every class as process-dependent.
internal sealed class WorkloadHash
{
    private const ulong OffsetBasis = 14695981039346656037UL;
    private const ulong Prime = 1099511628211UL;
    private const int BitsPerByte = 8;
    private const int HexDigits = 16;

    private ulong _value = OffsetBasis;

    public string Text => _value.ToString($"x{HexDigits}", CultureInfo.InvariantCulture);

    // Every token states its length before its contents, so "ab" and "a" followed by "b" hash apart.
    public void Add(string text)
    {
        Add(text.Length);

        foreach (var character in text)
        {
            Add(character);
        }
    }

    public void Add(int number) => Add((ulong)(uint)number);

    public void Add(char character) => Add((ulong)character);

    private void Add(ulong number)
    {
        for (var byteIndex = 0; byteIndex < sizeof(ulong); byteIndex++)
        {
            _value ^= (byte)number;
            _value *= Prime;
            number >>= BitsPerByte;
        }
    }
}
