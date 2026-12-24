using DSAExperimentation.DataStructures.Sequences.Cursors;
using DSAExperimentation.Experiments.Declarations;

namespace DSAExperimentation.Experiments.Families.Sequences;

// The cursor sequences (program S; phase 5): the two stacks, the indexed store and the gap buffer, each running
// CursorSequenceLawTests and the editing-session benchmark.
/// <summary>The cursor sequence family's configurations.</summary>
[Family(typeof(ICursorSequence<int>), LawSuite = "CursorSequenceLawTests", Benchmark = "CursorSequenceImplementationBenchmarks")]
[UnbuiltConfiguration(
    "OverRandomAccessStore",
    Rung.Closed,
    ConfigurationRole.General,
    ConfigurationStatus.Possible,
    "A form over any growable random-access sequence would vary the storage alone, and no measurement shows that the storage matters here.")]
public static class CursorSequenceConfigurations
{
    /// <summary>The two stacks.</summary>
    /// <returns>An empty cursor sequence.</returns>
    [Configuration("TwoStacks", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true, Baseline = true)]
    public static CursorSequence<int> TwoStacks() => new();

    /// <summary>The indexed store.</summary>
    /// <returns>An empty cursor sequence.</returns>
    [Configuration("Indexed", Rung.ProblemMinimal, ConfigurationRole.ProblemMinimal, ConfigurationStatus.Verified, Benchmarked = true)]
    public static ArrayCursorSequence<int> Indexed() => new();

    /// <summary>The gap buffer.</summary>
    /// <returns>An empty cursor sequence.</returns>
    [Configuration("GapBuffer", Rung.FullySpecialized, ConfigurationRole.Dedicated, ConfigurationStatus.Verified, Benchmarked = true)]
    public static GapBufferCursorSequence<int> GapBuffer() => new();
}
