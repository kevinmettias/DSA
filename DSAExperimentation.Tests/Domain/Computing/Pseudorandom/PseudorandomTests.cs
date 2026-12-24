using DSAExperimentation.Domain.Computing.Pseudorandom;

namespace DSAExperimentation.Tests.Domain.Computing.Pseudorandom;

// The deterministic pseudorandom sources: SplitMix64's known seed-0 output, PCG32's reference
// sequence for seed 42 and stream 54, and xoshiro256**'s reproducibility and seed separation.
public sealed class PseudorandomTests
{
    [Fact]
    public void SplitMix64_MatchesTheKnownSeedZeroSequence()
    {
        var generator = new SplitMix64(0);
        Assert.Equal(0xE220A8397B1DCDAFUL, generator.Next());
        Assert.Equal(0x6E789E6AA1B965F4UL, generator.Next());
    }

    [Fact]
    public void Pcg32_MatchesTheReferenceDemoSequence()
    {
        var generator = new Pcg32(42, 54);

        Assert.Equal(0xA15C02B7u, generator.NextUInt32());
        Assert.Equal(0x7B47F409u, generator.NextUInt32());
        Assert.Equal(0xBA1D3330u, generator.NextUInt32());
        Assert.Equal(0x83D2F293u, generator.NextUInt32());
        Assert.Equal(0xBFA4784Bu, generator.NextUInt32());
        Assert.Equal(0xCBED606Eu, generator.NextUInt32());
    }

    // The same words as above, as parts of 2³².
    [Fact]
    public void Pcg32_NextFractionIsTheWordAsAPartOfAllWords()
    {
        var generator = new Pcg32(42, 54);

        Assert.Equal(0xA15C02B7u / 4294967296.0, generator.NextFraction());
        Assert.Equal(0x7B47F409u / 4294967296.0, generator.NextFraction());
        Assert.Equal(0xBA1D3330u / 4294967296.0, generator.NextFraction());
    }

    [Fact]
    public void Xoshiro256StarStar_IsDeterministicAndSeedSeparated()
    {
        var first = new Xoshiro256StarStar(42);
        var second = new Xoshiro256StarStar(42);
        var other = new Xoshiro256StarStar(43);

        ulong[] drawn =
        [
            first.Next(),
            first.Next(),
            first.Next(),
            first.Next(),
        ];

        Assert.Equal(drawn[0], second.Next());
        Assert.Equal(drawn[1], second.Next());
        Assert.Equal(drawn[2], second.Next());
        Assert.Equal(drawn[3], second.Next());
        Assert.NotEqual(drawn[0], other.Next());
        Assert.Contains(drawn, value => value != 0);
    }
}
