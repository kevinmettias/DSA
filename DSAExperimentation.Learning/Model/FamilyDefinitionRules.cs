namespace DSAExperimentation.Learning.Model;

// The rules a family definition must keep (ARCHITECTURE 21.7, P1.6): every family at least one
// concept declares has exactly one definition, and that definition names exactly that family's
// concepts, each once. A missing definition, a second definition for one family, a concept left out
// of its family's study order, a concept of another family in it, and a repeat are each a finding, so
// the check states all of them rather than stopping at the first.
internal static class FamilyDefinitionRules
{
    internal static IReadOnlyList<string> Findings(
        IReadOnlyList<FamilyDefinition> definitions,
        IReadOnlyList<Type> conceptTypes)
    {
        var findings = new List<string>();
        var familiesWithConcepts = conceptTypes
            .SelectMany(conceptType => ConceptSet.InstanceOf(conceptType).Families)
            .Distinct()
            .OrderBy(family => family);

        foreach (var family in familiesWithConcepts)
        {
            var forFamily = definitions.Count(definition => definition.Family == family);

            if (forFamily == 0)
            {
                findings.Add($"The {family} family has no definition.");
            }
            else if (forFamily > 1)
            {
                findings.Add($"The {family} family has {forFamily} definitions.");
            }
        }

        foreach (var definition in definitions.OrderBy(definition => definition.Family))
        {
            var orderFindings = OrderFindings(definition, conceptTypes);
            findings.AddRange(orderFindings);
        }

        return findings;
    }

    // One definition's study order against the concepts that declare its family: each of the family's
    // concepts once, nothing else.
    internal static IReadOnlyList<string> OrderFindings(
        FamilyDefinition definition,
        IReadOnlyList<Type> conceptTypes)
    {
        var findings = new List<string>();
        var expected = conceptTypes
            .Where(conceptType => ConceptSet.InstanceOf(conceptType).Families.Contains(definition.Family))
            .ToList();
        var listed = definition.StudyOrder;

        foreach (var type in listed.GroupBy(type => type).Where(group => group.Count() > 1).Select(group => group.Key))
        {
            findings.Add($"{definition.Family}'s study order names {NameOf(type)} more than once.");
        }

        foreach (var type in listed.Where(type => !expected.Contains(type)).Distinct())
        {
            findings.Add($"{definition.Family}'s study order names {NameOf(type)}, which does not declare the family.");
        }

        foreach (var type in expected.Where(type => !listed.Contains(type)))
        {
            findings.Add($"{definition.Family}'s study order omits {NameOf(type)}.");
        }

        return findings;
    }

    private static string NameOf(Type type) => type.FullName ?? type.Name;
}
