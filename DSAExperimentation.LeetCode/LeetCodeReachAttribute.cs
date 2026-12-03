namespace DSAExperimentation.LeetCode;

// Names the reach of one strategy of a solution enrolled in the catalog harness (ARCHITECTURE 17.13): a
// static class whose IsWithin takes that strategy's inputs and says whether the strategy finishes the case
// in the harness's time. A reach states budget only (21.5): a case one strategy cannot finish - its brute
// force runs for seconds, or its recursion overflows the stack - is left out of that strategy's own run
// and of every comparison it takes part in, while the strategies that do finish it keep it, so one slow
// strategy never cuts another's correctness coverage. It sits on one overload of the strategy's name, the
// one the catalog binds; a second on the same strategy is refused by name. A strategy with no reach
// finishes every case the catalog holds. Which cases a comparison answers is the benchmark tier's
// decision, so a comparison's own limit lives there (CatalogComparisonReachAttribute), never here.
[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = false)]
internal sealed class LeetCodeReachAttribute(Type reach) : Attribute
{
    // The type whose IsWithin states the reach, as EliminationGameReach does.
    public Type Reach { get; } = reach;
}
