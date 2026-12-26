namespace DSAExperimentation.Relations.Graphs;

// The laws are apart, because each kind of relation keeps a selection of them: an equivalence is reflexive, symmetric and
// transitive, an order trades symmetry for its opposite, and a strict one relates nothing to itself. A caller that knows
// one of them by construction asks for the others only.
/// <summary>The laws that a relation of a finite set to itself may keep.</summary>
public static class RelationLaws
{
    /// <summary>Says whether a relation is reflexive, symmetric and transitive.</summary>
    /// <typeparam name="TRelation">How the relation is held.</typeparam>
    /// <param name="relation">Whether each pair is related.</param>
    /// <returns>True when the relation divides the set into classes.</returns>
    /// <exception cref="ArgumentException">The sources and the targets are not equally many.</exception>
    public static bool IsEquivalence<TRelation>(TRelation relation)
        where TRelation : struct, IWeightMatrix<bool> =>
        IsReflexive(relation) && IsSymmetric(relation) && IsTransitive(relation);

    /// <summary>Says whether a relation is reflexive, antisymmetric and transitive.</summary>
    /// <typeparam name="TRelation">How the relation is held.</typeparam>
    /// <param name="relation">Whether each pair is related.</param>
    /// <returns>True when the relation is an order in which some pairs may not compare.</returns>
    /// <exception cref="ArgumentException">The sources and the targets are not equally many.</exception>
    public static bool IsPartialOrder<TRelation>(TRelation relation)
        where TRelation : struct, IWeightMatrix<bool> =>
        IsReflexive(relation) && IsAntisymmetric(relation) && IsTransitive(relation);

    /// <summary>Says whether a relation is irreflexive and transitive, and therefore antisymmetric.</summary>
    /// <typeparam name="TRelation">How the relation is held.</typeparam>
    /// <param name="relation">Whether each pair is related.</param>
    /// <returns>True when the relation is a strict order.</returns>
    /// <exception cref="ArgumentException">The sources and the targets are not equally many.</exception>
    public static bool IsStrictOrder<TRelation>(TRelation relation)
        where TRelation : struct, IWeightMatrix<bool> =>
        IsIrreflexive(relation) && IsTransitive(relation);

    /// <summary>Says whether every element is related to itself.</summary>
    /// <typeparam name="TRelation">How the relation is held.</typeparam>
    /// <param name="relation">Whether each pair is related.</param>
    /// <returns>True when none is missing.</returns>
    /// <exception cref="ArgumentException">The sources and the targets are not equally many.</exception>
    public static bool IsReflexive<TRelation>(TRelation relation)
        where TRelation : struct, IWeightMatrix<bool> =>
        Elements(relation).All(element => relation.Weight(element, element));

    /// <summary>Says whether no element is related to itself.</summary>
    /// <typeparam name="TRelation">How the relation is held.</typeparam>
    /// <param name="relation">Whether each pair is related.</param>
    /// <returns>True when there is none.</returns>
    /// <exception cref="ArgumentException">The sources and the targets are not equally many.</exception>
    public static bool IsIrreflexive<TRelation>(TRelation relation)
        where TRelation : struct, IWeightMatrix<bool> =>
        !Elements(relation).Any(element => relation.Weight(element, element));

    /// <summary>Says whether every related pair is related the other way round as well.</summary>
    /// <typeparam name="TRelation">How the relation is held.</typeparam>
    /// <param name="relation">Whether each pair is related.</param>
    /// <returns>True when the relation is its own transpose.</returns>
    /// <exception cref="ArgumentException">The sources and the targets are not equally many.</exception>
    public static bool IsSymmetric<TRelation>(TRelation relation)
        where TRelation : struct, IWeightMatrix<bool> =>
        Related(relation).All(pair => relation.Weight(pair.To, pair.From));

    /// <summary>Says whether no two different elements are related both ways round.</summary>
    /// <typeparam name="TRelation">How the relation is held.</typeparam>
    /// <param name="relation">Whether each pair is related.</param>
    /// <returns>True when there is no such pair.</returns>
    /// <exception cref="ArgumentException">The sources and the targets are not equally many.</exception>
    public static bool IsAntisymmetric<TRelation>(TRelation relation)
        where TRelation : struct, IWeightMatrix<bool> =>
        !Related(relation).Any(pair => pair.From != pair.To && relation.Weight(pair.To, pair.From));

    /// <summary>Says whether two steps never lead where one step does not.</summary>
    /// <typeparam name="TRelation">How the relation is held.</typeparam>
    /// <param name="relation">Whether each pair is related.</param>
    /// <returns>True when the relation is transitive.</returns>
    /// <exception cref="ArgumentException">The sources and the targets are not equally many.</exception>
    public static bool IsTransitive<TRelation>(TRelation relation)
        where TRelation : struct, IWeightMatrix<bool> =>
        Related(relation).All(pair =>
            Elements(relation).All(end => !relation.Weight(pair.To, end) || relation.Weight(pair.From, end)));

    private static IEnumerable<(int From, int To)> Related<TRelation>(TRelation relation)
        where TRelation : struct, IWeightMatrix<bool> =>
        from source in Elements(relation) from target in Elements(relation) where relation.Weight(source, target) select (source, target);

    private static IEnumerable<int> Elements<TRelation>(TRelation relation)
        where TRelation : struct, IWeightMatrix<bool> =>
        relation.SourceCount == relation.TargetCount
            ? Enumerable.Range(0, relation.SourceCount)
            : throw new ArgumentException("The relation leads from a set to itself.", nameof(relation));
}
