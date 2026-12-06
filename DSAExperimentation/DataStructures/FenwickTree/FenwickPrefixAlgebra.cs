using DSAExperimentation.DataStructures.Graph.Dags.Trees;
using DSAExperimentation.Domain.Mathematics.Algebra;

namespace DSAExperimentation.DataStructures.FenwickTree;

// A prefix query as a walk up the query tree: the nodes the chain passes cover disjoint blocks whose
// union is the prefix, so their combination is the answer. The chain meets the blocks from the
// prefix's end toward its start, which is why the trees ask for a commutative TOperation. FenwickTree's
// and PrefixFenwickTree's PrefixQuery are this one walk.
internal readonly struct FenwickPrefixAlgebra<Element, TOperation>(FenwickArray<Element> nodes)
    : IChainAlgebra<int, Element>
    where TOperation : struct, IMonoid<Element>
{
    public Element Visit(Element state, int vertex) => TOperation.Combine(state, nodes.Get(vertex));
}
