using DSAExperimentation.Algorithms.Graphs.Cuts;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Cuts;

public sealed class HypergraphBisectionTests
{
    // Two clusters of eight cells with one net between them, dealt out to the sides alternately.
    [Fact]
    public void TwoClusters_AreFound()
    {
        int[][] nets =
        [
            .. Enumerable.Range(0, 8).Select(cell => (int[])[cell, (cell + 1) % 8, (cell + 3) % 8]),
            .. Enumerable.Range(0, 8).Select(cell => (int[])[cell + 8, ((cell + 1) % 8) + 8, ((cell + 3) % 8) + 8]),
            [3, 12],
        ];
        var start = Enumerable.Range(0, 16).Select(cell => cell % 2 == 1).ToArray();

        var sides = HypergraphBisection.FiducciaMattheyses(Ones(16), nets, start, 8, 8);

        Assert.Equal(1, HypergraphBisection.CutSize(nets, sides));
        Assert.Single(sides[..8].Distinct());
    }

    // No split is worse than its start, all are in balance, and the best of ten starts is nearly always a smallest cut.
    [Fact]
    public void RandomNets_AreCutNearlyAsLittleAsPossible()
    {
        var random = new Random(82);
        var optimal = 0;
        for (var round = 0; round < 60; round++)
        {
            int[] sizes = [.. Enumerable.Range(0, 10).Select(_ => random.Next(1, 4))];
            int[][] nets = [.. Enumerable.Range(0, 14).Select(_ => Enumerable.Range(0, 10).OrderBy(_ => random.Next()).Take(random.Next(2, 5)).ToArray())];
            var (least, most) = ((sizes.Sum() / 2) - 1, (sizes.Sum() / 2) + 2);
            var balanced = Enumerable.Range(0, 1 << 10).Select(bits => Enumerable.Range(0, 10).Select(cell => (bits >> cell & 1) != 0).ToArray())
                .Where(sides => InBalance(sides)).ToArray();
            var best = int.MaxValue;

            for (var attempt = 0; attempt < 10; attempt++)
            {
                var start = balanced[random.Next(balanced.Length)];
                var sides = HypergraphBisection.FiducciaMattheyses(sizes, nets, start, least, most);

                Assert.True(InBalance(sides));
                Assert.True(HypergraphBisection.CutSize(nets, sides) <= HypergraphBisection.CutSize(nets, start));
                Assert.All(balanced.Where(other => other.Zip(sides).Count(pair => pair.First != pair.Second) == 1), other =>
                    Assert.True(HypergraphBisection.CutSize(nets, other) >= HypergraphBisection.CutSize(nets, sides)));
                best = Math.Min(best, HypergraphBisection.CutSize(nets, sides));
            }

            optimal += best == balanced.Min(sides => HypergraphBisection.CutSize(nets, sides)) ? 1 : 0;

            bool InBalance(bool[] sides) => sizes.Where((_, cell) => sides[cell]).Sum() is var second && second >= least && second <= most;
        }

        Assert.True(optimal >= 57, $"{optimal} of 60");
    }

    // An 8 by 8 grid of cells cannot be halved with fewer than 8 nets across.
    [Fact]
    public void AGrid_IsOftenHalvedStraight()
    {
        int[][] nets =
        [
            .. from cell in Enumerable.Range(0, 64) where cell % 8 < 7 select (int[])[cell, cell + 1],
            .. from cell in Enumerable.Range(0, 56) select (int[])[cell, cell + 8],
        ];
        var random = new Random(64);
        int[] cuts =
        [
            .. Enumerable.Range(0, 200).Select(_ =>
            {
                int[] order = [.. Enumerable.Range(0, 64).OrderBy(_ => random.Next())];
                return HypergraphBisection.CutSize(nets, HypergraphBisection.FiducciaMattheyses(Ones(64), nets, [.. order.Select(place => place < 32)], 31, 33));
            }),
        ];

        Assert.Equal(8, cuts.Min());
        Assert.InRange(cuts.Count(cut => cut == 8), 140, 200);
    }

    [Fact]
    public void AStartOutOfBalance_IsRefused() => Assert.Throws<ArgumentException>(
        () => HypergraphBisection.FiducciaMattheyses(Ones(4), [[0, 1]], [true, true, true, false], 2, 2));

    private static int[] Ones(int count) => [.. Enumerable.Repeat(1, count)];
}
