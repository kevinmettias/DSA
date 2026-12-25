using DSAExperimentation.Relations.Constraints.Linear;
using DSAExperimentation.Transformations.LinearMaps.Elimination;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Relations.Constraints.Linear;

public sealed class QuadraticProgramTests
{
    // Nocedal and Wright, example 16.4: the point nearest to (1, 5/2) in a polygon is (7/5, 17/10), on its first edge.
    [Fact]
    public void Minimize_ReproducesThePublishedExample()
    {
        var optimum = QuadraticProgram.Minimize(
            [[2, 0], [0, 2]], [-2, -5], [[-1, 2], [1, 2], [1, -2], [-1, 0], [0, -1]], [2, 6, 2, 0, 0])!;

        Assert.Equal([new Rational(7, 5), new Rational(17, 10)], optimum.Point);
        Assert.Equal([new Rational(4, 5), 0, 0, 0, 0], optimum.Multipliers);
        Assert.Equal(new Rational(4, 5) - new Rational(29, 4), optimum.Value);
    }

    [Fact]
    public void Minimize_WithoutBindingConstraintsIsTheVertexOfTheParabola()
    {
        var optimum = QuadraticProgram.Minimize([[2, 1], [1, 2]], [-3, -3], [[1, 1]], [5])!;

        Assert.Equal([1, 1], optimum.Point);
        Assert.Equal([0], optimum.Multipliers);
    }

    [Fact]
    public void Minimize_FindsNothingWhereTheConstraintsContradict()
    {
        Assert.Null(QuadraticProgram.Minimize([[1]], [0], [[1], [-1]], [1, -2]));
        Assert.Null(QuadraticProgram.Minimize([[1, 0], [0, 1]], [0, 0], [[-1, 0], [0, -1], [1, 1]], [-1, -1, 1]));
    }

    [Fact]
    public void Minimize_RefusesAFormThatIsNotStrictlyConvex()
    {
        Assert.Throws<ArgumentException>(() => QuadraticProgram.Minimize([[1, 1], [1, 1]], [0, 0], [], []));
        Assert.Throws<ArgumentException>(() => QuadraticProgram.Minimize([[1, 1], [0, 1]], [0, 0], [], []));
        Assert.Throws<ArgumentException>(() => QuadraticProgram.Minimize([[-1]], [0], [], []));
    }

    // Trying every set of constraints as equations finds the same point, or none when there is none.
    [Fact]
    public void Minimize_AgreesWithTryingEverySetOfConstraints()
    {
        var random = new Random(41);
        var (solved, empty) = (0, 0);

        for (var trial = 0; trial < 250; trial++)
        {
            var size = random.Next(1, 4);
            Rational[][] root = [.. Enumerable.Range(0, size).Select(_ => Entries(random, size))];
            Rational[][] form = [.. Enumerable.Range(0, size).Select(row => Enumerable.Range(0, size)
                .Select(column => Dot(root[row], root[column]) + (row == column ? 1 : 0)).ToArray())];
            Rational[][] constraints = [.. Enumerable.Range(0, random.Next(0, 6)).Select(_ => Entries(random, size))];
            var (linear, bounds) = (Entries(random, size), Entries(random, constraints.Length));
            var expected = ByEverySet(form, linear, constraints, bounds);
            var actual = QuadraticProgram.Minimize(form, linear, constraints, bounds);

            Assert.Equal(expected, actual?.Point);
            if (actual is null)
            {
                empty++;
                continue;
            }

            solved++;
            Assert.All(actual.Multipliers, multiplier => Assert.True(multiplier.Sign >= 0));
            Assert.All(Enumerable.Range(0, size), variable => Assert.Equal(
                Rational.Identity,
                Dot(form[variable], actual.Point) + linear[variable]
                    + Dot([.. constraints.Select(row => row[variable])], actual.Multipliers)));
            Assert.All(constraints.Zip(bounds).Zip(actual.Multipliers), row => Assert.Equal(
                0, ((row.First.Second - Dot(row.First.First, actual.Point)) * row.Second).Sign));
        }

        Assert.True(solved > 100);
        Assert.True(empty > 10);
    }

    private static Rational[]? ByEverySet(Rational[][] form, Rational[] linear, Rational[][] constraints, Rational[] bounds)
    {
        var size = linear.Length;
        Rational[]? best = null;
        var least = Rational.Identity;

        for (var set = 0; set < 1 << bounds.Length; set++)
        {
            var chosen = Enumerable.Range(0, bounds.Length).Where(index => (set & (1 << index)) != 0).ToArray();
            Rational[][] rows =
            [
                .. form.Select((row, variable) => (Rational[])[.. row, .. chosen.Select(index => constraints[index][variable])]),
                .. chosen.Select(index => (Rational[])[.. constraints[index], .. Enumerable.Repeat(Rational.Identity, chosen.Length)]),
            ];
            var solution = FieldElimination<Rational, Rational>.Solve(
                rows, [.. linear.Select(entry => -entry), .. chosen.Select(index => bounds[index])], size + chosen.Length);

            if (solution is null || constraints.Where((row, index) => Dot(row, solution[..size]) > bounds[index]).Any())
            {
                continue;
            }

            var value = Dot(solution[..size], [.. form.Select(row => Dot(row, solution[..size]))]) * new Rational(1, 2) + Dot(linear, solution[..size]);
            if (best is null || value < least)
            {
                (best, least) = (solution[..size], value);
            }
        }

        return best;
    }

    private static Rational[] Entries(Random random, int count) => [.. Enumerable.Range(0, count).Select(_ => (Rational)random.Next(-3, 4))];

    private static Rational Dot(Rational[] left, Rational[] right) =>
        left.Zip(right, (first, second) => first * second).Aggregate(Rational.Identity, (sum, term) => sum + term);
}
