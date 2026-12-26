using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;
using DSAExperimentation.Transitions.Machines;
using DSAExperimentation.Values.Numbers.Fractions;
using static DSAExperimentation.Transitions.Machines.RingInstruction;
using Polynomials = DSAExperimentation.Operations.Modules.Free.CommutativeMonoidAlgebra<
    DSAExperimentation.Operations.Semirings.Rings.Polynomials.Monomial, DSAExperimentation.Values.Numbers.Fractions.Rational,
    DSAExperimentation.Operations.Semirings.Rings.Polynomials.Monomial, DSAExperimentation.Values.Numbers.Fractions.Rational>;
using PolynomialTerms = DSAExperimentation.Operations.Modules.Free.FreeModule<
    DSAExperimentation.Operations.Semirings.Rings.Polynomials.Monomial, DSAExperimentation.Values.Numbers.Fractions.Rational,
    DSAExperimentation.Values.Numbers.Fractions.Rational>;

namespace DSAExperimentation.Tests.Transitions.Machines;

public sealed class OrderedRingMachineTests
{
    // Halts on c = (register 0) + (register 1)i when z ← z² + c, from z = 0, leaves the disk |z|² ≤ 4, with the number of
    // rounds as the result. The points that stay for ever are the Mandelbrot set.
    private static readonly OrderedRingMachine Escape = new(10,
    [
        new Load(5, 1), new Load(6, 4),
        new Multiply(7, 2, 2), new Multiply(8, 3, 3), new Add(9, 7, 8), new Subtract(9, 6, 9), new JumpIfNegative(9, 15),
        new Multiply(3, 2, 3), new Add(3, 3, 3), new Add(3, 3, 1), new Subtract(2, 7, 8), new Add(2, 2, 0),
        new Add(4, 4, 5), new Jump(2), new Jump(14),
        new Halt(4),
    ]);

    // Halts on every number, with 1 when it is whole and 0 when it is not. No digits are looked at.
    private static readonly OrderedRingMachine IsWhole = new(4,
    [
        new Load(1, 1), new JumpIfNegative(0, 3), new Jump(4), new Subtract(0, 3, 0),
        new Subtract(0, 0, 1), new JumpIfNegative(0, 7), new Jump(4),
        new Add(0, 0, 1), new Subtract(2, 3, 0), new JumpIfNegative(2, 11), new Halt(1), new Halt(3),
    ]);

    [Theory]
    [InlineData(0, 1, 0, 1)]
    [InlineData(-1, 1, 0, 1)]
    [InlineData(-2, 1, 0, 1)]
    [InlineData(0, 1, 1, 1)]
    [InlineData(1, 4, 0, 1)]
    public void PointsOfTheMandelbrotSet_NeverEscape(int real, int realBelow, int imaginary, int imaginaryBelow) =>
        Assert.Null(Escape.Run([new Rational(real, realBelow), new Rational(imaginary, imaginaryBelow)], 130));

    // From c = 1: 0, 1, 2, 5. From c = −9/4 the first value is already outside.
    [Theory]
    [InlineData(1, 1, 0, 1, 3)]
    [InlineData(-9, 4, 0, 1, 1)]
    [InlineData(1, 1, 1, 1, 2)]
    [InlineData(1, 2, 0, 1, 5)]
    public void OtherPoints_EscapeAfterTheRoundsCountedByHand(int real, int realBelow, int imaginary, int imaginaryBelow, int rounds) =>
        Assert.Equal(rounds, Escape.Run([new Rational(real, realBelow), new Rational(imaginary, imaginaryBelow)], 200));

    [Theory]
    [InlineData(0, 1, true)]
    [InlineData(17, 1, true)]
    [InlineData(-4, 1, true)]
    [InlineData(35, 6, false)]
    [InlineData(-1, 1000, false)]
    public void WholeNumbers_AreRecognized(int numerator, int denominator, bool isWhole) =>
        Assert.Equal(isWhole ? 1 : 0, IsWhole.Run([new Rational(numerator, denominator)], 100));

    // The first ways out are |c|² > 4 and, for the others, |c² + c|² > 4.
    [Fact]
    public void TheEscapingPoints_AreGivenByPolynomials()
    {
        var paths = Escape.HaltingPaths(2, 33);
        var (a, b) = (PolynomialTerms.Of(Monomial.Variable(0)), PolynomialTerms.Of(Monomial.Variable(1)));
        var four = PolynomialTerms.Sum((4, Monomial.Identity));
        var first = Minus(four, Plus(Times(a, a), Times(b, b)));
        var (real, imaginary) = (Plus(Minus(Times(a, a), Times(b, b)), a), Plus(Plus(Times(a, b), Times(a, b)), b));
        var second = Minus(four, Plus(Times(real, real), Times(imaginary, imaginary)));

        Assert.Equal(2, paths.Count);
        var (late, early) = (paths.Single(path => path.Conditions.Count == 2), paths.Single(path => path.Conditions.Count == 1));
        Assert.Equal([(first, true)], early.Conditions);
        Assert.Equal([(first, false), (second, true)], late.Conditions);
        Assert.Equal(
            (PolynomialTerms.Sum((1, Monomial.Identity)), PolynomialTerms.Sum((2, Monomial.Identity))), (early.Output, late.Output));
    }

    // Every input that halts in time takes exactly one way, and gets the value of its polynomial there.
    [Fact]
    public void Ways_AgreeWithRuns()
    {
        var random = new Random(8);
        var halted = 0;
        for (var round = 0; round < 300; round++)
        {
            var program = Enumerable.Range(0, 9).Select(_ => Any()).Append(new Halt(0)).ToArray();
            var machine = new OrderedRingMachine(4, program);
            var paths = machine.HaltingPaths(2, 14);
            for (var trial = 0; trial < 6; trial++)
            {
                Rational[] inputs = [new(random.Next(-9, 10), random.Next(1, 5)), new(random.Next(-9, 10), random.Next(1, 5))];
                var result = machine.Run(inputs, 14);
                var taken = paths.Where(path => path.IsTakenBy(inputs)).ToArray();

                Assert.Equal(result is null ? 0 : 1, taken.Length);
                Assert.Equal(result, taken.Select(path => (Rational?)PolynomialValues<Rational, Rational>.At(path.Output, inputs)).FirstOrDefault());
                halted += taken.Length;
            }
        }

        Assert.InRange(halted, 600, 1_750);

        RingInstruction Any() => random.Next(6) switch
        {
            0 => new Load(random.Next(4), new Rational(random.Next(-3, 4), 2)),
            1 => new Add(random.Next(4), random.Next(4), random.Next(4)),
            2 => new Subtract(random.Next(4), random.Next(4), random.Next(4)),
            3 => new Multiply(random.Next(4), random.Next(4), random.Next(4)),
            _ => new JumpIfNegative(random.Next(4), random.Next(10)),
        };
    }

    [Fact]
    public void MoreInputsThanRegisters_AreRefused() =>
        Assert.Throws<ArgumentException>(() => new OrderedRingMachine(1, [new Halt(0)]).Run([1, 2], 5));

    private static FormalSum<Monomial, Rational> Plus(FormalSum<Monomial, Rational> left, FormalSum<Monomial, Rational> right) => Polynomials.Combine(left, right);

    private static FormalSum<Monomial, Rational> Minus(FormalSum<Monomial, Rational> left, FormalSum<Monomial, Rational> right) => Plus(left, Polynomials.Invert(right));

    private static FormalSum<Monomial, Rational> Times(FormalSum<Monomial, Rational> left, FormalSum<Monomial, Rational> right) => Polynomials.Multiply(left, right);
}
