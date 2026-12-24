using DSAExperimentation.Domain.Mathematics.Relation;

namespace DSAExperimentation.Tests.Domain.Mathematics.Relation;

public sealed class OrdinalWordTests
{
    private static readonly OrdinalWord Out = OrdinalWord.Letter(0);
    private static readonly OrdinalWord In = OrdinalWord.Letter(1);

    // The even and the odd numbers are two clubs of ω without a common element. On ω₁ two clubs always share a club.
    [Fact]
    public void TwoClubs_MayMissEachOtherOnlyBelowACountableEnd()
    {
        var pair = OrdinalWord.Concatenate(OrdinalWord.Letter(0b01), OrdinalWord.Letter(0b10));

        Assert.True(pair.Forever().IsClub(0) && pair.Forever().IsClub(1));
        Assert.False(pair.Forever().IsStationary(0) || pair.Forever().IsStationary(1));

        // On ω₁ the pairs start at every limit, so the first set is a club there and the second is not even closed.
        Assert.True(pair.Uncountably().IsClub(0) && pair.Uncountably().IsStationary(0));
        Assert.False(pair.Uncountably().IsClosed(1) || pair.Uncountably().IsStationary(1));
        Assert.True(pair.Uncountably().IsUnbounded(1));
    }

    // The limits below ω₁ are a club, and so are the limits of limits. The successors contain no club.
    [Fact]
    public void TheLimits_AreAClub()
    {
        var limits = OrdinalWord.Concatenate(OrdinalWord.Letter(0b001), OrdinalWord.Letter(0b010).Forever());
        var limitsOfLimits = OrdinalWord.Concatenate(OrdinalWord.Letter(0b101), OrdinalWord.Letter(0b010).Forever(), limits.Forever()).Uncountably();

        Assert.True(limitsOfLimits.IsClub(0) && limitsOfLimits.IsClub(2));
        Assert.True(limitsOfLimits.ContainsClub(0) && limitsOfLimits.ContainsClub(2));
        Assert.False(limitsOfLimits.ContainsClub(1) || limitsOfLimits.IsStationary(1) || limitsOfLimits.IsClosed(1));
    }

    // A block 0 1 1 1 ... is closed on its own, but once something follows it, its limit has to be in.
    [Fact]
    public void AMissingLimit_OpensASet()
    {
        var block = OrdinalWord.Concatenate(Out, In.Forever());

        Assert.True(block.IsClub(0));
        Assert.False(OrdinalWord.Concatenate(block, Out).IsClosed(0));
        Assert.True(OrdinalWord.Concatenate(block, In).IsClosed(0));
        Assert.False(block.Forever().IsClosed(0));
        Assert.True(block.Forever().IsUnbounded(0) && block.Forever().ContainsClub(0));
        Assert.True(OrdinalWord.Concatenate(In.Uncountably(), Out).IsClosed(1));
        Assert.False(OrdinalWord.Concatenate(In.Uncountably(), Out).IsClosed(0));
        Assert.Throws<InvalidOperationException>(() => OrdinalWord.Concatenate(block, In).IsClub(0));
    }

    // Words of length ω and ω², written out place by place. The place ω·a + b is the b-th of row a. Everything repeats
    // after a few places and after a few rows, so what goes on in a long stretch goes on forever.
    [Fact]
    public void RandomWords_ReadAsTheDefinitionsSay()
    {
        var random = new Random(194);
        var (clubs, open) = (0, 0);
        for (var round = 0; round < 3_000; round++)
        {
            bool[]?[] rows = [.. Enumerable.Range(0, random.Next(1, 5)).Select(_ => random.Next(2) == 0 ? Letters(random) : null)];
            bool[] single = Letters(random)[..1];
            var word = OrdinalWord.Concatenate([.. rows.Select(row => row is null ? Of(single) : Of(row).Forever())]).Forever();
            var places = Written(rows, single[0]);
            var isLong = rows.Any(row => row is not null);
            var isUnbounded = GoesOn(true);
            var isClosed = Enumerable.Range(1, places.Count - 1).All(row => !places[row - 1][50..].Contains(true) || places[row][0]);

            Assert.Equal(isUnbounded, word.IsUnbounded(0));
            Assert.Equal(isClosed, word.IsClosed(0));
            Assert.Equal(isUnbounded && isClosed, word.IsClub(0));
            Assert.Equal(!GoesOn(false), word.IsStationary(0));
            clubs += isUnbounded && isClosed ? 1 : 0;
            open += isClosed ? 0 : 1;

            bool GoesOn(bool isIn) => isLong
                ? places.TakeLast(rows.Length).Any(row => row.Contains(isIn))
                : places[0][50..].Contains(isIn);
        }

        Assert.InRange(clubs, 300, 2_700);
        Assert.InRange(open, 300, 2_700);
    }

    // The first hundred places of each row of eight copies. A null stands for one single letter.
    private static List<bool[]> Written(bool[]?[] parts, bool single)
    {
        var (rows, started) = (new List<bool[]>(), new List<bool>());
        if (parts.All(part => part is null))
        {
            return [[.. Enumerable.Repeat(single, 100)]];
        }

        foreach (var part in Enumerable.Repeat(parts, 8).SelectMany(copy => copy))
        {
            if (part is null)
            {
                started.Add(single);
                continue;
            }

            rows.Add([.. started.Concat(Enumerable.Range(0, 100).Select(place => part[place % part.Length])).Take(100)]);
            started = [];
        }

        return rows;
    }

    private static OrdinalWord Of(bool[] letters) => OrdinalWord.Concatenate([.. letters.Select(isIn => isIn ? In : Out)]);

    private static bool[] Letters(Random random) => [.. Enumerable.Range(0, random.Next(1, 4)).Select(_ => random.Next(2) == 0)];
}
