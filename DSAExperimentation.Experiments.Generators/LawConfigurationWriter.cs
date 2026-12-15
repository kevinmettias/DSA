using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Experiments.Generators;

// One marked class's law configurations, read from its family's declarations. The family's FamilyAttribute names its
// law suite (LawSuiteShape); each factory carrying a ConfigurationAttribute whose status is Verified becomes one
// configuration (LawText). A configuration declared anything else is no law configuration and is not written. A class
// or family the writer cannot read becomes an #error naming the class marked.
internal static class LawConfigurationWriter
{
    private const string Declarations = "DSAExperimentation.Experiments.Declarations";
    private const string FamilyAttribute = $"{Declarations}.FamilyAttribute";
    private const string ConfigurationAttribute = $"{Declarations}.ConfigurationAttribute";
    private const string LawSuiteArgument = "LawSuite";
    private const string Verified = "Verified";
    private const int NameArgument = 0;
    private const int StatusArgument = 3;

    /// <summary>The marked class's hint name and generated part.</summary>
    public static (string HintName, string Text) Write(GeneratorAttributeSyntaxContext attributed)
    {
        if (attributed.TargetSymbol is not INamedTypeSymbol holder)
        {
            return (LawGeneratorConstants.HintName, LawText.Refusal(attributed.TargetSymbol, LawGeneratorConstants.MarksNoClass));
        }

        var family = attributed.Attributes.FirstOrDefault()?.ConstructorArguments.FirstOrDefault().Value as INamedTypeSymbol;

        return (LawText.HintOf(holder), TextOf(holder, family, attributed.SemanticModel.Compilation));
    }

    private static string TextOf(INamedTypeSymbol holder, INamedTypeSymbol? family, Compilation compilation)
    {
        if (family is null)
        {
            return LawText.Refusal(holder, LawGeneratorConstants.NamesNoFamily);
        }

        if (holder.ContainingType is not null)
        {
            return LawText.Refusal(holder, LawGeneratorConstants.IsNested);
        }

        var lawSuite = LawSuiteOf(family);

        if (lawSuite is null || LawSuiteShape.Find(compilation, lawSuite) is not { } suite)
        {
            return LawText.Refusal(holder, $"names {family.Name}, whose law suite '{lawSuite}' is no generic abstract class of one type parameter declaring an abstract Create here");
        }

        return LawText.Holder(holder, family, lawSuite, family.GetMembers().OfType<IMethodSymbol>().SelectMany(factory => ConfigurationsOf(factory, suite)));
    }

    private static string? LawSuiteOf(INamedTypeSymbol family) =>
        AttributeOf(family, FamilyAttribute)?.NamedArguments.FirstOrDefault(argument => argument.Key == LawSuiteArgument).Value.Value as string;

    // The factory's configuration, if it declares one Verified.
    private static IEnumerable<string> ConfigurationsOf(IMethodSymbol factory, LawSuiteShape suite)
    {
        if (AttributeOf(factory, ConfigurationAttribute) is not { } facts || !IsVerified(facts))
        {
            yield break;
        }

        var name = NameOf(factory, facts);

        yield return LawText.Configuration(name, factory, suite);
    }

    // The status argument read by the name of the enum member it holds, so the generator depends on no ordinal.
    private static bool IsVerified(AttributeData configuration) =>
        configuration.ConstructorArguments.Length > StatusArgument
        && configuration.ConstructorArguments[StatusArgument] is { Type: INamedTypeSymbol status, Value: { } value }
        && status.GetMembers(Verified).OfType<IFieldSymbol>().Any(field => Equals(field.ConstantValue, value));

    private static string NameOf(IMethodSymbol factory, AttributeData configuration) =>
        configuration.ConstructorArguments.Length > NameArgument && configuration.ConstructorArguments[NameArgument].Value is string name
            ? name
            : factory.Name;

    private static AttributeData? AttributeOf(ISymbol symbol, string attribute) =>
        symbol.GetAttributes().FirstOrDefault(data => data.AttributeClass?.ToDisplayString() == attribute);
}
