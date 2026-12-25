namespace DSAExperimentation.Relations.Graphs.Categories;

// An enriched category is U3's category with its hom-sets replaced by objects of a U42 monoidal category:
// Hom(source,target) is an object of the enriching category, identity is a morphism from the monoidal
// unit to Hom(a,a), and composition is a morphism Hom(middle,target) ⊗ Hom(source,middle) -> Hom(source,target).
// The law suite checks the endpoints, both unit laws and associativity as morphisms in the enriching category,
// whose tensor is strict here, so Unit ⊗ X is X itself; the finite-set-enriched witness is the two-object
// discrete category with a two-element monoid hom.
/// <summary>A category enriched over a U42 monoidal category.</summary>
/// <typeparam name="TMonoidalCategory">The enriching monoidal category witness.</typeparam>
/// <typeparam name="THomObject">The type of hom objects in the enriching category.</typeparam>
/// <typeparam name="THomMorphism">The type of morphisms in the enriching category.</typeparam>
/// <typeparam name="TObject">The enriched category's object type.</typeparam>
public interface IEnrichedCategory<TMonoidalCategory, THomObject, THomMorphism, TObject>
    where TMonoidalCategory : struct, IMonoidalCategory<THomObject, THomMorphism>
{
    /// <summary>The hom object between two objects.</summary>
    /// <param name="source">The source object.</param>
    /// <param name="target">The target object.</param>
    /// <returns>The enriching object Hom(source,target).</returns>
    static abstract THomObject Hom(TObject source, TObject target);

    /// <summary>The identity morphism Unit -> Hom(value,value).</summary>
    /// <param name="value">The object.</param>
    /// <returns>The identity morphism.</returns>
    static abstract THomMorphism IdentityMorphism(TObject value);

    /// <summary>The composition morphism Hom(middle,target) ⊗ Hom(source,middle) -> Hom(source,target).</summary>
    /// <param name="source">The source object.</param>
    /// <param name="middle">The middle object.</param>
    /// <param name="target">The target object.</param>
    /// <returns>The composition morphism.</returns>
    static abstract THomMorphism ComposeMorphism(TObject source, TObject middle, TObject target);
}

/// <summary>Endpoint, unit and associativity law checks for enriched categories.</summary>
public static class EnrichedCategoryLaws
{
    /// <summary>Checks the endpoints of identities and composites, that identities are neutral, and associativity.</summary>
    /// <typeparam name="TEnriched">The enriched category witness.</typeparam>
    /// <typeparam name="TMonoidalCategory">The enriching monoidal category witness.</typeparam>
    /// <typeparam name="THomObject">The hom-object type.</typeparam>
    /// <typeparam name="THomMorphism">The hom-morphism type.</typeparam>
    /// <typeparam name="TObject">The enriched object type.</typeparam>
    /// <param name="objects">The finite set of objects to check.</param>
    /// <param name="morphismComparer">Optional equality for morphisms; default equality when omitted.</param>
    /// <returns>True when all endpoint, unit and associativity laws hold.</returns>
    public static bool SatisfiesLaws<TEnriched, TMonoidalCategory, THomObject, THomMorphism, TObject>(
        IReadOnlyList<TObject> objects,
        IEqualityComparer<THomMorphism>? morphismComparer = null)
        where TEnriched : struct, IEnrichedCategory<TMonoidalCategory, THomObject, THomMorphism, TObject>
        where TMonoidalCategory : struct, IMonoidalCategory<THomObject, THomMorphism>
    {
        ArgumentNullException.ThrowIfNull(objects);
        var objectComparer = EqualityComparer<THomObject>.Default;
        morphismComparer ??= EqualityComparer<THomMorphism>.Default;

        foreach (var value in objects)
        {
            var identity = TEnriched.IdentityMorphism(value);

            if (!objectComparer.Equals(TMonoidalCategory.Source(identity), TMonoidalCategory.Unit)
                || !objectComparer.Equals(TMonoidalCategory.Target(identity), TEnriched.Hom(value, value)))
            {
                return false;
            }
        }

        if (!SatisfiesEndpoints<TEnriched, TMonoidalCategory, THomObject, THomMorphism, TObject>(objects, objectComparer)
            || !SatisfiesUnitLaws<TEnriched, TMonoidalCategory, THomObject, THomMorphism, TObject>(objects, morphismComparer))
        {
            return false;
        }

        foreach (var source in objects)
        {
            foreach (var firstMiddle in objects)
            {
                foreach (var secondMiddle in objects)
                {
                    foreach (var target in objects)
                    {
                        var leftComposed = TMonoidalCategory.Compose(
                            TEnriched.ComposeMorphism(source, secondMiddle, target),
                            TMonoidalCategory.TensorMorphism(
                                TMonoidalCategory.Identity(TEnriched.Hom(secondMiddle, target)),
                                TEnriched.ComposeMorphism(source, firstMiddle, secondMiddle)));
                        var rightComposed = TMonoidalCategory.Compose(
                            TEnriched.ComposeMorphism(source, firstMiddle, target),
                            TMonoidalCategory.TensorMorphism(
                                TEnriched.ComposeMorphism(firstMiddle, secondMiddle, target),
                                TMonoidalCategory.Identity(TEnriched.Hom(source, firstMiddle))));

                        if (!morphismComparer.Equals(leftComposed, rightComposed))
                        {
                            return false;
                        }
                    }
                }
            }
        }

        return true;
    }

