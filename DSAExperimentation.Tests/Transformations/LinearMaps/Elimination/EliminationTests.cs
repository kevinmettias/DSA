using System.Numerics;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;
using Complex = DSAExperimentation.Values.Numbers.ComplexNumbers.Complex;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Elimination;

// Every way to solve a system keeps the same promises, each over its own numbers.
public sealed class EliminationTests
{
    private const int Repetitions = 40;

    [Fact]
    public void Real_KeepsThePromises() =>
        KeepsThePromises<double, RealElimination>(random => random.Next(-9, 10), value => Math.Abs(value));

    [Fact]
    public void Complex_KeepsThePromises() =>
        KeepsThePromises<Complex, ComplexElimination>(random => new Complex(random.Next(-9, 10), random.Next(-9, 10)), value => value.Magnitude);

    [Fact]
    public void Exact_KeepsThePromises() =>
        KeepsThePromises<Rational, ExactElimination<Rational, Rational>>(
            random => new Rational(random.Next(-9, 10), random.Next(1, 5)), value => value == Rational.Identity ? 0.0 : 1.0);

    private static void KeepsThePromises<TNumber, TElimination>(Func<Random, TNumber> number, Func<TNumber, double> size)
        where TNumber : IAdditionOperators<TNumber, TNumber, TNumber>, ISubtractionOperators<TNumber, TNumber, TNumber>,
            IMultiplyOperators<TNumber, TNumber, TNumber>, IAdditiveIdentity<TNumber, TNumber>
        where TElimination : struct, IElimination<TNumber>
    {
        var random = new Random(26);
        for (var repetition = 0; repetition < Repetitions; repetition++)
        {
            var unknowns = random.Next(1, 6);
            var matrix = new TNumber[unknowns, unknowns];
            foreach (var (row, column) in Cells(unknowns))
            {
                matrix[row, column] = number(random);
            }

            TNumber[] chosen = [.. Enumerable.Range(0, unknowns).Select(_ => number(random))];
            if (TElimination.Solve(matrix, Applied(matrix, chosen)) is { } solution)
            {
                Assert.All(solution.Zip(chosen), pair => Assert.True(size(pair.First - pair.Second) <= 1e-9));
            }

            // An equation written twice leaves one unknown open.
            var doubled = Doubled(matrix, unknowns);
            Assert.Null(TElimination.Solve(doubled, Applied(doubled, [.. chosen, number(random)])));
        }

        Assert.Empty(TElimination.Solve(new TNumber[0, 0], [])!);
        Assert.Throws<ArgumentException>(() => TElimination.Solve(new TNumber[1, 2], [TNumber.AdditiveIdentity]));
    }

    private static IEnumerable<(int Row, int Column)> Cells(int size) =>
        Enumerable.Range(0, size).SelectMany(row => Enumerable.Range(0, size).Select(column => (row, column)));

    private static TNumber[] Applied<TNumber>(TNumber[,] matrix, TNumber[] vector)
        where TNumber : IAdditionOperators<TNumber, TNumber, TNumber>, IMultiplyOperators<TNumber, TNumber, TNumber>, IAdditiveIdentity<TNumber, TNumber> =>
        [.. Enumerable.Range(0, vector.Length).Select(row => Enumerable.Range(0, vector.Length)
            .Aggregate(TNumber.AdditiveIdentity, (sum, column) => sum + (matrix[row, column] * vector[column])))];

    // The matrix with its last row and its last column written twice.
    private static TNumber[,] Doubled<TNumber>(TNumber[,] matrix, int size)
    {
        var doubled = new TNumber[size + 1, size + 1];
        foreach (var (row, column) in Cells(size + 1))
        {
            doubled[row, column] = matrix[Math.Min(row, size - 1), Math.Min(column, size - 1)];
        }

        return doubled;
    }
}
