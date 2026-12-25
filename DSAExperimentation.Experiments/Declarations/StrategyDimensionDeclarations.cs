namespace DSAExperimentation.Experiments.Declarations;

// The strategy-dimension declarations (ARCHITECTURE §21.10): implementation templates and the realizations their
// configurations select. Each family declares its own beside its configurations (FamilyDimensions); they are gathered here
// by reflection, as FamilyDeclarations gathers the families, and nothing timed calls it. Findings holds the structural
// checks the declaration tests run.
/// <summary>The declared implementation templates and configuration dimension selections.</summary>
public static class StrategyDimensionDeclarations
{
    private static readonly FamilyDimensions[] Families =
    [
        .. typeof(StrategyDimensionDeclarations).Assembly.GetTypes()
            .Where(type => type.IsSubclassOf(typeof(FamilyDimensions)))
            .OrderBy(type => type.Name, StringComparer.Ordinal)
            .Select(type => (FamilyDimensions)Activator.CreateInstance(type)!),
    ];

    /// <summary>Gets every declared implementation template.</summary>
    public static IReadOnlyList<ImplementationTemplate> Templates { get; } = [.. Families.SelectMany(family => family.Templates)];

    /// <summary>Gets every declared configuration's template and selected realizations.</summary>
    public static IReadOnlyList<ConfigurationDimensions> Configurations { get; } = [.. Families.SelectMany(family => family.Configurations)];

    /// <summary>Gets the templates declared for a family declaration class.</summary>
    /// <param name="family">The family declaration class.</param>
    /// <returns>The family's templates, in declaration order.</returns>
    public static IReadOnlyList<ImplementationTemplate> TemplatesOf(Type family) =>
        [.. Templates.Where(template => template.Family == family)];

    /// <summary>Gets the dimension selections of one configuration, or null when the family is not modeled yet.</summary>
    /// <param name="family">The family declaration class.</param>
    /// <param name="configuration">The configuration's name.</param>
    /// <returns>The configuration's template and selections, or null.</returns>
    public static ConfigurationDimensions? ConfigurationOf(Type family, string configuration) =>
        Configurations.FirstOrDefault(entry => entry.Family == family && entry.Configuration == configuration);

    /// <summary>Checks the model against the declared families and configurations.</summary>
    /// <param name="families">Every declared family.</param>
    /// <returns>One finding for each structural defect; empty when the model is consistent.</returns>
    public static IReadOnlyList<string> Findings(IReadOnlyList<DeclaredFamily> families)
    {
        var findings = new List<string>();
        var familyByType = families.ToDictionary(family => family.Declaration);
        var configurationNames = families.ToDictionary(family => family.Declaration, family => family.Configurations.Select(configuration => configuration.Name).ToHashSet(StringComparer.Ordinal));

        foreach (var group in Templates.GroupBy(template => template.Family))
        {
            if (!familyByType.ContainsKey(group.Key))
            {
                findings.Add($"template family {group.Key.Name} is not declared");
                continue;
            }

            foreach (var duplicate in group.GroupBy(template => template.Name, StringComparer.Ordinal).Where(names => names.Count() > 1))
            {
                findings.Add($"{group.Key.Name} declares template {duplicate.Key} more than once");
            }

            foreach (var template in group)
            {
                CheckTemplate(template, findings);
            }

            var modeled = Configurations.Where(entry => entry.Family == group.Key).Select(entry => entry.Configuration).ToHashSet(StringComparer.Ordinal);
            foreach (var missing in configurationNames[group.Key].Where(name => !modeled.Contains(name)).Order(StringComparer.Ordinal))
            {
                findings.Add($"{group.Key.Name} models templates but its configuration {missing} has no dimension declaration");
            }
        }

        CheckConfigurations(familyByType, configurationNames, findings);
        return findings;
    }

    private static void CheckTemplate(ImplementationTemplate template, List<string> findings)
    {
        if (string.IsNullOrWhiteSpace(template.Machinery))
        {
            findings.Add($"{template.Family.Name}.{template.Name} states no machinery");
        }

        foreach (var duplicate in template.Dimensions.GroupBy(dimension => dimension.Dimension).Where(group => group.Count() > 1))
        {
            findings.Add($"{template.Family.Name}.{template.Name} declares dimension {duplicate.Key} more than once");
        }

        foreach (var dimension in template.Dimensions)
        {
            if (string.IsNullOrWhiteSpace(dimension.Compatibility))
            {
                findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} has no compatibility statement");
            }

            if (dimension.State is ImplementationDimensionState.Open or ImplementationDimensionState.Bound)
            {
                if (dimension.ValidRealizations.Count == 0)
                {
                    findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} is {dimension.State} with no valid realization");
                }

                if (dimension.ValidRealizations.Distinct(StringComparer.Ordinal).Count() != dimension.ValidRealizations.Count)
                {
                    findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} repeats a valid realization");
                }
            }
            else if (dimension.ValidRealizations.Count != 0)
            {
                findings.Add($"{template.Family.Name}.{template.Name} dimension {dimension.Dimension} is {dimension.State} but lists valid realizations");
            }
        }
    }

    private static void CheckConfigurations(
        IReadOnlyDictionary<Type, DeclaredFamily> families,
        IReadOnlyDictionary<Type, HashSet<string>> configurationNames,
        List<string> findings)
    {
        foreach (var entry in Configurations)
        {
            if (!families.ContainsKey(entry.Family))
            {
                findings.Add($"configuration {entry.Family.Name}.{entry.Configuration} names an undeclared family");
                continue;
            }

            if (!configurationNames[entry.Family].Contains(entry.Configuration))
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} is not a declared configuration");
            }

            var template = Templates.FirstOrDefault(candidate => candidate.Family == entry.Family && candidate.Name == entry.Template);
            if (template is null)
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} names template {entry.Template}, which the family does not declare");
                continue;
            }

            var applicable = template.Dimensions
                .Where(dimension => dimension.State is ImplementationDimensionState.Open or ImplementationDimensionState.Bound)
                .ToDictionary(dimension => dimension.Dimension);

            foreach (var duplicate in entry.Selections.GroupBy(selection => selection.Dimension).Where(group => group.Count() > 1))
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} selects dimension {duplicate.Key} more than once");
            }

            foreach (var selection in entry.Selections)
            {
                if (!applicable.TryGetValue(selection.Dimension, out var dimension))
                {
                    findings.Add($"{entry.Family.Name}.{entry.Configuration} selects {selection.Dimension}, which template {template.Name} does not make applicable");

                    continue;
                }

                if (!dimension.ValidRealizations.Contains(selection.Realization, StringComparer.Ordinal))
                {
                    findings.Add($"{entry.Family.Name}.{entry.Configuration} selects {selection.Realization} for {selection.Dimension}, not one of template {template.Name}'s valid realizations");
                }
            }

            foreach (var missing in applicable.Keys.Where(dimension => entry.Selections.All(selection => selection.Dimension != dimension)))
            {
                findings.Add($"{entry.Family.Name}.{entry.Configuration} does not select a realization for {missing}");
            }
        }
    }
}
