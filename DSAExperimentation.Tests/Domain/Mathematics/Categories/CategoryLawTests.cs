using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids.Groups;
using DSAExperimentation.Domain.Mathematics.Categories;

namespace DSAExperimentation.Tests.Domain.Mathematics.Categories;

// The categorical laws: a monoid's one-object category satisfies associativity and both unit laws;
// the identity and negation functors preserve identity and composition; a natural transformation's
// square commutes; and an adjunction's unit and counit satisfy both triangle identities. All
// examples sit on the additive-integer one-object category, where composition is addition.
public sealed class CategoryLawTests
{
    private static readonly int[] Morphisms = [-3, -1, 0, 1, 2, 4];

    [Fact]
    public void MonoidCategory_HoldsTheAssociativityAndUnitLaws() =>
        AssertCategoryLaws<MonoidCategory<Addition<int>, int>, int>(Morphisms);

    [Fact]
    public void IdentityFunctor_PreservesIdentityAndComposition() =>
        AssertFunctorLaws<MonoidCategory<Addition<int>, int>, IdentityFunctor>(Morphisms);

    [Fact]
    public void NegationFunctor_PreservesIdentityAndComposition() =>
        AssertFunctorLaws<MonoidCategory<Addition<int>, int>, NegationFunctor>(Morphisms);

    [Fact]
    public void ShiftNaturalTransformation_IsNatural() =>
        AssertNaturalTransformationLaws<
            MonoidCategory<Addition<int>, int>, int, IdentityFunctor, IdentityFunctor, ShiftTransformation>(Morphisms);

    [Fact]
    public void WordIdentityNaturalTransformation_IsNatural() =>
        AssertNaturalTransformationLaws<
            MonoidCategory<WordMonoid, string>, string, WordIdentityFunctor, WordIdentityFunctor, WordNaturalTransformation>(
                ["", "a", "ab", "ba"]);

    [Fact]
    public void GraphPathCategory_BuildsEdgePathsAndComposesWithIdentity()
    {
        var edge = GraphPathCategory<int, LineSuccessors, LineChildren>.Edge(0, default, 0);

        Assert.Equal([0, 1], edge.Vertices.ToArray());
        Assert.Equal(0, GraphPathCategory<int, LineSuccessors, LineChildren>.Source(edge));
        Assert.Equal(1, GraphPathCategory<int, LineSuccessors, LineChildren>.Target(edge));
        Assert.Equal(
            [0, 1],
            GraphPathCategory<int, LineSuccessors, LineChildren>
                .Compose(edge, GraphPathCategory<int, LineSuccessors, LineChildren>.Identity(0))
                .Vertices.ToArray());
        Assert.Equal(
            [0, 1],
            GraphPathCategory<int, LineSuccessors, LineChildren>
                .Compose(GraphPathCategory<int, LineSuccessors, LineChildren>.Identity(1), edge)
                .Vertices.ToArray());
    }

    [Fact]
    public void AdditiveAdjunction_HoldsTheTriangleLaws() =>
        AssertAdjunctionLaws<
            MonoidCategory<Addition<int>, int>,
            MonoidCategory<Addition<int>, int>,
            IdentityFunctor,
            IdentityFunctor,
            AdditiveAdjunction>();

    private static void AssertCategoryLaws<TCategory, TMorphism>(IReadOnlyList<TMorphism> sample)
        where TCategory : struct, ICategory<OneObject, TMorphism>
        where TMorphism : notnull
    {
        var equality = EqualityComparer<TMorphism>.Default;

        foreach (var left in sample)
        {
            Assert.True(equality.Equals(left, TCategory.Compose(left, TCategory.Identity(TCategory.Source(left)))));
            Assert.True(equality.Equals(left, TCategory.Compose(TCategory.Identity(TCategory.Target(left)), left)));

            foreach (var middle in sample)
            {
                foreach (var right in sample)
                {
                    Assert.True(equality.Equals(
                        TCategory.Compose(TCategory.Compose(left, middle), right),
                        TCategory.Compose(left, TCategory.Compose(middle, right))));
                }
            }
        }
    }

    private static void AssertFunctorLaws<TCategory, TFunctor>(IReadOnlyList<int> sample)
        where TCategory : struct, ICategory<OneObject, int>
        where TFunctor : IFunctor<OneObject, int, OneObject, int>
    {
        var source = default(OneObject);

        Assert.Equal(
            TCategory.Identity(TFunctor.MapObject(source)),
            TFunctor.MapMorphism(TCategory.Identity(source)));

        foreach (var left in sample)
        {
            foreach (var right in sample)
            {
                Assert.Equal(
                    TFunctor.MapMorphism(TCategory.Compose(left, right)),
                    TCategory.Compose(TFunctor.MapMorphism(left), TFunctor.MapMorphism(right)));
            }
        }
    }

