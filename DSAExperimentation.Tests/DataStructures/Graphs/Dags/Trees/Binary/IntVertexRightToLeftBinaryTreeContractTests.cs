using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The right-to-left binary tree's laws for an implementation whose vertices are its labels, 0 to count - 1: the
// arrays, positions and forms that index their vertices. Such an implementation builds from the labels alone.
public abstract class IntVertexRightToLeftBinaryTreeContractTests<TTree, TChildren, TSlots>
    : RightToLeftBinaryTreeContractTests<TTree, int, TChildren, TSlots>
    where TTree : struct, IRightToLeftBinaryTree<int, TChildren, TSlots>
    where TChildren : struct, IChildren<int>
    where TSlots : struct, IBinaryChildSlots<int>
{
    protected sealed override (TTree Tree, IReadOnlyList<int> Vertices) Build(int[] left, int[] right) =>
        (BuildFromLabels(left, right), Enumerable.Range(0, left.Length).ToArray());

    protected sealed override int LabelOf(int vertex) => vertex;

    // The implementation under test, built from each vertex's left and right child, -1 where there is none.
    protected abstract TTree BuildFromLabels(int[] left, int[] right);
}
