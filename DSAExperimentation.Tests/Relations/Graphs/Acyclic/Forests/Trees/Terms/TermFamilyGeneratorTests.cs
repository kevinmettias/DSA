using DSAExperimentation.Generators;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Terms;

// A family the generator cannot read is an error of the build, and so is a reading without a method for one of the cases.
// Each test compiles a small family against the library, with the generator running as it does in the library's own build.
public sealed class TermFamilyGeneratorTests
{
    private const string Family = """
        using System;
        using System.Collections.Generic;
        using System.Collections.Immutable;
        using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Terms;

        namespace Probe;

        [TermFamily]
        public abstract partial record Formula;
        public sealed record Atom([Occurrence] string Name) : Formula;
        public sealed record Every([Binds(nameof(Bodies))] string Variable, Formula Domain, ImmutableArray<Formula> Bodies, int Weight) : Formula;

        """;

    private static readonly Lazy<MetadataReference[]> Platform = new(() =>
        [.. ((string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries)
            .Append(typeof(TermFamilyAttribute).Assembly.Location)
            .Distinct()
            .Select(path => MetadataReference.CreateFromFile(path))]);

    [Fact]
    public void Generate_ADescribedFamily_Compiles() => Assert.Empty(ErrorsOf(Family));

    [Theory]
    [InlineData("public sealed record Constant(string Name) : Formula;", "Name has the type of a name")]
    [InlineData("public sealed record Later(Func<Formula> Body) : Formula;", "Body holds parts inside Func<Formula>")]
    [InlineData("public sealed record Many(List<Formula> Parts) : Formula;", "Parts holds parts inside List<Formula>")]
    [InlineData("public sealed record Only(Atom Atom) : Formula;", "Atom holds parts inside Atom")]
    [InlineData("public record Open(Formula Body) : Formula;", "it is not a sealed record")]
    [InlineData("public sealed record Hidden : Formula { public Hidden(Formula body) { } }", "it is not a sealed record that lists its parts")]
    [InlineData("""public sealed record Some([Binds("Boy")] string Name, Formula Body) : Formula;""", "bind over 'Boy'")]
    [InlineData("public sealed record Some([Binds] string Name, Formula Body) : Formula;", "bind over ''")]
    [InlineData("public sealed record Two([Binds(nameof(Body))] string First, [Binds(nameof(Body))] string Second, Formula Body) : Formula;", "binds more than one name")]
    [InlineData("public sealed record Indexed([Occurrence] string Name, int Index) : Formula;", "has other parameters too")]
    [InlineData("public sealed record Counted([Label] int Count) : Formula;", "not the type of the family's names")]
    public void Generate_ACaseThatIsNotDescribed_FailsTheBuild(string added, string reason) =>
        Assert.Contains(ErrorsOf(Family + added), error => error.StartsWith("DSATERM002", StringComparison.Ordinal) && error.Contains(reason, StringComparison.Ordinal));

    [Theory]
    [InlineData("[TermFamily] public abstract record Closed; public sealed record Leaf : Closed;", "not an abstract partial record")]
    [InlineData("[TermFamily] public abstract partial record Boxed<T>; public sealed record Leaf<T>(T Value) : Boxed<T>;", "it is generic")]
    [InlineData("[TermFamily] public abstract partial record Counted; public sealed record Number([Occurrence] int Id) : Counted; public sealed record Bound([Binds(nameof(Body))] int Id, Counted Body) : Counted;", "names that are not strings")]
    public void Generate_AFamilyThatCannotBeDescribed_FailsTheBuild(string added, string reason) =>
        Assert.Contains(ErrorsOf(Family + added), error => error.StartsWith("DSATERM001", StringComparison.Ordinal) && error.Contains(reason, StringComparison.Ordinal));

    // The reading knew both cases until a third was added.
    [Fact]
    public void Generate_AReadingWithoutAMethodForACase_DoesNotCompile()
    {
        const string Reading = """
            public sealed class Size : Formula.IReading<int>
            {
                public int Atom(string name) => 1;
                public int Every(string variable, int domain, ReadOnlySpan<int> bodies, int weight) => domain + bodies.Length;
            }

            """;

        Assert.Empty(ErrorsOf(Family + Reading));
        Assert.Contains(
            ErrorsOf(Family + Reading + "public sealed record Not(Formula Body) : Formula;"),
            error => error.Contains("CS0535", StringComparison.Ordinal) && error.Contains("Not(int)", StringComparison.Ordinal));
    }

    private static IReadOnlyList<string> ErrorsOf(string source)
    {
        var options = new CSharpParseOptions(LanguageVersion.CSharp14);
        var compilation = CSharpCompilation.Create(
            "Probe", [CSharpSyntaxTree.ParseText(source, options)], Platform.Value,
            new(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));
        CSharpGeneratorDriver.Create([new TermFamilyGenerator().AsSourceGenerator()], parseOptions: options)
            .RunGeneratorsAndUpdateCompilation(compilation, out var completed, out var reported);

        return [.. reported.Concat(completed.GetDiagnostics()).Where(found => found.Severity == DiagnosticSeverity.Error).Select(found => $"{found.Id}: {found.GetMessage()}")];
    }
}
