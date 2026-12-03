namespace DSAExperimentation.Benchmarks.Generators;

// The text every generated class is written with, declared once so the two writers cannot drift apart: a
// template's lines end in a bare newline whatever the checkout, so no generated source file carries CRLF
// from the machine that built it.
internal static class GeneratorText
{
    public const string NewLine = "\n";

    // Every generated arm calls its strategy with LeetCode's inputs, read once in [GlobalSetup], or makes
    // the strategy's object and replays the case's calls on it, so its timed region is the strategy's
    // preparation from those inputs, its execution, and its answer's output (ARCHITECTURE 17.7, 21.5). It
    // states that itself because no generator can see another's output, so the build-time classifier over
    // hand-written arms never sees the class.
    public const string ScopeMark = "[global::DSAExperimentation.Benchmarks.BenchmarkScopeAttribute(global::DSAExperimentation.Benchmarks.BenchmarkScope.Preparation | global::DSAExperimentation.Benchmarks.BenchmarkScope.Execution | global::DSAExperimentation.Benchmarks.BenchmarkScope.Output)]";
}