    private static void AssertNaturalTransformationLaws<TCategory, TMorphism, TSourceFunctor, TTargetFunctor, TNatural>(
        IReadOnlyList<TMorphism> sample)
        where TCategory : struct, ICategory<OneObject, TMorphism>
        where TMorphism : notnull
        where TSourceFunctor : IFunctor<OneObject, TMorphism, OneObject, TMorphism>
        where TTargetFunctor : IFunctor<OneObject, TMorphism, OneObject, TMorphism>
        where TNatural : INaturalTransformation<OneObject, TMorphism, OneObject, TMorphism>
    {
        var source = default(OneObject);
        var component = TNatural.Component(source);

        Assert.Equal(TSourceFunctor.MapObject(source), TCategory.Source(component));
        Assert.Equal(TTargetFunctor.MapObject(source), TCategory.Target(component));

        foreach (var morphism in sample)
        {
            Assert.Equal(
                TCategory.Compose(component, TSourceFunctor.MapMorphism(morphism)),
                TCategory.Compose(TTargetFunctor.MapMorphism(morphism), component));
        }
    }

    private static void AssertAdjunctionLaws<TSourceCategory, TTargetCategory, TLeftAdjoint, TRightAdjoint, TAdjunction>()
        where TSourceCategory : struct, ICategory<OneObject, int>
        where TTargetCategory : struct, ICategory<OneObject, int>
        where TLeftAdjoint : IFunctor<OneObject, int, OneObject, int>
        where TRightAdjoint : IFunctor<OneObject, int, OneObject, int>
        where TAdjunction : IAdjunction<OneObject, int, OneObject, int, TLeftAdjoint, TRightAdjoint>
    {
        var source = default(OneObject);
        var target = default(OneObject);
        var unit = TAdjunction.Unit(source);
        var counit = TAdjunction.Counit(target);

        Assert.Equal(source, TSourceCategory.Source(unit));
        Assert.Equal(TRightAdjoint.MapObject(TLeftAdjoint.MapObject(source)), TSourceCategory.Target(unit));
        Assert.Equal(TLeftAdjoint.MapObject(TRightAdjoint.MapObject(target)), TTargetCategory.Source(counit));
        Assert.Equal(target, TTargetCategory.Target(counit));

        Assert.Equal(
            TTargetCategory.Identity(TLeftAdjoint.MapObject(source)),
            TTargetCategory.Compose(TAdjunction.Counit(TLeftAdjoint.MapObject(source)), TLeftAdjoint.MapMorphism(unit)));
        Assert.Equal(
            TSourceCategory.Identity(TRightAdjoint.MapObject(target)),
            TSourceCategory.Compose(TRightAdjoint.MapMorphism(counit), TAdjunction.Unit(TRightAdjoint.MapObject(target))));
    }

    private readonly struct IdentityFunctor : IFunctor<OneObject, int, OneObject, int>
    {
        public static OneObject MapObject(OneObject value) => value;

        public static int MapMorphism(int value) => value;
    }

    private readonly struct NegationFunctor : IFunctor<OneObject, int, OneObject, int>
    {
        public static OneObject MapObject(OneObject value) => value;

        public static int MapMorphism(int value) => -value;
    }

    private readonly struct ShiftTransformation : INaturalTransformation<OneObject, int, OneObject, int>
    {
        public static int Component(OneObject source) => 1;
    }

    private readonly struct AdditiveAdjunction
        : IAdjunction<OneObject, int, OneObject, int, IdentityFunctor, IdentityFunctor>
    {
        public static int Unit(OneObject source) => 1;

        public static int Counit(OneObject target) => -1;
    }

    private readonly struct WordMonoid : IMonoid<string>
    {
        public static string Identity => string.Empty;

        public static string Combine(string left, string right) => left + right;
    }

    private readonly struct WordIdentityFunctor : IFunctor<OneObject, string, OneObject, string>
    {
        public static OneObject MapObject(OneObject value) => value;

        public static string MapMorphism(string value) => value;
    }

    private readonly struct WordNaturalTransformation : INaturalTransformation<OneObject, string, OneObject, string>
    {
        public static string Component(OneObject source) => string.Empty;
    }

    private readonly struct LineChildren(int count, int next) : IChildren<int>
    {
        public int Count => count;

        public int Get(int index) => next;
    }

    private readonly struct LineSuccessors : ISuccessors<int, LineChildren>
    {
        public LineChildren Successors(int vertex) => vertex == 0 ? new(1, 1) : new(0, 0);
    }
}
