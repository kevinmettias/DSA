using DSAExperimentation.Domain.Science.Chemistry;

namespace DSAExperimentation.Tests.Domain.Science.Chemistry;

// The counts are those of the chemical literature: benzene 2, naphthalene 3, anthracene 4, and buckminsterfullerene 12,500.
public sealed class KekuleStructuresTests
{
    [Fact]
    public void Count_OfBenzeneAndTheFusedRings_IsOneMoreForEachRing()
    {
        Assert.Equal(2, KekuleStructures.Count(6, KekuleStructures.Ring(6)));
        Assert.Equal([2, 3, 4, 5, 6], Enumerable.Range(1, 5).Select(rings => KekuleStructures.Count((4 * rings) + 2, KekuleStructures.FusedRings(rings))).ToArray());
    }

    // A ring of an odd number of atoms has no way to pair them, and so has a chain of an odd number.
    [Fact]
    public void Count_OfRingsAndChains_IsTwoForAnEvenRingAndOneForAnEvenChain()
    {
        Assert.Equal([0, 2, 0, 2, 0, 2], Enumerable.Range(3, 6).Select(size => KekuleStructures.Count(size, KekuleStructures.Ring(size))).ToArray());
        Assert.Equal([1, 0, 1, 0, 1], Enumerable.Range(2, 5).Select(size => KekuleStructures.Count(size, Chain(size))).ToArray());
        Assert.Equal(1, KekuleStructures.Count(0, []));
        Assert.Equal(0, KekuleStructures.Count(4, [(0, 1), (0, 2), (0, 3)]));
    }

    // The three structures of naphthalene put a double bond on the shared bond once and on the bond at the end of a row twice.
    [Fact]
    public void BondOrders_AreTheShareOfTheStructuresInWhichABondIsDouble()
    {
        Assert.All(KekuleStructures.BondOrders(6, KekuleStructures.Ring(6)), order => Assert.Equal(1.5, order, 12));

        var naphthalene = KekuleStructures.FusedRings(2);
        var orders = KekuleStructures.BondOrders(10, naphthalene);

        Assert.Equal(1 + (1 / 3.0), orders[Array.IndexOf(naphthalene, (2, 7))], 12);
        Assert.Equal(1 + (2 / 3.0), orders[Array.IndexOf(naphthalene, (0, 1))], 12);
        Assert.Equal(1 + (1 / 3.0), orders[Array.IndexOf(naphthalene, (1, 2))], 12);

        // Five of the eleven bonds are double in every structure, so the orders add up to eleven and five.
        Assert.Equal(16, orders.Sum(), 12);
        Assert.Equal(9, KekuleStructures.BondOrders(6, KekuleStructures.Ring(6)).Sum(), 12);
        Assert.Throws<ArgumentException>(() => KekuleStructures.BondOrders(5, KekuleStructures.Ring(5)));
    }

    [Fact]
    public void Count_OfAGraphThatIsNoMolecule_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => KekuleStructures.Count(2, [(0, 0)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => KekuleStructures.Count(2, [(0, 2)]));
        Assert.Throws<ArgumentException>(() => KekuleStructures.Count(4, [(0, 1), (1, 0)]));
        Assert.Throws<ArgumentOutOfRangeException>(() => KekuleStructures.Ring(2));
        Assert.Throws<ArgumentOutOfRangeException>(() => KekuleStructures.FusedRings(0));
    }

    private static (int First, int Second)[] Chain(int size) => [.. Enumerable.Range(0, size - 1).Select(atom => (atom, atom + 1))];

    // The carbon cage of sixty atoms is the truncated icosahedron, whose corners are the even permutations of the coordinates
    // below and whose edges join the corners closest to one another.
    [Fact]
    public void Count_OfTheCarbonCageOfSixtyAtoms_IsTwelveThousandFiveHundred()
    {
        var golden = (1 + Math.Sqrt(5)) / 2;
        double[][] corners =
        [
            .. new[] { new[] { 0, 1, 3 * golden }, [1, 2 + golden, 2 * golden], [golden, 2, (2 * golden) + 1] }
                .SelectMany(Signs).SelectMany(Turns).Distinct(Closely.Instance),
        ];
        (int First, int Second)[] bonds =
        [
            .. from first in Enumerable.Range(0, corners.Length)
               from second in Enumerable.Range(first + 1, corners.Length - first - 1)
               where Math.Abs(Squared(corners[first], corners[second]) - 4) < 1e-9
               select (first, second),
        ];

        Assert.Equal((60, 90), (corners.Length, bonds.Length));
        Assert.All(Enumerable.Range(0, 60), atom => Assert.Equal(3, bonds.Count(bond => bond.First == atom || bond.Second == atom)));
        Assert.Equal(12_500, KekuleStructures.Count(60, bonds));
    }

    private static IEnumerable<double[]> Signs(double[] corner) =>
        from x in new[] { 1, -1 } from y in new[] { 1, -1 } from z in new[] { 1, -1 }
        select new[] { x * corner[0], y * corner[1], z * corner[2] };

    private static IEnumerable<double[]> Turns(double[] corner) =>
        [corner, [corner[1], corner[2], corner[0]], [corner[2], corner[0], corner[1]]];

    private static double Squared(double[] first, double[] second) =>
        first.Zip(second, (own, other) => (own - other) * (own - other)).Sum();

    private sealed class Closely : IEqualityComparer<double[]>
    {
        public static readonly Closely Instance = new();

        public bool Equals(double[]? first, double[]? second) => first is not null && second is not null && Squared(first, second) < 1e-18;

        public int GetHashCode(double[] corner) => corner.Aggregate(0, (held, value) => HashCode.Combine(held, Math.Round(value, 6)));
    }
}
