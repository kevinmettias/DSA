using System.Reflection;

namespace DSAExperimentation.Experiments.Declarations;

// Reads every family this assembly declares (phase 5, P5.1): the classes marked Family, and on each the static methods
// marked Configuration, in metadata order. Reflection is the declaration tests' and the index's way in; nothing timed
// calls it, and phase 5's generator reads the same attributes through the compiler instead.
/// <summary>Reads the families and configurations this assembly declares.</summary>
public static class FamilyDeclarations
{
    /// <summary>Gets every declared family, ordered by its declaring class's name.</summary>
    public static IReadOnlyList<DeclaredFamily> All { get; } = Read();

    private static List<DeclaredFamily> Read() =>
    [
        .. typeof(FamilyDeclarations).Assembly.GetTypes()
            .Select(FamilyOf)
            .OfType<DeclaredFamily>()
            .OrderBy(family => family.Declaration.Name, StringComparer.Ordinal),
    ];

    // The family a type declares, or nothing when it declares none.
    private static DeclaredFamily? FamilyOf(Type type)
    {
        if (type.GetCustomAttribute<FamilyAttribute>() is not { } facts)
        {
            return null;
        }

        return new DeclaredFamily(type, facts, ConfigurationsOf(type));
    }

    private static List<DeclaredConfiguration> ConfigurationsOf(Type declaration) =>
    [
        .. declaration.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .OrderBy(method => method.MetadataToken)
            .Select(ConfigurationOf)
            .OfType<DeclaredConfiguration>(),
    ];

    // The configuration a factory method declares, or nothing when it declares none.
    private static DeclaredConfiguration? ConfigurationOf(MethodInfo method)
    {
        if (method.GetCustomAttribute<ConfigurationAttribute>() is not { } facts)
        {
            return null;
        }

        return new DeclaredConfiguration(facts.Name, method.ReturnType, facts, method);
    }
}
