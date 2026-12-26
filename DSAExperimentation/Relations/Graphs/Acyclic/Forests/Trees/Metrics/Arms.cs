using DSAExperimentation.Operations.Semirings;

namespace DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Metrics;

// The ways a path can hang below its topmost vertex: not at all, down one child, or down two of them. The children are read
// once from left to right, and each new arm is joined to all that came before it, "no arm" among them.
internal readonly struct Arms<TSemiring, TValue>(TValue oneAtMost, TValue twoAtMost)
    where TSemiring : struct, ISemiringOperations<TValue>
{
    public static Arms<TSemiring, TValue> None => new(TSemiring.One, TSemiring.One);

    public TValue OneAtMost => oneAtMost;

    public TValue TwoAtMost => twoAtMost;

    public Arms<TSemiring, TValue> And(TValue arm) =>
        new(TSemiring.Add(oneAtMost, arm), TSemiring.Add(twoAtMost, TSemiring.Multiply(oneAtMost, arm)));
}
