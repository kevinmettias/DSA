using System.Reflection;

namespace DSAExperimentation.Learning.Model;

// Discovery of the family definitions from the code (ARCHITECTURE 21.2, P1.6): a definition is a
// sealed record deriving from FamilyDefinition, found by reflection as ConceptSet finds the concepts,
// so a family joins the study views by adding its record and never by editing a list here.
internal static class FamilySet
{
    internal static IReadOnlyList<FamilyDefinition> All() => DefinitionsIn(typeof(FamilyDefinition).Assembly);

    internal static IReadOnlyList<FamilyDefinition> DefinitionsIn(Assembly assembly) =>
        assembly.GetTypes()
            .Where(IsDefinition)
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .Select(InstanceOf)
            .ToList();

    internal static bool IsDefinition(Type type) =>
        type is { IsClass: true, IsAbstract: false, IsSealed: true } && typeof(FamilyDefinition).IsAssignableFrom(type);

    // A definition is stateless, so the instance carries nothing but the answers its type gives.
    internal static FamilyDefinition InstanceOf(Type definitionType)
    {
        if (!IsDefinition(definitionType))
        {
            throw new InvalidOperationException($"{definitionType.FullName} is not a family definition type.");
        }

        return Activator.CreateInstance(definitionType, nonPublic: true) as FamilyDefinition
            ?? throw new InvalidOperationException(
                $"{definitionType.FullName} is a family definition type with no parameterless constructor.");
    }
}
