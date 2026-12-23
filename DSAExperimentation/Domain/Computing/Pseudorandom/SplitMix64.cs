namespace DSAExperimentation.Domain.Computing.Pseudorandom;

// SplitMix64, the 64-bit mixing generator used to seed the xoshiro family: each call adds the golden
// gamma and applies the Stafford variant 13 finalizer. It is a deterministic sequence generator, not
// a cryptographic primitive.
/// <summary>The SplitMix64 deterministic 64-bit sequence generator.</summary>
public struct SplitMix64
{
    private const ulong Gamma = 0x9E3779B97F4A7C15UL;
    private const ulong FirstMix = 0xBF58476D1CE4E5B9UL;
    private const ulong SecondMix = 0x94D049BB133111EBUL;

    private ulong _state;

    /// <summary>Creates a generator starting from the given seed.</summary>
    /// <param name="seed">The initial state.</param>
    public SplitMix64(ulong seed)
    {
        _state = seed;
    }

    /// <summary>Advances the state and returns the next 64-bit value.</summary>
    /// <returns>The mixed output.</returns>
    public ulong Next()
    {
        unchecked
        {
            _state += Gamma;
            var value = _state;
            value = (value ^ (value >> 30)) * FirstMix;
            value = (value ^ (value >> 27)) * SecondMix;
            return value ^ (value >> 31);
        }
    }
}
