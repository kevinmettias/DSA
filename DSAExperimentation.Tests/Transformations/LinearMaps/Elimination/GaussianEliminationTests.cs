using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Tests.Transformations.LinearMaps.ChainComplexes.Fixtures;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Transformations.Permutations;
using DSAExperimentation.Values.Numbers;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

// The rows after Factor hold two factors, and multiplying them out must give back the matrix with its rows in the order
// returned. The entries are small, so that many of the matrices have fewer independent rows than rows, and of every shape.
public sealed class GaussianEliminationTests
{
    private const int Trials = 300;

    [Fact]
    public void Factor_Fractions_MultipliesBackToTheMatrix() =>
        AssertMultipliesBack<Rational, FieldArithmetic<Rational, Rational>>(entry => entry);

    [Fact]
    public void Factor_Residues_MultipliesBackToTheMatrix() =>
        AssertMultipliesBack<long, ResidueArithmetic<ModuloThree>>(entry => LeastResidueOfThree(entry));

    // One rounding to each operation, and with the largest pivot no multiplier is above 1.
    [Fact]
    public void Factor_RoundedNumbers_MultipliesBackWithinTheRounding()
    {
        var random = new Random(31);

        for (var trial = 0; trial < Trials; trial++)
        {
            const int Size = 12;
            var matrix = RandomRows(random, Size, Size, () => random.NextDouble() - 0.5);
            var (rows, echelon) = Factored<double, RoundedArithmetic<double>, LargestPivot<double>>(matrix, Size, default);
            var product = ProductOfFactors<double, RoundedArithmetic<double>>(rows, echelon);
            var largest = rows.SelectMany(row => row).Max(Math.Abs);

            Assert.Equal(Size, echelon.Rank);
            Assert.All(Enumerable.Range(1, Size - 1), row => Assert.All(rows[row][..row], multiplier => Assert.InRange(multiplier, -1.0, 1.0)));
            Assert.All(
                product.Zip(echelon.RowOrder, (row, original) => row.Zip(matrix[original])).SelectMany(pairs => pairs),
                pair => Assert.Equal(pair.Second, pair.First, 4 * Size * RoundingError.Unit<double>() * largest));
        }
    }

    [Fact]
    public void Factor_ExchangesRows_ReportsWhetherTheirNumberWasOdd()
    {
        var random = new Random(32);
        var odd = 0;

        for (var trial = 0; trial < Trials; trial++)
        {
            var matrix = RandomRows(random, 6, 6, () => (double)random.Next(-2, 3));
            var echelon = Factored<double, RoundedArithmetic<double>, LargestPivot<double>>(matrix, 6, default).Echelon;

            Assert.Equal(PermutationCycles.Sign(Permutation.FromImages([.. echelon.RowOrder])) == PermutationCycles.OddSign, echelon.IsOdd);
            odd += echelon.IsOdd ? 1 : 0;
        }

        Assert.InRange(odd, Trials / 4, 3 * Trials / 4);
    }

    // Entries past the given columns are changed like the others and never cleared: the right sides of equations.
    [Fact]
    public void Factor_FewerColumnsThanTheRowsHave_CarriesTheRestAlong()
    {
        Rational[][] rows = [[2, 4, 1, 0], [6, 5, 0, 1]];
        var echelon = GaussianElimination<Rational, FieldArithmetic<Rational, Rational>>.Factor(rows, 2, default(FirstPivot<Rational, FieldArithmetic<Rational, Rational>>));

        Assert.Equal([0, 1], echelon.Pivots);
        Assert.Equal([2, 4, 1, 0], rows[0]);
        Assert.Equal([3, -7, -3, 1], rows[1]);
    }

    // A matrix has one reduced echelon form, so the rows that did the clearing cannot show in it.
    [Fact]
    public void Reduce_WhicheverRowsWereChosen_GivesTheSameRows()
    {
        var random = new Random(33);

        for (var trial = 0; trial < Trials; trial++)
        {
            var columns = random.Next(1, 6);
            var matrix = RandomRows<Rational>(random, random.Next(1, 6), columns, () => random.Next(-2, 3));
            var first = Reduced<FirstPivot<Rational, FieldArithmetic<Rational, Rational>>>(matrix, columns);
            var last = Reduced<LastPivot>(matrix, columns);

            Assert.Equal(first.Pivots, last.Pivots);
            Assert.Equal(first.Rows, last.Rows);
            AssertIsReduced(first.Rows, first.Pivots);
        }
    }

