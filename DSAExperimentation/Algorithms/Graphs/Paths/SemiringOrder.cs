using DSAExperimentation.Domain.Mathematics.Algebra.Semirings;
using DSAExperimentation.DataStructures.Capabilities.PriorityQueues;

namespace DSAExperimentation.Algorithms.Graphs.Paths;

// A selective semiring's ranking as a heap order: a candidate has priority when Add selects it over the
// incumbent and the two differ. It lets any heap rank path values by the semiring itself - the shortest
// first under min-plus, the widest first under max-min - with no order of its own to agree with.
/// <summary>The heap order a selective semiring's Add induces: the value Add selects comes first.</summary>
/// <typeparam name="TSemiring">The selective semiring.</typeparam>
/// <typeparam name="Element">Its value type.</typeparam>
public readonly struct SemiringOrder<TSemiring, Element> : IHeapOrder<Element>
    where TSemiring : struct, ISelectiveSemiring<Element>
{
    /// <summary>Whether Add selects the candidate over a different incumbent.</summary>
    /// <param name="candidate">The value that may come first.</param>
    /// <param name="incumbent">The value it is ranked against.</param>
    /// <returns>True when the candidate is strictly better under the semiring.</returns>
    public static bool HasPriority(Element candidate, Element incumbent)
        => !EqualityComparer<Element>.Default.Equals(candidate, incumbent)
           && EqualityComparer<Element>.Default.Equals(TSemiring.Add(candidate, incumbent), candidate);
}
