namespace DSAExperimentation.Benchmarks;

// Which costs a benchmark's timed region includes (ARCHITECTURE 17.7, 21.5). A benchmark's number means
// nothing until what it measured is stated: a change that looks like a regression can be the workload's
// preparation drifting into the timed region, as Online Stock Span's baseline did when it began timing the
// streaming object (b3a180f7). The flags are costs, not phases of a test:
// - Preparation is building the strategy's own structures from its inputs - a trie, a prefix-sum table, a
//   claimed set - so an arm that calls a factory or an algorithm with LeetCode's raw inputs includes it,
//   and an arm that only uses structures [GlobalSetup] built does not.
// - Validation is checking an answer against a judge, which a benchmark never times.
// - Execution is the algorithm itself.
// - Output is writing the answer in the form the arm returns it.
// Notation parsing, string-to-input conversion and workload generation are outside every scope: they happen
// while the workload is built, never inside a call.
[Flags]
internal enum BenchmarkScope
{
    None = 0,
    Preparation = 1,
    Validation = 2,
    Execution = 4,
    Output = 8,
}

// The scope one arm states for itself when the build-time classifier cannot place it from its calls
// (ARCHITECTURE 17.7). The classifier reads an arm's invocations; an arm whose calls do not settle which
// costs it includes - a hand-rolled loop beside a library call, a delegate whose body the call does not
// name - carries this instead of a guess. On a [Benchmark] method it overrides any classifier entry.
[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = false)]
internal sealed class BenchmarkScopeAttribute(BenchmarkScope scope) : Attribute
{
    public BenchmarkScope Scope { get; } = scope;
}
