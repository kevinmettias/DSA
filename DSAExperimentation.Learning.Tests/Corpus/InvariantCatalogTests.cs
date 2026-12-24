using System.Numerics;

using DSAExperimentation.Domain.Mathematics.Algebra.EllipticCurves;
using DSAExperimentation.Domain.Mathematics.Algebra.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Harmonic;
using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Algebra.Modulus;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Domain.Mathematics.Category;
using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Learning.Corpus;

namespace DSAExperimentation.Learning.Tests.Corpus;

// The math problem corpus: what a public database says about an object is held against the engine that
// computes it, as a LeetCode harness holds a solution to the judge's answer.
public sealed class InvariantCatalogTests
{
    // The library's curves have the equation y^2 = x^3 + a x + b over a field with a prime number of
    // elements, 5 or more. The database has the other small fields too.
    private static readonly IsogenyClass[] OverPrimeFields =
        [.. InvariantCatalog.IsogenyClasses.Records.Where(record => record.FieldSize is 5 or 7 or 11 or 13)];

    public static TheoryData<string> CurveLabels => [.. OverPrimeFields.Select(record => record.Label)];

    public static TheoryData<string> SurfaceLabels => [.. InvariantCatalog.Surfaces.Records.Select(surface => surface.Label)];

    // Each file is what the sync writes for its records, so nobody edited one by hand unnoticed, and it
    // says where the records are from.
    [Fact]
    public void EveryFile_IsAsTheSyncWritesIt()
    {
        AssertAsWritten(InvariantCatalog.IsogenyClassesFile, InvariantCatalog.IsogenyClasses);
        AssertAsWritten(InvariantCatalog.GroupCharactersFile, InvariantCatalog.GroupCharacters);
        AssertAsWritten(InvariantCatalog.SurfacesFile, InvariantCatalog.Surfaces);
    }

    [Theory]
    [MemberData(nameof(CurveLabels))]
    public void EveryCurve_HasTheRecordedPoints(string label)
    {
        var record = OverPrimeFields.Single(candidate => candidate.Label == label);

        Assert.Equal(record.CurveCount, record.Curves.Count);

        foreach (var curve in record.Curves.Select(equation => CurveOf(equation, record.FieldSize)))
        {
            var trace = EllipticCurveZeta.FrobeniusTrace(curve);

            Assert.Equal(record.PointCounts[0], curve.Order());
            Assert.Equal([1, -trace, record.FieldSize], record.FrobeniusPolynomial);
            Assert.Equal(record.IsSupersingular, trace % record.FieldSize == 0);
            Assert.Equal(
                record.PointCounts.Select(count => (BigInteger)count),
                Enumerable.Range(1, record.PointCounts.Count).Select(degree => EllipticCurveZeta.PointCountOverExtension(curve, degree)));
        }
    }

    // Every curve over the field is one of the recorded ones after a change of coordinates, x to u^2 x and
    // y to u^3 y, and the recorded ones are different from each other.
    [Theory]
    [InlineData(5)]
    [InlineData(7)]
    [InlineData(11)]
    [InlineData(13)]
    public void TheRecordedCurves_AreAllThereAre(int prime)
    {
        var all = Enumerable.Range(0, prime * prime)
            .Select(index => (A: index / prime, B: index % prime))
            .Where(curve => ((4 * curve.A * curve.A * curve.A) + (27 * curve.B * curve.B)) % prime != 0)
            .ToLookup(curve => new EllipticCurve(prime, curve.A, curve.B).Order(), Simplest);

        var recorded = OverPrimeFields.Where(record => record.FieldSize == prime).ToArray();

        Assert.Equal(all.Select(group => (long)group.Key).Order(), recorded.Select(record => record.PointCounts[0]));
        Assert.All(recorded, record => Assert.Equal(
            all[(int)record.PointCounts[0]].Distinct().Order(),
            record.Curves.Select(equation => CurveOf(equation, prime)).Select(curve => Simplest((curve.A, curve.B))).Order()));

        (int A, int B) Simplest((int A, int B) curve) => Enumerable.Range(1, prime - 1)
            .Select(u => (Square: u * u % prime, curve.A, curve.B))
            .Select(change => (
                change.A * change.Square % prime * change.Square % prime,
                change.B * change.Square % prime * change.Square % prime * change.Square % prime))
            .Min();
    }

