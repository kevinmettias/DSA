using DSAExperimentation.Generators;
using DSAExperimentation.Values.Quantities;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DSAExperimentation.Tests.Values.Quantities;

// A formula with the wrong units is an error of the build, and so is a kind whose own marks do not agree. Each test compiles
// a few kinds against the library, with the generator running as it does in the library's own build.
public sealed class QuantityKindGeneratorTests
{
    private const string Kinds = """
        using System;
        using DSAExperimentation.Values.Quantities;

        namespace Probe;

        [BaseQuantity("m")] public readonly partial struct Way { public static DimensionVector Dimension => DimensionVector.LengthUnit; }
        [BaseQuantity("s")] public readonly partial struct Time { public static DimensionVector Dimension => DimensionVector.TimeUnit; }
        [BaseQuantity("kg")] public readonly partial struct Mass { public static DimensionVector Dimension => DimensionVector.MassUnit; }
        [Quotient<Way, Time>] public readonly partial struct Speed;
        [Quotient<Speed, Time>] public readonly partial struct Gain;
        [Product<Mass, Gain>] public readonly partial struct Push;
        [Reciprocal<Time>] public readonly partial struct Often;
        [Product<Way, Way>] public readonly partial struct Square;

        """;

    private const string NoOperator = "cannot be applied to operands of type";

    private static readonly Lazy<MetadataReference[]> Platform = new(() =>
        [.. ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Append(typeof(BaseQuantityAttribute).Assembly.Location)
            .Distinct()
            .Select(path => MetadataReference.CreateFromFile(path))]);

    [Theory]
    [InlineData("Quantity<Speed, double> Of(Quantity<Way, double> way, Quantity<Time, double> time) => way / time;")]
    [InlineData("Quantity<Time, double> Of(Quantity<Way, double> way, Quantity<Speed, double> speed) => way / speed;")]
    [InlineData("Quantity<Way, double> Of(Quantity<Time, double> time, Quantity<Speed, double> speed) => time * speed;")]
    [InlineData("Quantity<Push, decimal> Of(Quantity<Mass, decimal> mass, Quantity<Gain, decimal> gain) => gain * mass;")]
    [InlineData("Quantity<Often, double> Of(Quantity<Time, double> time) => 2.0 / time;")]
    [InlineData("double Of(Quantity<Time, double> time, Quantity<Often, double> often) => often * time;")]
    [InlineData("Quantity<Way, double> Of(Quantity<Square, double> square) => square.SquareRoot();")]
    public void Generate_AFormulaWhoseUnitsComeOut_Compiles(string formula) =>
        Assert.Empty(ErrorsOf($"{Kinds}public static class Laws {{ public static {formula} }}"));

    [Theory]
    [InlineData("Quantity<Way, double> Of(Quantity<Way, double> way, Quantity<Time, double> time) => way + time;", NoOperator)]
    [InlineData("Quantity<Way, double> Of(Quantity<Way, double> way) => way + 1.0;", NoOperator)]
    [InlineData("bool Of(Quantity<Way, double> way, Quantity<Time, double> time) => way < time;", NoOperator)]
    [InlineData("Quantity<Push, double> Of(Quantity<Mass, double> mass, Quantity<Speed, double> speed) => mass * speed;", NoOperator)]
    [InlineData("Quantity<Gain, double> Of(Quantity<Way, double> way, Quantity<Time, double> time) => way / time;", "Cannot implicitly convert type")]
    [InlineData("double Of(Quantity<Way, double> way) => way;", "Cannot implicitly convert type")]
    public void Generate_AFormulaWhoseUnitsDoNot_FailsTheBuild(string formula, string error) =>
        Assert.Contains(error, Assert.Single(ErrorsOf($"{Kinds}public static class Laws {{ public static {formula} }}")), StringComparison.Ordinal);

    [Theory]
    [InlineData("[Quotient<Way, Time>, Product<Way, Way>] public readonly partial struct Wrong;", "DSAQTY002", "its unit is m·s⁻¹ and theirs make m²")]
    [InlineData("[Product<Way, Way>, Reciprocal<Time>] public readonly partial struct Wrong;", "DSAQTY002", "A number cannot be Wrong times Time")]
    [InlineData("[Product<Mass, Gain>] public readonly partial struct Pull;", "DSAQTY003", "Mass times Gain would be both Push and Pull")]
    [InlineData("[Reciprocal<Time>] public readonly partial struct Decay;", "DSAQTY003", "A number over Time would be both Often and Decay")]
    [InlineData("[Product<Wrong, Way>] public readonly partial struct Wrong;", "DSAQTY001", "does not lead back to base quantities")]
    [InlineData("[Product<int, Way>] public readonly partial struct Wrong;", "DSAQTY001", "does not lead back to base quantities")]
    [InlineData("[Quotient<Way, Time>, Product<Way, int>] public readonly partial struct Wrong;", "DSAQTY001", "names something that is not a kind of quantity")]
    [InlineData("""[BaseQuantity("m")] public readonly partial struct Wrong { public static DimensionVector Dimension => default; }""", "DSAQTY001", "has the unit m already")]
    [InlineData("[Quotient<Time, Way>] public readonly struct Wrong;", "DSAQTY001", "not a partial struct")]
    public void Generate_AKindWhoseMarksDoNotAgree_FailsTheBuild(string kind, string error, string reason) =>
        Assert.Contains(ErrorsOf(Kinds + kind), found => found.StartsWith(error, StringComparison.Ordinal) && found.Contains(reason, StringComparison.Ordinal));

    // Two kinds with one unit stay two kinds, as long as no two others make both.
    [Fact]
    public void Generate_TwoKindsWithOneUnit_AreNotTheSame()
    {
        const string turning = """
            [BaseQuantity("rad")] public readonly partial struct Angle { public static DimensionVector Dimension => DimensionVector.Identity; }
            [Quotient<Angle, Time>] public readonly partial struct Turning;

            """;

        Assert.Empty(ErrorsOf(Kinds + turning));
        Assert.Contains(
            NoOperator,
            Assert.Single(ErrorsOf($"{Kinds}{turning}public static class Laws {{ public static object Of(Quantity<Often, double> often, Quantity<Turning, double> turning) => often + turning; }}")),
            StringComparison.Ordinal);
    }

    private static IReadOnlyList<string> ErrorsOf(string source)
    {
        var options = new CSharpParseOptions(LanguageVersion.CSharp14);
        var compilation = CSharpCompilation.Create(
            "Probe", [CSharpSyntaxTree.ParseText(source, options)], Platform.Value,
            new(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
        CSharpGeneratorDriver.Create([new QuantityKindGenerator().AsSourceGenerator()], parseOptions: options)
            .RunGeneratorsAndUpdateCompilation(compilation, out var completed, out var reported);

        return [.. reported.Concat(completed.GetDiagnostics()).Where(found => found.Severity == DiagnosticSeverity.Error).Select(found => $"{found.Id}: {found.GetMessage()}")];
    }
}
