using DSAExperimentation.DataStructures.Graphs;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees;
using DSAExperimentation.DataStructures.Graphs.Dags.Trees.Binary;
using DSAExperimentation.Experiments.Families.Trees;

namespace DSAExperimentation.Tests.DataStructures.Graphs.Dags.Trees.Binary;

// The right-to-left binary tree's laws for an implementation whose vertices are its labels, 0 to count - 1: the
// arrays, positions and forms that index their vertices. The configurations are generated from declarations, each
// naming its hooks type; this base names the int-vertex shape for a suite written over it.
public abstract class IntVertexRightToLeftBinaryTreeContractTests<TTree, TChildren, TSlots, THooks>
    : RightToLeftBinaryTreeContractTests<TTree, int, TChildren, TSlots, THooks>
    where TTree : struct, IRightToLeftBinaryTree<int, TChildren, TSlots>
    where TChildren : struct, IChildren<int>
    where TSlots : struct, IBinaryChildSlots<int>
    where THooks : RightToLeftBinaryTreeContractsConfigurations.IRightToLeftHooks<TTree, int, TChildren, TSlots>;
