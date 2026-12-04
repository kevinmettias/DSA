using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The recursive-decomposition family's definition (ARCHITECTURE 21.7, P1.6): its prose is beside this
// record, and its study order follows the guarantees narrowing, from the graph fold's cycle-tolerant
// form to the binary-tree fold that fixes each node to two children.
internal sealed record RecursiveDecompositionFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.RecursiveDecomposition;

    public override string Title => "Recursive decomposition";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(GraphFold), typeof(DagFold), typeof(TreeFold), typeof(BinaryTreeFold)];
}
