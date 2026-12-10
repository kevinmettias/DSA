namespace DSAExperimentation.Benchmarks.Tests;

// The tests that read the managed heap's size (RetainedSize): another test allocating on a parallel thread between two
// readings would count as heap the reading's field held, so these run alone, after the parallel collections.
/// <summary>The test collection whose tests read the managed heap, run apart from every other test.</summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class HeapReadingCollection
{
    /// <summary>The collection's name, which each heap-reading test class names in its <c>[Collection]</c>.</summary>
    public const string Name = "Heap readings";
}
