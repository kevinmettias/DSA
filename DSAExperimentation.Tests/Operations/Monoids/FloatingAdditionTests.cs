using DSAExperimentation.Algorithms.Sequences.Scans;
using DSAExperimentation.DataStructures.Capabilities.RangeQueries;
using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Rings;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;
using DSAExperimentation.Tests.Operations.Fixtures;
using DSAExperimentation.Values.Numbers;

namespace DSAExperimentation.Tests.Operations.Monoids;

// The law a sum of doubles has, on numbers that break the exact one: (0.1 + 0.2) + 0.3 is not 0.1 + (0.2 + 0.3). Every
// sum is compared with the one taken in fractions, so the bound is held against what was lost and not against another
// rounded sum. Whatever only groups the values its own way has the same bound: the trees, the scans and ExceptSelf.
public sealed partial class FloatingAdditionTests
{
    private const int Length = 40;
    private const int Seed = 2026;

    private static readonly double[] Decimals = [0.1, 0.2, 0.3, 0.7, 1.1];

    [Fact]
    public void Combine_OnOrdinaryDecimals_BreaksTheExactLaw()
    {
        var broken = Decimals
            .SelectMany(first => Decimals.SelectMany(second => Decimals.Select(third => (First: first, Second: second, Third: third))))
            .Where(terms => Sum(Sum(terms.First, terms.Second), terms.Third) != Sum(terms.First, Sum(terms.Second, terms.Third)));

        Assert.Contains((0.1, 0.2, 0.3), broken);
    }

    // The bound of the law itself: two groupings of n terms differ by at most 2γ times the sum of the sizes.
    [Fact]
    public void Combine_InEveryGroupingOfFiveTerms_StaysWithinTheBound()
    {
        var allowed = Bound(Decimals);

        foreach (var order in Orders(Decimals))
        {
            var exact = ExactSum(order);
            var sums = Groupings(order).ToList();

            Assert.Equal(14, sums.Count);
            Assert.All(sums, sum => Assert.InRange(ExactNumbers.Distance(ExactNumbers.Of(sum), exact), 0, allowed));
            Assert.InRange(sums.Max() - sums.Min(), 0, 2 * allowed);
        }
    }

    // A value a tree holds is combined anew from the two below it whenever one of them changes, so what earlier updates
    // rounded away is not still there after five hundred of them.
    [Fact]
    public void Combine_InEveryRangeStructure_StaysWithinTheBoundOfTheRange()
    {
        var random = new Random(Seed);
        var values = Enumerable.Range(0, Length).Select(_ => Draw(random)).ToArray();
        IPointAssignRangeQuery<double>[] structures =
        [
            new FoldedRange<double, FloatingAddition<double>>(values),
            new SegmentTree<double, FloatingAddition<double>>(values),
            new BottomUpSegmentTree<double, FloatingAddition<double>>(values),
        ];

        for (var update = 0; update < 500; update++)
        {
            var index = random.Next(Length);
            values[index] = Draw(random);
            Array.ForEach(structures, structure => structure.Update(index, values[index]));
        }

        for (var left = 0; left < Length; left++)
        {
            for (var right = left; right < Length; right++)
            {
                var range = values[left..(right + 1)];
                Assert.All(structures, structure => AssertWithinTheBound(range, structure.Query(left, right)));
            }
        }
    }

    [Fact]
    public void Combine_InTheScansAndExceptSelf_StaysWithinTheBoundOfTheTermsUsed()
    {
        var random = new Random(Seed);
        var values = Enumerable.Range(0, Length).Select(_ => Draw(random)).ToArray();
        var (upTo, before, from, others) = (new double[Length], new double[Length + 1], new double[Length + 1], new double[Length]);

        Scan.Inclusive<FloatingAddition<double>, double>(values, upTo);
        Scan.Exclusive<FloatingAddition<double>, double>(values, before);
        Scan.ExclusiveFromRight<FloatingAddition<double>, double>(values, from);
        ExceptSelf.Combine<FloatingAddition<double>, double>(values, others);

        for (var index = 0; index < Length; index++)
        {
            AssertWithinTheBound(values[..(index + 1)], upTo[index]);
            AssertWithinTheBound(values[..index], before[index]);
            AssertWithinTheBound(values[index..], from[index]);
            AssertWithinTheBound([.. values[..index], .. values[(index + 1)..]], others[index]);
        }
    }

    [Fact]
    public void CombineRoundoff_IsOneRounding_AndZeroForTheExactMonoids()
    {
        Assert.Equal(Math.ScaleB(1, -53), RoundoffOf<FloatingAddition<double>, double>());
        Assert.Equal(Math.ScaleB(1, -24), RoundoffOf<FloatingAddition<float>, float>());
        Assert.Equal(0, RoundoffOf<DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups.Addition<int>, int>());
        Assert.Equal(0, RoundoffOf<Maximum<double>, double>());
        Assert.Equal(0, RoundoffOf<Concatenation, string>());
    }

    private static double RoundoffOf<TMonoid, Element>()
        where TMonoid : struct, IRoundedMonoid<Element> => TMonoid.CombineRoundoff;

    private static double Sum(double left, double right) => FloatingAddition<double>.Combine(left, right);

    private static void AssertWithinTheBound(double[] terms, double found) =>
        Assert.InRange(ExactNumbers.Distance(ExactNumbers.Of(found), ExactSum(terms)), 0, Bound(terms));

    private static double Bound(double[] terms) =>
        RoundingError.Accumulated(RoundoffOf<FloatingAddition<double>, double>(), Math.Max(terms.Length - 1, 0)) * terms.Sum(Math.Abs);

    private static Rational ExactSum(IEnumerable<double> terms) =>
        terms.Select(ExactNumbers.Of).Aggregate(Rational.Identity, (sum, term) => sum + term);

    // Either sign, and sizes from a thousandth to a thousand, so that sums cancel and small terms meet large ones.
    private static double Draw(Random random) => (random.NextDouble() - 0.5) * Math.Pow(10, random.Next(-3, 4));

    private static IEnumerable<double> Groupings(double[] terms) =>
        terms.Length == 1 ? terms : Enumerable.Range(1, terms.Length - 1).SelectMany(cut => GroupingsCutAt(terms, cut));

    private static IEnumerable<double> GroupingsCutAt(double[] terms, int cut) =>
        Groupings(terms[..cut]).SelectMany(left => Groupings(terms[cut..]).Select(right => Sum(left, right)));

    private static IEnumerable<double[]> Orders(double[] terms) =>
        terms.Length == 0 ? [terms] : Enumerable.Range(0, terms.Length).SelectMany(index => OrdersBeginningAt(terms, index));

    private static IEnumerable<double[]> OrdersBeginningAt(double[] terms, int index) =>
        Orders([.. terms[..index], .. terms[(index + 1)..]]).Select(rest => (double[])[terms[index], .. rest]);
}