    private static void AssertIsReduced(Rational[][] rows, IReadOnlyList<int> pivots)
    {
        for (var row = 0; row < rows.Length; row++)
        {
            var leading = Array.FindIndex(rows[row], entry => entry != 0);

            Assert.Equal(row < pivots.Count ? pivots[row] : -1, leading);
            Assert.All(Enumerable.Range(0, pivots.Count), pivot => Assert.Equal(pivot == row ? 1 : 0, rows[row][pivots[pivot]]));
        }
    }

    private static (Rational[][] Rows, IReadOnlyList<int> Pivots) Reduced<TPivot>(Rational[][] matrix, int columns)
        where TPivot : struct, IPivotRule<Rational>
    {
        var (rows, echelon) = Factored<Rational, FieldArithmetic<Rational, Rational>, TPivot>(matrix, columns, default);
        GaussianElimination<Rational, FieldArithmetic<Rational, Rational>>.Reduce(rows, echelon.Pivots);

        return (rows, echelon.Pivots);
    }

    private static void AssertMultipliesBack<Element, TArithmetic>(Func<int, Element> number)
        where TArithmetic : struct, IEliminationArithmetic<Element>
    {
        var random = new Random(30);
        var deficient = 0;

        for (var trial = 0; trial < Trials; trial++)
        {
            var (height, width) = (random.Next(1, 7), random.Next(1, 7));
            var matrix = RandomRows(random, height, width, () => number(random.Next(-1, 2)));
            var (rows, echelon) = Factored<Element, TArithmetic, FirstPivot<Element, TArithmetic>>(matrix, width, default);

            Assert.Equal(echelon.RowOrder.Select(row => matrix[row]), ProductOfFactors<Element, TArithmetic>(rows, echelon));
            deficient += echelon.Rank < Math.Min(height, width) ? 1 : 0;
        }

        Assert.InRange(deficient, Trials / 20, Trials);
    }

    private static (Element[][] Rows, RowEchelon Echelon) Factored<Element, TArithmetic, TPivot>(Element[][] matrix, int columns, TPivot rule)
        where TArithmetic : struct, IEliminationArithmetic<Element>
        where TPivot : struct, IPivotRule<Element>
    {
        Element[][] rows = [.. matrix.Select(row => (Element[])row.Clone())];

        return (rows, GaussianElimination<Element, TArithmetic>.Factor(rows, columns, rule));
    }

    // Row r of the product is row r of U and, for each pivot above it, the multiplier kept in the pivot's column times that
    // pivot's row of U, which starts at the pivot.
    private static Element[][] ProductOfFactors<Element, TArithmetic>(Element[][] rows, RowEchelon echelon)
        where TArithmetic : struct, IEliminationArithmetic<Element>
    {
        var width = rows[0].Length;

        return [.. Enumerable.Range(0, rows.Length).Select(row => Enumerable.Range(0, width).Select(column => Entry(row, column)).ToArray())];

        Element Entry(int row, int column)
        {
            var sum = Upper(row, column);

            for (var pivot = 0; pivot < Math.Min(row, echelon.Rank); pivot++)
            {
                sum = TArithmetic.TakeAway(sum, TArithmetic.TakeAway(TArithmetic.Zero, TArithmetic.One, rows[row][echelon.Pivots[pivot]]), Upper(pivot, column));
            }

            return sum;
        }

        Element Upper(int row, int column) =>
            row < echelon.Rank && column >= echelon.Pivots[row] ? rows[row][column] : TArithmetic.Zero;
    }

    private static Element[][] RandomRows<Element>(Random random, int height, int width, Func<Element> next) =>
        [.. Enumerable.Range(0, height).Select(_ => Enumerable.Range(0, width).Select(_ => next()).ToArray())];

    private static long LeastResidueOfThree(int value) => ((value % 3) + 3) % 3;

    private readonly struct LastPivot : IPivotRule<Rational>
    {
        public int? RowIn(Rational[][] rows, int from, int column) =>
            Array.FindLastIndex(rows, rows.Length - 1, rows.Length - from, row => row[column] != 0) is var row and >= 0 ? row : null;
    }
}
