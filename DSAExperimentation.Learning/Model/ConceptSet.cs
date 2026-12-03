using System.Reflection;

namespace DSAExperimentation.Learning.Model;

// Discovery of the concepts, their variations and their specialization records from the code
// (ARCHITECTURE 21.2: any registry is a view generated from the code, never a second list kept by
// hand). A concept is a sealed class deriving from Concept; a variation is a static Variation
// property declared on it, and a specialization record a static SpecializationRecord property.
internal static class ConceptSet
{
    internal static IReadOnlyList<Type> TypesIn(Assembly assembly) =>
        assembly.GetTypes()
            .Where(IsConcept)
            .OrderBy(type => type.FullName, StringComparer.Ordinal)
            .ToList();

    internal static bool IsConcept(Type type) =>
        type is { IsClass: true, IsAbstract: false, IsSealed: true } && typeof(Concept).IsAssignableFrom(type);

    // One instance per concept type, which is where its title and families are read from; a concept
    // is stateless, so the instance carries nothing but the answers its type gives.
    internal static Concept InstanceOf(Type conceptType)
    {
        if (!IsConcept(conceptType))
        {
            throw new InvalidOperationException($"{conceptType.FullName} is not a concept type.");
        }

        return Activator.CreateInstance(conceptType, nonPublic: true) as Concept
            ?? throw new InvalidOperationException(
                $"{conceptType.FullName} is a concept type with no parameterless constructor.");
    }

    internal static IReadOnlyList<Variation> VariationsOf(Type conceptType) =>
        conceptType
            .GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(property => property.PropertyType == typeof(Variation))
            .OrderBy(property => property.Name, StringComparer.Ordinal)
            .Select(property => property.GetValue(null) as Variation
                ?? throw new InvalidOperationException($"{conceptType.FullName}.{property.Name} is not a Variation."))
            .ToList();

    internal static IReadOnlyList<SpecializationRecord> SpecializationRecordsOf(Type conceptType) =>
        conceptType
            .GetProperties(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Where(property => property.PropertyType == typeof(SpecializationRecord))
            .OrderBy(property => property.Name, StringComparer.Ordinal)
            .Select(property => property.GetValue(null) as SpecializationRecord
                ?? throw new InvalidOperationException(
                    $"{conceptType.FullName}.{property.Name} is not a SpecializationRecord."))
            .ToList();
}
