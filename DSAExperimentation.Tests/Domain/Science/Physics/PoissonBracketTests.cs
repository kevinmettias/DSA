using DSAExperimentation.Domain.Science.Physics;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Transformations.RealFunctions.Smooth;
using DSAExperimentation.Values.Numbers.DualNumbers;

namespace DSAExperimentation.Tests.Domain.Science.Physics;

public sealed class PoissonBracketTests
{
    private static readonly ArithmeticExpression Q = new ArithmeticExpression.Variable(0);
    private static readonly ArithmeticExpression P = new ArithmeticExpression.Variable(1);

    // {q, p} = 1, {q²p, qp³} = 2qp·3qp² − q²·p³ = 5q²p³, and a function has the bracket 0 with itself.
    [Fact]
    public void Bracket_OfPolynomials_HasTheKnownValues()
    {
        SmoothFormula first = Q * Q * P;
        SmoothFormula second = Q * P * P * P;

        Assert.Equal(1, SymplecticModels.PoissonBracket(new SmoothFormula(Q), new SmoothFormula(P)).ValueAt(0.5, 0.3));
        Assert.Equal(5 * 4 * 27, SymplecticModels.PoissonBracket(first, second).ValueAt(2, 3));
        Assert.Equal(-5 * 4 * 27, SymplecticModels.PoissonBracket(second, first).ValueAt(2, 3));
        Assert.Equal(0, SymplecticModels.PoissonBracket(first, first).ValueAt(2, 3));
    }

    // {f,{g,h}} + {g,{h,f}} + {h,{f,g}} = 0. The inner brackets are differentiated in turn, so this uses second derivatives.
    [Theory]
    [InlineData(0.5, 0.3)]
    [InlineData(-1.7, 2.2)]
    public void Bracket_KeepsJacobisIdentity(double q, double p)
    {
        SmoothFormula f = Q * Q * P;
        SmoothFormula g = Q * P * P * P;
        var h = default(Wave);
        var terms = new[]
        {
            SymplecticModels.PoissonBracket(f, SymplecticModels.PoissonBracket(g, h)).ValueAt(q, p),
            SymplecticModels.PoissonBracket(g, SymplecticModels.PoissonBracket(h, f)).ValueAt(q, p),
            SymplecticModels.PoissonBracket(h, SymplecticModels.PoissonBracket(f, g)).ValueAt(q, p),
        };

        Assert.True(terms.Max(Math.Abs) > 0.1);
        Assert.Equal(0, terms.Sum(), 1e-13 * terms.Max(Math.Abs));
    }

    // An observable that has the bracket 0 with the energy does not change along the motion. For two springs of one kind the
    // energy is such a one of itself, and the place is not.
    [Fact]
    public void Bracket_WithTheEnergy_IsHowFastAnObservableChanges()
    {
        SmoothFormula energy = ((Q * Q) + (P * P)) / new ArithmeticExpression.Constant(2);

        Assert.Equal(0.3, SymplecticModels.PoissonBracket(new SmoothFormula(Q), energy).ValueAt(0.5, 0.3), 15);
        Assert.Equal(-0.5, SymplecticModels.PoissonBracket(new SmoothFormula(P), energy).ValueAt(0.5, 0.3), 15);
    }

    // sin(q·p) + e^q.
    private readonly struct Wave : ISmoothFunction
    {
        public TNumber At<TNumber>(ReadOnlySpan<TNumber> point)
            where TNumber : struct, ISmoothNumber<TNumber> => TNumber.Sin(point[0] * point[1]) + TNumber.Exp(point[0]);
    }
}
