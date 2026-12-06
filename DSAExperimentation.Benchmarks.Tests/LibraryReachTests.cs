using System.Reflection;
using DSAExperimentation.Algorithms.Sequences.Searching;


namespace DSAExperimentation.Benchmarks.Tests;

// The library types a method's IL reaches (P1.2): the walk the benchmark categories and the learning
// project's derived index share, proved over probe methods of this test class rather than claimed.
public sealed partial class LibraryReachTests
{
    [Fact]
    public void LibraryTypesReachedFrom_APredicateSearchCall_NamesTheSearch()
    {
        var reached = LibraryReach.LibraryTypesReachedFrom(MethodNamed(nameof(SearchFor)));

        Assert.Contains(typeof(MonotonePredicateSearch), reached);
    }

    [Fact]
    public void LibraryTypesReachedFrom_AMethodThatCallsNoLibraryCode_ReachesNothing() =>
        Assert.Empty(LibraryReach.LibraryTypesReachedFrom(MethodNamed(nameof(AddOne))));

    private static int SearchFor(int[] values) =>
        MonotonePredicateSearch.FirstTrue(0, values.Length, new AnySpeed());

    private static int AddOne(int value) => value + 1;

    private static MethodInfo MethodNamed(string name) =>
        typeof(LibraryReachTests).GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new InvalidOperationException($"The test class declares no {name}.");

    private readonly struct AnySpeed : IMonotonePredicate<int>
    {
        public bool IsSatisfiedBy(int value) => true;
    }
}
