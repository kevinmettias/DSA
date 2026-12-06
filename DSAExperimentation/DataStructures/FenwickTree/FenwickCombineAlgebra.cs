using DSAExperimentation.DataStructures.Graph.Dags.Trees;
using DSAExperimentation.Domain.Mathematics.Algebra;

namespace DSAExperimentation.DataStructures.FenwickTree;

// A point update as a walk up the update tree: every node the chain passes covers the updated
// element, so each absorbs the value. The accumulator is the value itself, carried unchanged, so the
// algebra holds only the array it writes. FenwickTree's Add and PrefixFenwickTree's Combine are this
// one walk; only the law each tree asks of TOperation differs, and Combine needs only a monoid.
internal readonly struct FenwickCombineAlgebra<Element, TOperation>(FenwickArray<Element> nodes)
    : IChainAlgebra<int, Element>
    where TOperation : struct, IMonoid<Element>
{
    public Element Visit(Element state, int vertex)
    {
        nodes.Set(vertex, TOperation.Combine(nodes.Get(vertex), state));

        return state;
    }
}
