using DSAExperimentation.Tests.DataStructures.Graphs.Fixtures;
using DSAExperimentation.Algorithms.Graphs.Folding;

namespace DSAExperimentation.Tests.Algorithms.Graphs.Folding.Fixtures;

// Counts how many times Combine actually fires - used to prove DagFold memoizes a
// shared descendant instead of recomputing it once per incoming path. The count lives
// in a CombineCounter the algebra holds by reference: the fold threads the algebra by
// value, so a counter field on the struct itself would be counted on a copy.
internal readonly struct CountCombineCallsFoldAlgebra(CombineCounter counter) : IFoldAlgebra<TestNode, int>
{
    public int Empty => 0;

    public int Combine(TestNode node, ReadOnlySpan<int> children)
    {
        counter.Calls++;
        var count = 1;

        foreach (var childCount in children)
        {
            count += childCount;
        }

        return count;
    }
}

internal sealed class CombineCounter
{
    public int Calls { get; set; }
}
