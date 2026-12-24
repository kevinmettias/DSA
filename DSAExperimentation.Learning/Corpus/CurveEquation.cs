using System.Globalization;
using System.Text.RegularExpressions;

namespace DSAExperimentation.Learning.Corpus;

// The equation y^2 = x^3 + a x + b over the field with a prime number of elements, 5 or more. Unlike the
// library's elliptic curves it may have a singular point, because the grader needs to count the points of
// such a curve too. The point at infinity is counted with the others.
internal readonly partial record struct CurveEquation(int Prime, int A, int B)
{
    private const int SmallestPrime = 5;

    // The points over the larger field are found by trying each of its elements.
    private const int LargestPrime = 97;

    internal bool IsSmooth => ((4 * A * A * A) + (27 * B * B)) % Prime != 0;

    // Reads LMFDB's way to write the equation, such as y^2=x^3+2*x+1.
    internal static CurveEquation Parse(string equation, int prime)
    {
        var match = Equation().Match(equation.Replace(" ", string.Empty, StringComparison.Ordinal));

        if (!match.Success)
        {
            throw new FormatException($"'{equation}' is no equation written as y^2=x^3+2*x+1.");
        }

        if (prime is < SmallestPrime or > LargestPrime || Enumerable.Range(2, prime - 2).Any(divisor => prime % divisor == 0))
        {
            throw new FormatException($"{prime} is no prime number from {SmallestPrime} to {LargestPrime}.");
        }

        var a = match.Groups["linear"].Success ? NumberIn(match.Groups["a"], absent: 1) : 0;

        return new(prime, a % prime, NumberIn(match.Groups["b"], absent: 0) % prime);
    }

    internal long PointsOverTheField() => PointsAmong([.. Enumerable.Range(0, Prime).Select(value => (value, 0))], root: 0);

    // The field with the square of the number of elements is made from the numbers u + v r, where the square
    // of r is a number that has no root among the primes' own.
    internal long PointsOverTheQuadraticExtension()
    {
        var prime = Prime;
        var squares = Enumerable.Range(0, prime).Select(value => value * value % prime).ToHashSet();
        var root = Enumerable.Range(2, prime - 2).First(value => !squares.Contains(value));

        return PointsAmong([.. Enumerable.Range(0, prime * prime).Select(index => (index / prime, index % prime))], root);
    }

    private static int NumberIn(Group group, int absent) =>
        group.Success ? int.Parse(group.Value, CultureInfo.InvariantCulture) : absent;

    private long PointsAmong((int U, int V)[] elements, int root)
    {
        var (prime, a, b) = this;
        var rootsOf = elements.CountBy(y => Times(y, y)).ToDictionary();

        return 1 + elements.Sum(x => (long)rootsOf.GetValueOrDefault(RightSide(x)));

        (int U, int V) RightSide((int U, int V) x)
        {
            var cube = Times(Times(x, x), x);
            return ((cube.U + (a * x.U) + b) % prime, (cube.V + (a * x.V)) % prime);
        }

        (int U, int V) Times((int U, int V) left, (int U, int V) right) => (
            ((left.U * right.U) + (left.V * right.V % prime * root)) % prime,
            ((left.U * right.V) + (left.V * right.U)) % prime);
    }

    [GeneratedRegex(@"^y\^2=x\^3(?<linear>\+((?<a>\d{1,6})\*)?x)?(\+(?<b>\d{1,6}))?$")]
    private static partial Regex Equation();
}
