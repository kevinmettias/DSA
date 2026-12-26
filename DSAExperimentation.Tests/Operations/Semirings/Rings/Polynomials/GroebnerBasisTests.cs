using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Operations.Semirings.Rings.Polynomials;
using DSAExperimentation.Operations.Semirings.Rings.Residues;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Operations.Semirings.Rings.Polynomials;

public sealed class GroebnerBasisTests
{
    // Everything that the generators x² − y and xy − 1 generate has remainder 0, and 1 is not among it.
    [Fact]
    public void Compute_GivesDivisorsThatDecideMembership()
    {
        AssertDecides<long, PrimeField<ModFive>, LexicographicMonomials>(4, 1);
        AssertDecides<long, PrimeField<ModFive>, GradedLexicographicMonomials>(4, 1);
        AssertDecides<Rational, Rational, LexicographicMonomials>(-1, new Rational(1, 2));
        AssertDecides<Rational, Rational, GradedLexicographicMonomials>(-1, new Rational(1, 2));
    }

    // With x above y, the basis has one member in y alone: y³ − 1, since y³ = (x²)·y² = (xy)² = 1.
    [Fact]
    public void LexicographicOrder_EliminatesTheFirstVariable()
    {
        var basis = GroebnerBasis<Rational, Rational, LexicographicMonomials>.Compute(Generators<Rational, Rational>(-1));

        Assert.Contains(FreeModule<Monomial, Rational, Rational>.Sum((1, new(0, 3)), (-1, default)), basis);
        Assert.All(basis, divisor => Assert.True(divisor.Terms.Count > 0));
    }

    // Generators that have nothing in common but the constants generate everything.
    [Fact]
    public void GeneratorsWithoutACommonZero_GiveAConstant()
    {
        FormalSum<Monomial, Rational>[] generators =
        [
            FreeModule<Monomial, Rational, Rational>.Sum((3, new(1))),
            FreeModule<Monomial, Rational, Rational>.Sum((2, new(1)), (5, default)),
            FreeModule<Monomial, Rational, Rational>.Identity,
        ];
        var basis = GroebnerBasis<Rational, Rational, GradedLexicographicMonomials>.Compute(generators);

        Assert.Contains(FreeModule<Monomial, Rational, Rational>.Of(default), basis);
        Assert.Empty(GroebnerBasis<Rational, Rational, GradedLexicographicMonomials>.Reduce(
            FreeModule<Monomial, Rational, Rational>.Sum((7, new(2, 3)), (1, new(0, 1))), basis).Terms);
    }

    // Modulo y² − 1 the normal form of x + y² is x + 1: x cannot be reduced, but y² below it can.
    [Fact]
    public void Reduce_ReducesTheTermsBelowAnIrreducibleLeadingTerm() =>
        Assert.Equal(
            FreeModule<Monomial, long, PrimeField<ModFive>>.Sum((1, new(1)), (1, default)),
            GroebnerBasis<long, PrimeField<ModFive>, LexicographicMonomials>.Reduce(
                FreeModule<Monomial, long, PrimeField<ModFive>>.Sum((1, new(1)), (1, new(0, 2))),
                [FreeModule<Monomial, long, PrimeField<ModFive>>.Sum((1, new(0, 2)), (4, default))]));

    private static FormalSum<Monomial, Element>[] Generators<Element, TField>(Element minusOne)
        where TField : struct, IField<Element> =>
        [
            FreeModule<Monomial, Element, TField>.Sum((TField.One, new(2)), (minusOne, new(0, 1))),
            FreeModule<Monomial, Element, TField>.Sum((TField.One, new(1, 1)), (minusOne, default)),
        ];

    private static void AssertDecides<Element, TField, TOrder>(Element minusOne, Element factor)
        where TField : struct, IField<Element>
        where TOrder : struct, IMonomialOrder
    {
        var generators = Generators<Element, TField>(minusOne);
        var basis = GroebnerBasis<Element, TField, TOrder>.Compute(generators);
        var random = new Random(4);

        Assert.All(generators, generator => Assert.Empty(GroebnerBasis<Element, TField, TOrder>.Reduce(generator, basis).Terms));

        for (var trial = 0; trial < 40; trial++)
        {
            var member = generators.Select(generator => CommutativeMonoidAlgebra<Monomial, Element, Monomial, TField>.Multiply(generator, Any()))
                .Aggregate(FreeModule<Monomial, Element, TField>.Combine);

            Assert.Empty(GroebnerBasis<Element, TField, TOrder>.Reduce(member, basis).Terms);
            Assert.NotEmpty(GroebnerBasis<Element, TField, TOrder>.Reduce(
                FreeModule<Monomial, Element, TField>.Combine(member, FreeModule<Monomial, Element, TField>.Of(default)), basis).Terms);
        }

        FormalSum<Monomial, Element> Any() => FreeModule<Monomial, Element, TField>.Sum(Enumerable.Range(0, 3).Select(_ =>
            (random.Next(2) == 0 ? factor : minusOne, new Monomial(random.Next(3), random.Next(3)))));
    }

    private readonly struct ModFive : IPrimeModulus
    {
        public static long Value => 5;
    }
}
