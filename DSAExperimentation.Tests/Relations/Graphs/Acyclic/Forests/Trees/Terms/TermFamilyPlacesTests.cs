using System.Reflection;
using DSAExperimentation.Products.Places;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms.Typing;
using DSAExperimentation.Tests.Products.Places;
using DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms.Arithmetic;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// The places that the generator writes for a family: one for each case, and one for each parameter of a case.
public sealed class TermFamilyPlacesTests
{
    private static readonly ArithmeticExpression X = ArithmeticFormulas.X;
    private static readonly ArithmeticExpression Y = ArithmeticFormulas.Y;

    [Fact]
    public void Places_OfAFormula_KeepTheLaws()
    {
        IReadOnlyList<ArithmeticExpression> formulas = [X, Y, .. ArithmeticFormulas.WithOperations(1, X, Y), .. ArithmeticFormulas.WithOperations(2, X, Y)];
        var sums = formulas.OfType<ArithmeticExpression.Sum>().ToList();

        PlaceLaws.AssertAll(ArithmeticExpression.Places.Sum.Left, sums, [X, X * Y]);
        PlaceLaws.AssertAll(ArithmeticExpression.Places.Sum.Right, sums, [X, X * Y]);
        PlaceLaws.AssertAll(ArithmeticExpression.Places.Variable.Index, [new ArithmeticExpression.Variable(3)], [0, 1]);
        Assert.Equal(sums.Count, PlaceLaws.AssertAll(ArithmeticExpression.Places.Sum.Case, formulas, [new(X, Y), new(Y, Y)]));
    }

    // The left factor of the right part of a sum, in one formula that has it and one that does not.
    [Fact]
    public void Places_PutTogether_ReachIntoAFormula()
    {
        var place = ArithmeticExpression.Places.Sum.Case.Then(ArithmeticExpression.Places.Sum.Right)
            .Then(ArithmeticExpression.Places.Product.Case).Then(ArithmeticExpression.Places.Product.Left);

        Assert.Equal(X + (Y * Y), place.Replace(X + (X * Y), Y));
        Assert.Equal(X * (X * Y), place.Replace(X * (X * Y), Y));
        Assert.False(place.TryRead(X * (X * Y), out _));

        // Two leaves on the left of the sum, and four products on its right.
        Assert.Equal(8, PlaceLaws.AssertAll(place, ArithmeticFormulas.WithOperations(2, X, Y), [X, Y, X + Y]));
    }

    [Fact]
    public void Places_OfATypeInsideATerm_KeepTheLaws()
    {
        PolyType type = new PolyConstant("A");
        PolyTerm[] terms = [new PolyVar("x"), new PolyAbs("x", type, new PolyVar("x")), new PolyTypeApp(new PolyVar("x"), type)];

        Assert.Equal(1, PlaceLaws.AssertAll(
            PolyTerm.Places.PolyAbs.Case.Then(PolyTerm.Places.PolyAbs.ParameterType), terms, [type, new PolyArrow(type, type)]));
    }

    // Every family has them, and no parameter was left out.
    [Fact]
    public void Places_OfEveryFamily_CoverEveryParameterOfEveryCase()
    {
        var families = typeof(TermFamilyAttribute).Assembly.GetTypes()
            .Where(type => type.GetCustomAttribute<TermFamilyAttribute>() is not null).ToList();

        Assert.True(families.Count >= 11);
        foreach (var family in families)
        {
            var places = family.GetNestedType("Places")!;
            var cases = family.Assembly.GetTypes().Where(type => type.IsSubclassOf(family) && !type.IsAbstract).ToList();

            Assert.NotEmpty(cases);
            foreach (var one in cases)
            {
                var own = places.GetNestedType(one.Name)!;
                var parameters = one.GetConstructors().Single().GetParameters();

                Assert.Equal(typeof(OptionalPlace<,>).MakeGenericType(family, one), own.GetProperty("Case")!.PropertyType);
                Assert.Equal(
                    parameters.ToDictionary(parameter => parameter.Name!, parameter => typeof(Place<,>).MakeGenericType(one, parameter.ParameterType)),
                    own.GetProperties().Where(property => property.Name != "Case").ToDictionary(property => property.Name, property => property.PropertyType));
            }
        }
    }
}
