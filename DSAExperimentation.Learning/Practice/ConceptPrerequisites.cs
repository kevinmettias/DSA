using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Practice;

// Which concepts to know before another (ARCHITECTURE 21.4, 21.7), read from the curated relationships.
// Four kinds say that their first end cannot be understood without the second: a concept requires a law,
// refines a more general concept, composes a part, or represents what it stands for. A reduction, an
// alternative and an equivalence connect two concepts that can each be met first, so they say nothing here.
internal sealed class ConceptPrerequisites
{
    private static readonly RelationshipKind[] OrderingKinds =
        [RelationshipKind.Requires, RelationshipKind.Refines, RelationshipKind.Composes, RelationshipKind.Represents];

    private readonly IReadOnlyDictionary<Type, IReadOnlyList<Type>> _direct;
    private readonly IReadOnlyDictionary<Type, IReadOnlySet<Type>> _all;

    private ConceptPrerequisites(
        IReadOnlyDictionary<Type, IReadOnlyList<Type>> direct,
        IReadOnlyDictionary<Type, IReadOnlySet<Type>> all) => (_direct, _all) = (direct, all);

    internal static ConceptPrerequisites Curated() =>
        Of(ConceptSet.TypesIn(typeof(Concept).Assembly), CuratedRelationships.All);

    // Concepts that need each other could never be started, so a circle among them is refused.
    internal static ConceptPrerequisites Of(IReadOnlyList<Type> concepts, IReadOnlyList<Relationship> relationships)
    {
        var direct = concepts.ToDictionary(
            concept => concept,
            concept => (IReadOnlyList<Type>)
            [
                .. relationships
                    .Where(relationship => OrderingKinds.Contains(relationship.Kind)
                        && relationship.From == RelationshipEnd.Concept(concept)
                        && relationship.To.Kind == RelationshipEndKind.Concept)
                    .Select(relationship => relationship.To.Type)
                    .Distinct()
                    .OrderBy(type => type.Name, StringComparer.Ordinal),
            ]);
        var all = concepts.ToDictionary(concept => concept, concept => Reached(concept, direct));
        var circle = concepts.FirstOrDefault(concept => all[concept].Contains(concept));

        return circle is null
            ? new(direct, all)
            : throw new InvalidOperationException($"{circle.Name} is a prerequisite of itself, so it could never be started.");
    }

    // The concepts to know just before this one.
    internal IReadOnlyList<Type> Of(Type concept) => _direct[concept];

    // Those, and the concepts to know before them in turn.
    internal IReadOnlySet<Type> AllOf(Type concept) => _all[concept];

    // The concepts that need this one, directly or through others.
    internal IReadOnlyList<Type> NeededBy(Type concept) =>
        [.. _all.Where(entry => entry.Value.Contains(concept)).Select(entry => entry.Key)];

    private static IReadOnlySet<Type> Reached(Type concept, Dictionary<Type, IReadOnlyList<Type>> direct)
    {
        var reached = new HashSet<Type>();
        var open = new Stack<Type>(direct[concept]);

        while (open.TryPop(out var next))
        {
            if (reached.Add(next))
            {
                foreach (var earlier in direct[next])
                {
                    open.Push(earlier);
                }
            }
        }

        return reached;
    }
}
