using DSAExperimentation.Learning.Concepts;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Families;

// The simulation and text family groups concepts that share a direct computation beside the core families.
internal sealed record SimulationAndTextFamily : FamilyDefinition
{
    public override ConceptFamily Family => ConceptFamily.SimulationAndText;

    public override string Title => "Simulation and text";

    public override IReadOnlyList<Type> StudyOrder =>
        [typeof(StateMachineSimulation), typeof(CharacterSequenceScanning)];
}