    // Over a field with few elements that are no prime number, and over those with 2 and 3, no engine counts
    // the points of a curve. There the recorded counts are held against the recorded polynomial.
    [Fact]
    public void ThePointCounts_FollowFromThePolynomial() => Assert.All(InvariantCatalog.IsogenyClasses.Records, record =>
    {
        var trace = -record.FrobeniusPolynomial[1];
        var (before, sum) = (2L, (long)trace);
        var size = 1L;

        foreach (var count in record.PointCounts)
        {
            size *= record.FieldSize;
            Assert.Equal(size + 1 - sum, count);
            (before, sum) = (sum, (trace * sum) - (record.FieldSize * before));
        }
    });

    // The characters of a cyclic group are the rows of the finite Fourier transform. The numbers are taken
    // in the field with 421 elements, where 2 generates the units, so that it holds a root of unity of
    // order 3, 4, 5 and 7.
    [Fact]
    public void TheCharactersOfCyclicGroups_AreTheRowsOfTheTransform()
    {
        AssertSameTable(FiniteFourier.CharacterTable<Additive<Three>, PrimeField<FourHundredTwentyOne>>(3, RootOfOrder(3)), "3.1");
        AssertSameTable(FiniteFourier.CharacterTable<Additive<Four>, PrimeField<FourHundredTwentyOne>>(4, RootOfOrder(4)), "4.1");
        AssertSameTable(FiniteFourier.CharacterTable<Additive<Five>, PrimeField<FourHundredTwentyOne>>(5, RootOfOrder(5)), "5.1");
        AssertSameTable(FiniteFourier.CharacterTable<Additive<Seven>, PrimeField<FourHundredTwentyOne>>(7, RootOfOrder(7)), "7.1");
    }

    [Theory]
    [InlineData("6.1", 3)]
    [InlineData("24.12", 4)]
    [InlineData("120.34", 5)]
    public void TheCharactersOfSymmetricGroups_AreThoseOfTheStripRule(string group, int size)
    {
        var partitions = SymmetricGroupCharacters.Partitions(size);

        AssertSameTable(
            [.. partitions.Select(shape => partitions.Select(cycles => Modulo(SymmetricGroupCharacters.Value(shape, cycles))).ToArray())],
            group);

        // The squares in a column add up to the order of the group over the size of the class.
        var rows = CharactersOf(group);
        var classSizes = Enumerable.Range(0, partitions.Count)
            .Select(column => rows[0].GroupOrder / rows.Sum(row => Integer(row.Values[column]) * Integer(row.Values[column])));

        Assert.Equal(CycleIndex.SymmetricGroup(size).TermCounts.Values.Select(count => (long)count).Order(), classSizes.Order());
    }

    // Counted in a field with p elements, a finite part of the homology whose order p divides shows twice:
    // in its own degree and in the next one.
    [Theory]
    [MemberData(nameof(SurfaceLabels))]
    public void EverySurface_HasTheRecordedHomology(string label)
    {
        var surface = SurfaceOf(label);
        var complex = FiniteSimplicialComplex.FromMaximalFaces([.. surface.Triangles.Select(triangle => triangle.ToArray())]);

        Assert.Equal(BettiNumbers(2), SimplicialHomology.BettiNumbers<Two>(complex));
        Assert.Equal(BettiNumbers(7), SimplicialHomology.BettiNumbers<Seven>(complex));

        IEnumerable<int> BettiNumbers(int prime) => surface.Homology.Select((group, degree) =>
            group.Rank + PartsDivisibleBy(prime, degree) + PartsDivisibleBy(prime, degree - 1));

        int PartsDivisibleBy(int prime, int degree) =>
            degree < 0 ? 0 : surface.Homology[degree].Torsion.Count(order => order % prime == 0);
    }

    [Theory]
    [MemberData(nameof(SurfaceLabels))]
    public void EverySurface_HasTheRecordedType(string label)
    {
        var record = SurfaceOf(label);
        var surface = new GluedTriangles([.. record.Triangles.Select(triangle => (triangle[0], triangle[1], triangle[2]))]);

        Assert.True(surface is { IsClosed: true, IsConnected: true });
        Assert.Equal((record.IsOrientable, record.Genus), (surface.IsOrientable, surface.Genus));
    }

