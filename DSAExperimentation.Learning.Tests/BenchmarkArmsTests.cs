using System.Reflection;

using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Tests;

// What a benchmark class declares it compares (P1.2): every arm after the [Benchmark(Baseline = true)]
// one is benchmarked against it, in a hand-written harness and a generated catalog class alike.
public sealed partial class BenchmarkArmsTests
{
    private const string KokoHarness = "DSAExperimentation.Benchmarks.ProblemSolutions.KokoEatingBananasBenchmarks.";

    [Fact]
    public void ComparedAgainstBaselines_OfTheKokoHarness_NamesThePredicateArmAgainstTheManualOne()
    {
        var rows = BenchmarkArms.ComparedAgainstBaselines(Assembly.Load("DSAExperimentation.Benchmarks")).ToList();
        var expected = new IndexRow(
            new IndexEnds($"{KokoHarness}PredicateSearch", $"{KokoHarness}ManualBinarySearch"),
            RelationshipKind.BenchmarkedAgainst,
            EvidenceClass.Declared,
            BenchmarkArms.BaselineSource);

        Assert.Contains(expected, rows);
    }

    [Fact]
    public void ComparedAgainstBaselines_StatesOnlyDeclaredComparisons() =>
        Assert.All(
            BenchmarkArms.ComparedAgainstBaselines(Assembly.Load("DSAExperimentation.Benchmarks")),
            row => Assert.Equal(EvidenceClass.Declared, row.Evidence));

    [Fact]
    public void IdentityOf_JoinsTheBenchmarkClassAndArm() =>
        Assert.Equal("System.String.ToString", BenchmarkArms.IdentityOf(typeof(string), MethodNamed(nameof(string.ToString))));

    private static MethodInfo MethodNamed(string name) =>
        typeof(string).GetMethod(name, Type.EmptyTypes)
            ?? throw new InvalidOperationException($"{nameof(String)} declares no {name}.");
}
