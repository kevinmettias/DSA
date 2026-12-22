using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DSAExperimentation.Tests.Architecture;

// What counts as a copy, stated as probes: a problem's constants compiled against the real library,
// beside a stand-in for the LeetCode tier's root, each planting one value a composed arm might repeat.
public sealed partial class LibraryValueCopiesTests
{
    // Revolution shares no word with AngleUnits.FullTurnDegrees, so only its value can match.
    private const string RevolutionCopy = "private const double Revolution = 360.0;";

    [Fact]
    public void In_DistinctiveValueTheLibraryStates_IsACopy()
        => Assert.Contains(
            new LibraryValueCopies.Copy(
                "DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution.Revolution", "DSAExperimentation.Domain.Mathematics.Topology.AngleUnits.FullTurnDegrees"),
            CopiesIn(RevolutionCopy));

    [Fact]
    public void In_IntegerOfAnotherWidth_IsACopy()
        => Assert.Contains(
            new LibraryValueCopies.Copy("DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution.Modulus", "DSAExperimentation.LeetCode.ProbeRoot.Prime"),
            CopiesIn("private const int Modulus = 1_000_000_007;"));

    // Small numbers mean many things, so a 3 with no word in common with a library 3 is not a copy.
    [Fact]
    public void In_SmallValueWithNoSharedWord_IsNoCopy()
        => Assert.Empty(CopiesIn("private const int Columns = 3;"));

    [Fact]
    public void In_SmallValueSharingASubjectWord_IsACopy()
        => Assert.Contains(
            new LibraryValueCopies.Copy("DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution.ChessBoardWidth", "DSAExperimentation.Domain.Games.Chess.ChessRules.BoardSize"),
            CopiesIn("private const int ChessBoardWidth = 8;"));

    // Size names a role, not a subject: a GridSize of 9 shares no subject with a sudoku board's 9.
    [Fact]
    public void In_SmallValueSharingOnlyARoleWord_IsNoCopy()
        => Assert.Empty(CopiesIn("private const int GridSize = 9;"));

    // No names a role too: a -1 that marks a missing greater element is not a parent array's root.
    [Fact]
    public void In_SmallIntegerSharingOnlyTheWordNo_IsNoCopy()
        => Assert.Empty(CopiesIn("private const int NoGreaterElement = -1;"));

    // Factor names a role too: a scale of 2 is not AlgorithmConstants' halving factor.
    [Fact]
    public void In_SmallValueSharingOnlyFactor_IsNoCopy()
        => Assert.Empty(CopiesIn("private const int ScaleFactor = 2;"));

    // An enum's numbers are its encoding: a local heading enum does not copy CompassHeading's.
    [Fact]
    public void In_EnumMember_IsNoCopy()
        => Assert.Empty(CopiesIn("private enum Heading { North, East, South, West }"));

    [Fact]
    public void In_ConstantOfTheTierRoot_IsNoCopy()
        => Assert.DoesNotContain(CopiesIn(string.Empty), copy => copy.Name.StartsWith("DSAExperimentation.LeetCode.ProbeRoot", StringComparison.Ordinal));

    // A power of ten in a solution counts on its value, as any larger number does: 1,000 is a
    // per mille.
    [Fact]
    public void In_PowerOfTen_IsACopy()
        => Assert.Contains(
            new LibraryValueCopies.Copy("DSAExperimentation.LeetCode.Solutions.Probe.ProbeSolution.Bound", "DSAExperimentation.Domain.Mathematics.Algebra.Numerals.Permille.PartsPerWhole"),
            CopiesIn("private const int Bound = 1_000;"));

    // The harness's copies count as a solution's do: 26 shares no word with EnglishLetters.Size.
    [Fact]
    public void InHarness_DistinctiveValueTheLibraryStates_IsACopy()
        => Assert.Contains(
            new LibraryValueCopies.Copy("DSAExperimentation.Benchmarks.Probe.ProbeBenchmarks.AlphabetSize", "DSAExperimentation.Domain.Language.English.EnglishLetters.Size"),
            HarnessCopiesIn("private const int AlphabetSize = 26;"));

    // In the harness a power of ten is most often a workload's size or bound, so it needs a shared
    // word.
    [Fact]
    public void InHarness_PowerOfTenWithNoSharedWord_IsNoCopy()
        => Assert.Empty(HarnessCopiesIn("private const int ValueUpperBound = 1_000;"));

    [Fact]
    public void InHarness_PowerOfTenSharingASubjectWord_IsACopy()
        => Assert.Contains(
            new LibraryValueCopies.Copy("DSAExperimentation.Benchmarks.Probe.ProbeBenchmarks.PermilleScale", "DSAExperimentation.Domain.Mathematics.Algebra.Numerals.Permille.PartsPerWhole"),
            HarnessCopiesIn("private const int PermilleScale = 1_000;"));

    // The probe stands in for both the conventions and the solutions: each side reads its own namespace.
    private static IReadOnlyList<LibraryValueCopies.Copy> CopiesIn(string solutionMembers)
    {
        var probe = ProbeCompilation(ProbeSource(solutionMembers));

        return LibraryValueCopies.In(RepositoryCompilation.Framework, probe, probe);
    }

    // The probe stands in for the conventions and the benchmark harness, as above.
    private static IReadOnlyList<LibraryValueCopies.Copy> HarnessCopiesIn(string harnessMembers)
    {
        var probe = ProbeCompilation(HarnessProbeSource(harnessMembers));

        return LibraryValueCopies.InHarness(RepositoryCompilation.Framework, probe, probe);
    }

    // The probe compiled against what the solution project compiles against. A probe that does not
    // compile would find nothing, so it fails here instead.
    private static CSharpCompilation ProbeCompilation(string source)
    {
        var probe = CSharpCompilation.Create(
            "Probe",
            [CSharpSyntaxTree.ParseText(source, new CSharpParseOptions(LanguageVersion.CSharp14))],
            RepositoryCompilation.Solutions.References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable));

        AssertCompiles(probe);

        return probe;
    }

    private static void AssertCompiles(Compilation probe)
    {
        var errors = probe.GetDiagnostics().Where(diagnostic => diagnostic.Severity == DiagnosticSeverity.Error).ToList();

        Assert.True(errors.Count == 0, string.Join(Environment.NewLine, errors));
    }

    // A problem's solution class, and a public constant at the tier's root as LeetCodeModulus is.
    private static string ProbeSource(string solutionMembers)
        => $$"""
            namespace DSAExperimentation.LeetCode
            {
                public static class ProbeRoot
                {
                    public const long Prime = 1_000_000_007;
                }
            }

            namespace DSAExperimentation.LeetCode.Solutions.Probe
            {
                internal static class ProbeSolution
                {
            {{solutionMembers}}
                }
            }
            """;

    // A benchmark class in the harness's namespace, beside the same tier-root constant.
    private static string HarnessProbeSource(string harnessMembers)
        => $$"""
            namespace DSAExperimentation.LeetCode
            {
                public static class ProbeRoot
                {
                    public const long Prime = 1_000_000_007;
                }
            }

            namespace DSAExperimentation.Benchmarks.Probe
            {
                internal static class ProbeBenchmarks
                {
            {{harnessMembers}}
                }
            }
            """;
}