    private static void AssertAsWritten<TRecord>(string fileName, InvariantSnapshot<TRecord> snapshot)
    {
        var text = File.ReadAllText(Path.Combine(Repository.Root(), SnapshotFile.RelativePath(fileName))).ReplaceLineEndings("\n");

        Assert.Equal(SnapshotFile.Render(snapshot), text);
        Assert.All(snapshot.Requests, request => Assert.StartsWith("https://", request, StringComparison.Ordinal));
        Assert.NotEmpty(snapshot.Requests);
        Assert.NotEmpty(snapshot.Source);
        Assert.StartsWith("CC BY", snapshot.License, StringComparison.Ordinal);
        Assert.NotEmpty(snapshot.Records);
    }

    // The database numbers the classes and the characters its own way, so the two tables are the same when
    // some order of the columns gives the same rows.
    private static void AssertSameTable(long[][] computed, string group)
    {
        var rows = CharactersOf(group);
        var recorded = rows.Select(row => row.Values.Select(value => ValueOf(value, row.RootOrder)).ToArray()).ToArray();
        var expected = recorded.Select(row => string.Join(' ', row)).Order(StringComparer.Ordinal).ToArray();

        Assert.Contains(
            OrdersOf([.. Enumerable.Range(0, computed.Length)]),
            order => computed.Select(row => string.Join(' ', order.Select(column => row[column])))
                .Order(StringComparer.Ordinal)
                .SequenceEqual(expected, StringComparer.Ordinal));
    }

    private static IEnumerable<int[]> OrdersOf(int[] items) => items.Length == 0
        ? [[]]
        : items.SelectMany(first => OrdersOf([.. items.Where(item => item != first)]).Select(rest => (int[])[first, .. rest]));

    private static GroupCharacter[] CharactersOf(string group) =>
        [.. InvariantCatalog.GroupCharacters.Records.Where(record => record.Group == group)];

    private static long ValueOf(IReadOnlyList<CyclotomicTerm> terms, int rootOrder) =>
        Modulo(terms.Sum(term => term.Coefficient * (long)BigInteger.ModPow(
            RootOfOrder(rootOrder),
            ((term.Power % rootOrder) + rootOrder) % rootOrder,
            FourHundredTwentyOne.Value)));

    private static long Integer(IReadOnlyList<CyclotomicTerm> terms) => terms.Sum(term =>
    {
        Assert.Equal(0, term.Power);
        return (long)term.Coefficient;
    });

    private static long RootOfOrder(int order) =>
        (long)BigInteger.ModPow(2, (FourHundredTwentyOne.Value - 1) / order, FourHundredTwentyOne.Value);

    private static long Modulo(long value) =>
        ((value % FourHundredTwentyOne.Value) + FourHundredTwentyOne.Value) % FourHundredTwentyOne.Value;

    private static TriangulatedSurface SurfaceOf(string label) =>
        InvariantCatalog.Surfaces.Records.Single(surface => surface.Label == label);

    private static EllipticCurve CurveOf(string equation, int prime)
    {
        var curve = CurveEquation.Parse(equation, prime);
        return new EllipticCurve(curve.Prime, curve.A, curve.B);
    }

    private interface IGroupOrder
    {
        static abstract int Value { get; }
    }

    private readonly struct Three : IGroupOrder
    {
        public static int Value => 3;
    }

    private readonly struct Four : IGroupOrder
    {
        public static int Value => 4;
    }

    private readonly struct Five : IGroupOrder
    {
        public static int Value => 5;
    }

    private readonly struct Additive<TOrder> : IAbelianGroup<int>
        where TOrder : struct, IGroupOrder
    {
        public static int Identity => 0;

        public static int Combine(int left, int right) => (left + right) % TOrder.Value;

        public static int Invert(int value) => (TOrder.Value - value) % TOrder.Value;
    }

    private readonly struct Two : IPrimeModulus
    {
        public static long Value => 2;
    }

    private readonly struct Seven : IPrimeModulus, IGroupOrder
    {
        public static long Value => 7;

        static int IGroupOrder.Value => 7;
    }

    private readonly struct FourHundredTwentyOne : IPrimeModulus
    {
        public static long Value => 421;
    }
}