    private static bool SatisfiesEndpoints<TEnriched, TMonoidalCategory, THomObject, THomMorphism, TObject>(
        IReadOnlyList<TObject> objects,
        EqualityComparer<THomObject> objectComparer)
        where TEnriched : struct, IEnrichedCategory<TMonoidalCategory, THomObject, THomMorphism, TObject>
        where TMonoidalCategory : struct, IMonoidalCategory<THomObject, THomMorphism>
    {
        foreach (var source in objects)
        {
            foreach (var middle in objects)
            {
                foreach (var target in objects)
                {
                    var composition = TEnriched.ComposeMorphism(source, middle, target);
                    var expectedSource = TMonoidalCategory.TensorObject(
                        TEnriched.Hom(middle, target),
                        TEnriched.Hom(source, middle));
                    var expectedTarget = TEnriched.Hom(source, target);

                    if (!objectComparer.Equals(TMonoidalCategory.Source(composition), expectedSource)
                        || !objectComparer.Equals(TMonoidalCategory.Target(composition), expectedTarget))
                    {
                        return false;
                    }
                }
            }
        }

        return true;
    }

    // Composing with an identity on either side is the identity of the hom object: M (j ⊗ 1) = 1 = M (1 ⊗ j).
    private static bool SatisfiesUnitLaws<TEnriched, TMonoidalCategory, THomObject, THomMorphism, TObject>(
        IReadOnlyList<TObject> objects,
        IEqualityComparer<THomMorphism> morphismComparer)
        where TEnriched : struct, IEnrichedCategory<TMonoidalCategory, THomObject, THomMorphism, TObject>
        where TMonoidalCategory : struct, IMonoidalCategory<THomObject, THomMorphism>
    {
        foreach (var source in objects)
        {
            foreach (var target in objects)
            {
                var unchanged = TMonoidalCategory.Identity(TEnriched.Hom(source, target));
                var identityAfter = TMonoidalCategory.Compose(
                    TEnriched.ComposeMorphism(source, target, target),
                    TMonoidalCategory.TensorMorphism(TEnriched.IdentityMorphism(target), unchanged));
                var identityBefore = TMonoidalCategory.Compose(
                    TEnriched.ComposeMorphism(source, source, target),
                    TMonoidalCategory.TensorMorphism(unchanged, TEnriched.IdentityMorphism(source)));

                if (!morphismComparer.Equals(identityAfter, unchanged) || !morphismComparer.Equals(identityBefore, unchanged))
                {
                    return false;
                }
            }
        }

        return true;
    }
}

/// <summary>The two-object discrete category enriched over FiniteSetCategory with a two-element hom monoid.</summary>
public readonly struct FiniteSetEnrichedCategory : IEnrichedCategory<FiniteSetCategory, int, FiniteFunction, int>
{
    /// <inheritdoc/>
    public static int Hom(int source, int target) => source == target ? 2 : 0;

    /// <inheritdoc/>
    public static FiniteFunction IdentityMorphism(int value)
    {
        if (value is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(value));
        }

        return new FiniteFunction(1, Hom(value, value), _ => 1);
    }

    /// <inheritdoc/>
    public static FiniteFunction ComposeMorphism(int source, int middle, int target)
    {
        var homSource = Hom(middle, target);
        var homTarget = Hom(source, middle);
        var sourceSize = homSource * homTarget;
        var targetSize = Hom(source, target);

        if (sourceSize == 0)
        {
            return new FiniteFunction(0, targetSize, _ => 0);
        }

        return new FiniteFunction(sourceSize, targetSize, index => (index / homTarget) & (index % homTarget));
    }
}
