using System.Numerics;
using System.Reflection;
using DSAExperimentation.Operations.Modules;
using DSAExperimentation.Operations.Modules.Algebras;
using DSAExperimentation.Operations.Modules.Free;
using DSAExperimentation.Operations.Monoids;
using DSAExperimentation.Operations.Monoids.Groups;
using DSAExperimentation.Operations.Semirings;
using DSAExperimentation.Operations.Semirings.Rings;
using DSAExperimentation.Operations.Semirings.Rings.Fields;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;
using DSAExperimentation.Transformations.LinearMaps;
using DSAExperimentation.Transformations.LinearMaps.Unitary;
using DSAExperimentation.Values.Numbers.Fractions;

namespace DSAExperimentation.Tests.Architecture;

// A type over floating-point numbers that claims an exact law claims something false, unless its operation only chooses.
// Nothing else would notice: such a type compiles into every structure that relies on the law and answers a little wrong,
// or altogether wrong where a yes or no hangs on it. So every type of the library that claims a semigroup or a semiring,
// the two heads of the exact contracts, is found here by what it is built from.
public sealed class ExactLawClaimTests
{
    // Known to be false, and open: a vector space and a C*-algebra are stated over a field and a ring, and neither
    // contract has a rounded form yet. No structure that relies on an exact law takes them.
    private static readonly Type[] KnownFalse =
        [typeof(ComplexField), typeof(ComplexNumbersCStar), typeof(ComplexPairCStar), typeof(QubitVectorSpace)];

    // These give back one of their arguments, so nothing is ever rounded.
    private static readonly Type[] OnlyChoose = [typeof(MaxMin<>), typeof(Maximum<>), typeof(Minimum<>), typeof(RangeAssignMaxOperation<>)];

    // Over more than one type: these take their laws from the exact algebra they are given, and round only if it does.
    private static readonly Type[] TakeTheirLaws =
    [
        typeof(CommutativeMonoidAlgebra<,,,>),
        typeof(ConvolutionMonoid<,>),
        typeof(DirectProduct<,,,>),
        typeof(FieldArithmetic<,>),
        typeof(Fraction<,>),
        typeof(FreeModule<,,>),
        typeof(GaussianExtension<,>),
        typeof(GrothendieckGroup<,>),
        typeof(GroupAlgebra<,,,>),
        typeof(IntegerArithmetic<,>),
        typeof(MatrixRing<,,>),
        typeof(MonoidAlgebra<,,,>),
        typeof(MultiplicativeCommutativeMonoid<,>),
        typeof(MultiplicativeGroup<,>),
        typeof(MultiplicativeMonoid<,>),
        typeof(RingModule<,>),
        typeof(RingSemiring<,>),
    ];

    private static readonly Type[] Heads = [typeof(ISemigroup<>), typeof(ISemiring<>)];

    [Fact]
    public void ClosedTypesOverFloatingNumbers_ThatClaimAnExactLaw_AreTheKnownOnes() =>
        Assert.Equal(
            Names(KnownFalse),
            Names(LibraryTypes().Where(type => !type.ContainsGenericParameters && ClaimsOver(type).Any(element => HoldsFloating(element)))));

    [Fact]
    public void GenericTypes_ThatClaimAnExactLawOverDouble_OnlyChoose() =>
        Assert.Equal(Names(OnlyChoose), Names(LibraryTypes().Where(ClaimsOverDouble)));

    // A type over several types cannot be tried on double without knowing what the others are, so each is named here once
    // somebody has looked at it.
    [Fact]
    public void GenericTypes_OverMoreThanOneType_TakeTheirLawsFromAnExactAlgebra()
    {
        var several = LibraryTypes().Where(type => type.GetGenericArguments().Length > 1).ToList();

        Assert.Equal(Names(TakeTheirLaws), Names(several));
        Assert.All(several, type => Assert.Contains(
            type.GetGenericArguments(),
            parameter => parameter.GetGenericParameterConstraints().Any(constraint => constraint.IsGenericType && ClaimsOver(constraint).Any())));
    }

    private static IEnumerable<Type> LibraryTypes() =>
        typeof(ISemigroup<>).Assembly.GetTypes().Where(type => type is { IsInterface: false, IsAbstract: false } && ClaimsOver(type).Any());

    // The element types of the exact claims a type makes. A contract claims what it says itself.
    private static IEnumerable<Type> ClaimsOver(Type type) => type.GetInterfaces().Append(type)
        .Where(contract => contract.IsGenericType && Heads.Contains(contract.GetGenericTypeDefinition()))
        .Select(contract => contract.GetGenericArguments()[0]);

    private static bool ClaimsOverDouble(Type type)
    {
        if (type.GetGenericArguments() is not [_])
        {
            return false;
        }

        try
        {
            return ClaimsOver(type.MakeGenericType(typeof(double))).Contains(typeof(double));
        }
        catch (ArgumentException)
        {
            return false;
        }
    }

    // A number that rounds, or a value built from one.
    private static bool HoldsFloating(Type type)
    {
        var seen = new HashSet<Type>();
        var waiting = new Stack<Type>([type]);

        while (waiting.TryPop(out var next))
        {
            if (!seen.Add(next))
            {
                continue;
            }

            if (next.GetInterfaces().Any(contract => contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IFloatingPoint<>)))
            {
                return true;
            }

            foreach (var part in next.GetGenericArguments().Concat(next.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).Select(field => field.FieldType)))
            {
                waiting.Push(part.HasElementType ? part.GetElementType()! : part);
            }
        }

        return false;
    }

    private static string[] Names(IEnumerable<Type> types) => [.. types.Select(type => type.Name).Order(StringComparer.Ordinal)];
}
