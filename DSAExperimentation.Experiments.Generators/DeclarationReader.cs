using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Experiments.Generators;

// A family's declarations as the generators read them, from metadata (phase 5, P5.2 and P5.3): the family a marked
// class names, what the family's FamilyAttribute names, and each factory's ConfigurationAttribute - its name, whether
// its status is Verified or Measured (both run by its family's law suite), and its flags. Attributes are matched by
// full name and an enum argument by its member's name, so the generators depend on neither the declarations assembly
// nor an ordinal.
internal static class DeclarationReader
{
    private const string Declarations = "DSAExperimentation.Experiments.Declarations";
    private const string FamilyAttribute = $"{Declarations}.FamilyAttribute";
    private const string ConfigurationAttribute = $"{Declarations}.ConfigurationAttribute";
    private const string Verified = "Verified";
    private const string Measured = "Measured";
    private const string LawSuiteArgument = "LawSuite";
    private const string LawSuiteArgumentsArgument = "LawSuiteArguments";
    private const string TemplateArgument = "Template";
    private const string ArmNameArgument = "ArmName";
    private const string ReasonArgument = "Reason";
    private const int NameArgument = 0;
    private const int StatusArgument = 3;

    /// <summary>The family the marking attribute names, if it names one.</summary>
    public static INamedTypeSymbol? FamilyOf(GeneratorAttributeSyntaxContext attributed) =>
        attributed.Attributes.FirstOrDefault()?.ConstructorArguments.FirstOrDefault().Value as INamedTypeSymbol;

    /// <summary>A string the family's FamilyAttribute sets, such as its law suite's or benchmark class's name.</summary>
    public static string? FamilyArgument(INamedTypeSymbol family, string argument) =>
        AttributeOf(family, FamilyAttribute)?.NamedArguments.FirstOrDefault(named => named.Key == argument).Value.Value as string;

    /// <summary>Each factory of the family that declares a configuration, with its attribute, in declaration order.</summary>
    public static IEnumerable<(IMethodSymbol Factory, AttributeData Facts)> ConfigurationsOf(INamedTypeSymbol family)
    {
        foreach (var factory in family.GetMembers().OfType<IMethodSymbol>())
        {
            if (AttributeOf(factory, ConfigurationAttribute) is { } facts)
            {
                yield return (factory, facts);
            }
        }
    }

    /// <summary>The configuration's declared name, or its factory's when the attribute gives none.</summary>
    public static string NameOf(IMethodSymbol factory, AttributeData facts) =>
        facts.ConstructorArguments.Length > NameArgument && facts.ConstructorArguments[NameArgument].Value is string name
            ? name
            : factory.Name;

    /// <summary>Whether the configuration is declared Verified (or Measured over a law suite, with no Reason for lacking
    /// one), read by the name of the enum member its status holds.</summary>
    public static bool IsVerified(AttributeData facts) =>
        facts.ConstructorArguments.Length > StatusArgument
        && facts.ConstructorArguments[StatusArgument] is { Type: INamedTypeSymbol status, Value: { } value }
        && (IsNamed(status, value, Verified)
            || (IsNamed(status, value, Measured)
                && !facts.NamedArguments.Any(named => named.Key == ReasonArgument)));

    private static bool IsNamed(INamedTypeSymbol status, object value, string member) =>
        status.GetMembers().OfType<IFieldSymbol>().Any(field => field.Name == member && Equals(field.ConstantValue, value));

    /// <summary>Whether a flag the configuration's attribute sets by name, such as Benchmarked or Baseline, is true.</summary>
    public static bool IsSet(AttributeData facts, string flag) =>
        facts.NamedArguments.Any(named => named.Key == flag && named.Value.Value is true);

    /// <summary>The refined law suite a configuration names, or null when it runs its family's default.</summary>
    public static string? LawSuiteOf(AttributeData facts) =>
        facts.NamedArguments.FirstOrDefault(named => named.Key == LawSuiteArgument).Value.Value as string;

    /// <summary>The [ArmTemplate] method a configuration names, or null when it uses the benchmark's default.</summary>
    public static string? TemplateOf(AttributeData facts) =>
        facts.NamedArguments.FirstOrDefault(named => named.Key == TemplateArgument).Value.Value as string;

    /// <summary>The benchmark arm's name a configuration overrides, or null when it uses the configuration's name.</summary>
    public static string? ArmNameOf(AttributeData facts) =>
        facts.NamedArguments.FirstOrDefault(named => named.Key == ArmNameArgument).Value.Value as string;

    /// <summary>The generic arguments a configuration's declaration supplies the law suite after the factory's return
    /// type, such as the order a priority queue ranks by; empty when none are given.</summary>
    public static IReadOnlyList<ITypeSymbol> LawSuiteArgumentsOf(AttributeData facts)
    {
        var named = facts.NamedArguments.FirstOrDefault(argument => argument.Key == LawSuiteArgumentsArgument);

        return named.Value.Kind == TypedConstantKind.Array
            ? [.. named.Value.Values.Select(value => value.Value).OfType<ITypeSymbol>()]
            : [];
    }

    private static AttributeData? AttributeOf(ISymbol symbol, string attribute) =>
        symbol.GetAttributes().FirstOrDefault(data => data.AttributeClass?.ToDisplayString() == attribute);
}
