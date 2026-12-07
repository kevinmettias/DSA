using DSAExperimentation.Domain.Computing.Binary;

namespace DSAExperimentation.Tests.Domain.Computing.Binary;

// Rank and select held to bit-by-bit definitions over random words and the edge words: rank at every
// position counts the set bits below it; select at every rank below the popcount finds that set bit and
// answers 64 at the popcount; and the deposit form and the clearing form answer alike, so the processor
// a test runs on cannot hide a difference between them.
public sealed class RankSelectTests
{
    private const int Seed = 2026;
    private const int Words = 400;

    [Fact]
    public void RankBelow_CountsTheSetBitsBelowEveryPosition()
    {
        foreach (var word in SampleWords())
        {
            for (var position = 0; position < 64; position++)
            {
                var expected = Enumerable.Range(0, position).Count(bit => ((word >> bit) & 1) != 0);

                Assert.Equal(expected, RankSelect.RankBelow(word, position));
            }
        }
    }

    [Fact]
    public void Select_FindsTheSetBitOfEveryRank_AndBothFormsAgree()
    {
        foreach (var word in SampleWords())
        {
            var setBits = Enumerable.Range(0, 64).Where(bit => ((word >> bit) & 1) != 0).ToArray();

            for (var rank = 0; rank < setBits.Length; rank++)
            {
                Assert.Equal(setBits[rank], RankSelect.Select(word, rank));
                Assert.Equal(setBits[rank], RankSelect.SelectByClearing(word, rank));
            }

            if (setBits.Length < 64)
            {
                Assert.Equal(RankSelect.NoBit, RankSelect.Select(word, setBits.Length));
                Assert.Equal(RankSelect.NoBit, RankSelect.SelectByClearing(word, setBits.Length));
            }
        }
    }

    // Random words of every density, and the edge words.
    private static IEnumerable<ulong> SampleWords()
    {
        yield return 0;
        yield return ulong.MaxValue;
        yield return 1;
        yield return 1UL << 63;

        var random = new Random(Seed);

        for (var word = 0; word < Words; word++)
        {
            var bits = (ulong)random.NextInt64() ^ ((ulong)random.Next() << 33);
            var density = random.Next(4);

            for (var thin = 0; thin < density; thin++)
            {
                bits &= (ulong)random.NextInt64() | (1UL << 63);
            }

            yield return bits;
        }
    }
}
