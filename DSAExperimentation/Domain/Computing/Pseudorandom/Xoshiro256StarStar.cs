namespace DSAExperimentation.Domain.Computing.Pseudorandom;

// Xoshiro256**, the 256-bit linear-generator family's star-star output scrambler: rotl(s1 * 5, 7) * 9
// over a xorshift/rotate state transition. Seeded through SplitMix64 so nearby seeds start apart.
/// <summary>The xoshiro256** deterministic 64-bit sequence generator.</summary>
public struct Xoshiro256StarStar
{
    private ulong _first;
    private ulong _second;
    private ulong _third;
    private ulong _fourth;

    /// <summary>Creates a generator from a seed expanded by SplitMix64.</summary>
    /// <param name="seed">The initial seed.</param>
    public Xoshiro256StarStar(ulong seed)
    {
        var mixer = new SplitMix64(seed);
        _first = mixer.Next();
        _second = mixer.Next();
        _third = mixer.Next();
        _fourth = mixer.Next();

        if ((_first | _second | _third | _fourth) == 0)
        {
            _fourth = 1;
        }
    }

    /// <summary>Advances the state and returns the next 64-bit value.</summary>
    /// <returns>The mixed output.</returns>
    public ulong Next()
    {
        unchecked
        {
            var result = RotateLeft(_second * 5, 7) * 9;
            var shifted = _second << 17;
            _third ^= _first;
            _fourth ^= _second;
            _second ^= _third;
            _first ^= _fourth;
            _third ^= shifted;
            _fourth = RotateLeft(_fourth, 45);
            return result;
        }
    }

    private static ulong RotateLeft(ulong value, int count) => (value << count) | (value >> (64 - count));
}
