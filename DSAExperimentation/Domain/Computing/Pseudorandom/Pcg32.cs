namespace DSAExperimentation.Domain.Computing.Pseudorandom;

// PCG32, the PCG family's 32-bit output permutation over a 64-bit LCG state: XSH-RR output.
/// <summary>The PCG32 deterministic 32-bit sequence generator with a selectable sequence stream.</summary>
public struct Pcg32
{
    private const ulong Multiplier = 6364136223846793005UL;
    private const double ValuesInAWord = 1.0 + uint.MaxValue;

    private ulong _state;
    private readonly ulong _increment;

    /// <summary>Creates a generator from a seed and a sequence selector.</summary>
    /// <param name="seed">The initial state contribution.</param>
    /// <param name="sequence">The stream selector; zero and one select different streams through the odd increment.</param>
    public Pcg32(ulong seed, ulong sequence = 0)
    {
        unchecked
        {
            _state = 0;
            _increment = (sequence << 1) | 1;
            NextUInt32();
            _state += seed;
            NextUInt32();
        }
    }

    /// <summary>Advances the state and returns the next 32-bit value.</summary>
    /// <returns>The XSH-RR output.</returns>
    public uint NextUInt32()
    {
        unchecked
        {
            var previous = _state;
            _state = (previous * Multiplier) + _increment;
            var shifted = (uint)(((previous >> 18) ^ previous) >> 27);
            var rotation = (int)(previous >> 59);
            return (shifted >> rotation) | (shifted << ((-rotation) & 31));
        }
    }

    /// <summary>Advances the state and returns the next value as a fraction.</summary>
    /// <returns>A multiple of 2 to the power -32, from 0 up to but not 1.</returns>
    public double NextFraction() => NextUInt32() / ValuesInAWord;
}
