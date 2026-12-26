using DSAExperimentation.Relations.Graphs.Acyclic.Folding.PathSums;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary;

namespace DSAExperimentation.Tests.Relations.Graphs.Acyclic.Forests.Trees.Binary.Fixtures;

// A vertex adds its own value.
internal readonly struct NodeValue : IVertexWeight<BinaryTreeNode<int>, int>
{
    public int Of(BinaryTreeNode<int> vertex) => vertex.Value;
}
