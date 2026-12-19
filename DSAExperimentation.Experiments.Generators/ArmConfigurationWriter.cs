using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;

namespace DSAExperimentation.Experiments.Generators;

// One marked benchmark class's arms, read from its family's declarations (DeclarationReader): each factory whose
// configuration is declared benchmarked becomes one arm (ArmText), its template's body (ArmTemplate) over the factory's
// closed type and call, the configuration declared the baseline marked so. Every factory parameter is bound in the
// marked class (MemberBinding), since an arm takes none. A class or family the writer cannot read becomes an #error
// naming the class marked.
internal static class ArmConfigurationWriter
{
    private const string Benchmarked = "Benchmarked";
    private const string Baseline = "Baseline";

    /// <summary>The marked class's hint name and generated part.</summary>
    public static (string HintName, string Text) Write(GeneratorAttributeSyntaxContext attributed)
    {
        if (attributed.TargetSymbol is not INamedTypeSymbol holder)
        {
            return (ArmGeneratorConstants.HintName, ArmText.Refusal(attributed.TargetSymbol, ArmGeneratorConstants.MarksNoClass));
        }

        var family = DeclarationReader.FamilyOf(attributed);

        return (ArmText.HintOf(holder), TextOf(holder, family));
    }

    private static string TextOf(INamedTypeSymbol holder, INamedTypeSymbol? family)
    {
        if (family is null)
        {
            return ArmText.Refusal(holder, ArmGeneratorConstants.NamesNoFamily);
        }

        if (holder.ContainingType is not null)
        {
            return ArmText.Refusal(holder, ArmGeneratorConstants.IsNested);
        }

        var arms = new List<string>();
        var fields = new List<string>();
        var assignments = new List<string>();
        var preparation = DeclarationReader.FamilyArgument(family, "Preparation");
        ArmTemplate? firstTemplate = null;

        foreach (var declared in DeclarationReader.ConfigurationsOf(family).Where(declared => DeclarationReader.IsSet(declared.Facts, Benchmarked)))
        {
            var template = ArmTemplate.Find(holder, DeclarationReader.TemplateOf(declared.Facts));

            if (template is null)
            {
                return ArmText.Refusal(holder, ArmGeneratorConstants.HasNoTemplate);
            }

            firstTemplate ??= template;
            var extra = DeclarationReader.LawSuiteArgumentsOf(declared.Facts);
            var expectedExtra = template.TypeParameterCount == 0 ? 0 : template.ExtraTypeParameterCount;

            if (expectedExtra != extra.Count)
            {
                return ArmText.Refusal(
                    holder,
                    $"names {family.Name}, whose arm template {template.Name} declares {template.TypeParameterCount} type parameters, but {DeclarationReader.NameOf(declared.Factory, declared.Facts)} supplies {extra.Count} extra type arguments");
            }

            var name = DeclarationReader.ArmNameOf(declared.Facts) ?? DeclarationReader.NameOf(declared.Factory, declared.Facts);
            var closed = declared.Factory.ReturnType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
            var call = FactoryCall(declared.Factory, holder);

            if (template.Prepared)
            {
                var field = ArmText.Field(name);
                fields.Add($"    private {closed} {field} = default!;");
                assignments.Add($"        {field} = {(preparation is null ? call : $"{preparation}({call})")};");
                arms.Add(ArmText.Arm(name, DeclarationReader.IsSet(declared.Facts, Baseline), template, (closed, field), extra));
            }
            else
            {
                arms.Add(ArmText.Arm(name, DeclarationReader.IsSet(declared.Facts, Baseline), template, (closed, call), extra));
            }
        }

        if (firstTemplate is null)
        {
            return ArmText.Refusal(holder, ArmGeneratorConstants.HasNoTemplate);
        }

        return ArmText.Holder(holder, family, firstTemplate, arms, MembersOf(fields, assignments));
    }

    private static string FactoryCall(IMethodSymbol factory, INamedTypeSymbol holder)
    {
        var arguments = MemberBinding.ArgumentsFor(factory, [], [holder]);

        return $"{factory.ContainingType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.{factory.Name}({arguments})";
    }

    // The prepared benchmark's fields and the method that builds each configuration into its field once.
    private static string MembersOf(IReadOnlyList<string> fields, IReadOnlyList<string> assignments)
    {
        if (fields.Count == 0)
        {
            return string.Empty;
        }

        var members = new System.Text.StringBuilder();

        foreach (var field in fields)
        {
            members.Append(field).Append('\n');
        }

        members.Append("\n    private void PrepareDeclaredConfigurations()\n    {\n");

        foreach (var assignment in assignments)
        {
            members.Append(assignment).Append('\n');
        }

        return members.Append("    }\n\n").ToString();
    }
}
