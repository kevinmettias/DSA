using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Relations.Graphs;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

// A triangular system is solved the same way over every arithmetic, wherever its matrix is kept and whatever says what is on
// its diagonal. Numbers are drawn, multiplied out and asked for again, so nothing is compared with a second solver.
public sealed class TriangularSystemTests
{
    private const int LargestSize = 7;
    private const int Repetitions = 60;
    private const long Prime = 101;

    [Fact]
    public void Solve_OverFractions_FindsTheNumbersThatWereMultipliedOut() =>
        FindsWhatWasMultipliedOut<Rational, FieldArithmetic<Rational, Rational>>(
            random => new Rational(random.Next(-9, 10), random.Next(1, 5)), Assert.Equal);

    [Fact]
    public void Solve_OverResidues_FindsTheNumbersThatWereMultipliedOut() =>
        FindsWhatWasMultipliedOut<long, ResidueArithmetic<Modulo101>>(random => random.Next((int)Prime), Assert.Equal);

    [Fact]
    public void Solve_OverRoundedNumbers_FindsThemUpToRounding() =>
        FindsWhatWasMultipliedOut<double, RoundedArithmetic<double>>(
            random => 1 + random.NextDouble(), (expected, found) => Assert.Equal(expected, found, 1e-9));

    // Two triangles in one table, as an elimination leaves them: the solver of one never looks at the other.
    [Fact]
    public void Solve_WithADiagonalOfOnes_ReadsNeitherTheDiagonalNorTheOtherSide()
    {
        var read = new RecordedWeights([]);
        double[] values = [1, 2, 3, 4];

        TriangularSystem<double, RoundedArithmetic<double>>.SolveLower(read, default(UnitDiagonal<double>), values);
        Assert.Equal([(1, 0), (2, 0), (2, 1), (3, 0), (3, 1), (3, 2)], read.Asked);

        read.Asked.Clear();
        TriangularSystem<double, RoundedArithmetic<double>>.SolveUpper(read, default(UnitDiagonal<double>), values);
        Assert.Equal([(2, 3), (1, 2), (1, 3), (0, 1), (0, 2), (0, 3)], read.Asked);
    }

    [Fact]
    public void Solve_NoEquations_AsksForNothing()
    {
        var read = new RecordedWeights([]);

        TriangularSystem<double, RoundedArithmetic<double>>.SolveLower(read, []);
        TriangularSystem<double, RoundedArithmetic<double>>.SolveUpper(read, []);

        Assert.Empty(read.Asked);
    }

    private static void FindsWhatWasMultipliedOut<Element, TArithmetic>(Func<Random, Element> number, Action<Element, Element> agree)
        where TArithmetic : struct, IEliminationArithmetic<Element>
    {
        var random = new Random(26);

        for (var repetition = 0; repetition < Repetitions; repetition++)
        {
            var size = random.Next(1, LargestSize + 1);
            var entries = new Element[size, size];

            foreach (var (row, column) in Cells(size))
            {
                do
                {
                    entries[row, column] = number(random);
                }
                while (row == column && TArithmetic.IsZero(entries[row, column]));
            }

            Element[] chosen = [.. Enumerable.Range(0, size).Select(_ => number(random))];
            var matrix = new ArrayWeights<Element>(entries);
            var turned = new TransposedWeights<Element, ArrayWeights<Element>>(matrix);

            // A leading part is a triangle of its own.
            for (var count = 1; count <= size; count++)
            {
                KeepsThePromise(matrix, chosen[..count]);
                KeepsThePromise(turned, chosen[..count]);
            }
        }

        void KeepsThePromise<TEntries>(TEntries entries, Element[] chosen)
            where TEntries : struct, IWeightMatrix<Element>
        {
            var lower = MultipliedOut<Element, TArithmetic, TEntries>(entries, chosen, (row, column) => column <= row);
            TriangularSystem<Element, TArithmetic>.SolveLower(entries, lower);
            Assert.All(chosen.Zip(lower), pair => agree(pair.First, pair.Second));

            var upper = MultipliedOut<Element, TArithmetic, TEntries>(entries, chosen, (row, column) => column >= row);
            TriangularSystem<Element, TArithmetic>.SolveUpper(entries, upper);
            Assert.All(chosen.Zip(upper), pair => agree(pair.First, pair.Second));
        }
    }

    // The arithmetic can only take away, so a sum is what is left after the negative of each number is taken.
    private static Element[] MultipliedOut<Element, TArithmetic, TEntries>(TEntries entries, Element[] chosen, Func<int, int, bool> isKept)
        where TArithmetic : struct, IEliminationArithmetic<Element>
        where TEntries : struct, IWeightMatrix<Element> =>
        [.. chosen.Select((_, row) => Enumerable.Range(0, chosen.Length).Where(column => isKept(row, column)).Aggregate(
            TArithmetic.Zero,
            (sum, column) => TArithmetic.TakeAway(
                sum, entries.Weight(row, column), TArithmetic.TakeAway(TArithmetic.Zero, TArithmetic.One, chosen[column]))))];

    private static IEnumerable<(int Row, int Column)> Cells(int size) =>
        Enumerable.Range(0, size).SelectMany(row => Enumerable.Range(0, size).Select(column => (row, column)));

    // Writes down which entries are asked for.
    private readonly struct RecordedWeights(List<(int From, int To)> asked) : IWeightMatrix<double>
    {
        public List<(int From, int To)> Asked => asked;

        public int SourceCount => 4;

        public int TargetCount => 4;

        public double Weight(int from, int to)
        {
            asked.Add((from, to));

            return 1;
        }
    }

    private readonly struct Modulo101 : IPrimeModulus
    {
        public static long Value => Prime;
    }
}
