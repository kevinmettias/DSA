using System.Reflection;

namespace DSAExperimentation.Learning.Model;

// Every curated relationship, discovered from the code (ARCHITECTURE 21.2): one class per concept
// family in the Relationships namespace, each holding its family's list in a static All property. The
// registry is a view generated from those classes, never a second list kept by hand, so a family file
// added for a later slice joins without a line here. The order is stable, so a page built from it reads
// the same every run.
internal static class CuratedRelationships
{
    private const string RelationshipsNamespace = "DSAExperimentation.Learning.Relationships";
    private const string ListMemberName = "All";

    internal static IReadOnlyList<Relationship> All { get; } = Discover();

    private static IReadOnlyList<Relationship> Discover() =>
        typeof(CuratedRelationships).Assembly.GetTypes()
            .Where(IsRelationshipFamily)
            .SelectMany(RelationshipsOf)
            .OrderBy(relationship => relationship.From.Identity, StringComparer.Ordinal)
            .ThenBy(relationship => relationship.Kind)
            .ThenBy(relationship => relationship.To.Identity, StringComparer.Ordinal)
            .ToList();

    private static bool IsRelationshipFamily(Type type) =>
        type is { IsAbstract: true, IsSealed: true } && type.Namespace == RelationshipsNamespace;

    private static IEnumerable<Relationship> RelationshipsOf(Type family)
    {
        var list = family
            .GetProperty(ListMemberName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)
            ?.GetValue(null) as IReadOnlyList<Relationship>;

        return list ?? [];
    }
}
