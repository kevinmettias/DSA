using System.Globalization;
using System.Reflection;

using BenchmarkDotNet.Attributes;

using DSAExperimentation.Benchmarks.StrategySwaps;
using DSAExperimentation.Benchmarks.Tests.StrategySwaps;

namespace DSAExperimentation.Benchmarks.Tests;

// The `peak-case` verb's arguments (ARCHITECTURE 21.14): a hand-written benchmark class and an index among its cases,
// which are one per arm and parameter combination; anything else is a usage error. Its readings are PeakWorkingSetTests'
// subject.
public sealed partial class PeakWorkingSetCaseCommandTests
{
    private const string KnownClass = nameof(WindowAggregateImplementationBenchmarks);
    private const string UnknownClass = "NoSuchBenchmarks";
    private const string NotAnIndex = "first";
    private const string NegativeIndex = "-1";
    private const string FirstIndex = "0";

    // No index, an index that is not a number, a negative one, one past the class's last case, and an unknown class.
    public static TheoryData<string[]> BadArguments { get; } = new()
    {
        new[] { KnownClass },
        new[] { KnownClass, NotAnIndex },
        new[] { KnownClass, NegativeIndex },
        new[] { KnownClass, PeakWorkingSetCaseCommand.CasesOf(typeof(WindowAggregateImplementationBenchmarks)).Count.ToString(CultureInfo.InvariantCulture) },
        new[] { UnknownClass, FirstIndex },
    };

    [Fact]
    public void IsAskedFor_TheCaseVerb_IsTrue() => Assert.True(PeakWorkingSetCaseCommand.IsAskedFor([PeakWorkingSetCaseCommand.Name]));

    [Theory]
    [MemberData(nameof(BadArguments))]
    public void Run_WithoutAKnownClassAndAnIndexAmongItsCases_IsAUsageError(string[] arguments)
    {
        var error = new StringWriter();

        Assert.Equal(PeakWorkingSetCommand.UsageError, PeakWorkingSetCaseCommand.Run([PeakWorkingSetCaseCommand.Name, .. arguments], TextWriter.Null, error));
        Assert.NotEmpty(error.ToString());
    }

    [Fact]
    public void KnownTypes_AreTheHandWrittenBenchmarkClassesByName()
    {
        var known = PeakWorkingSetCaseCommand.KnownTypes();

        Assert.Equal(WorkloadFingerprintLines.Types().Count(), known.Count);
        Assert.Equal(typeof(WindowAggregateImplementationBenchmarks), known[KnownClass]);
    }

    [Fact]
    public void CasesOf_AClass_IsOneCasePerArmAndWidth()
    {
        var arms = typeof(WindowAggregateImplementationBenchmarks).GetMethods().Count(method => method.IsDefined(typeof(BenchmarkAttribute)));

        Assert.Equal(arms * WindowAggregateImplementationBenchmarksTests.Widths.Count, PeakWorkingSetCaseCommand.CasesOf(typeof(WindowAggregateImplementationBenchmarks)).Count);
    }
}
