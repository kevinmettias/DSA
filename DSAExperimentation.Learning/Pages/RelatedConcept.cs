using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Pages;

// One related-concept statement a page writes (ARCHITECTURE 21.4): the sentence naming the two
// concepts and the direction, the kind it states, the class of its evidence and the source it came
// from. The sentence is built from the concepts' titles so the writer groups on the kind and evidence
// without reconstructing the relationship.
internal sealed record RelatedConcept(
    string Statement,
    RelationshipKind Kind,
    EvidenceClass Evidence,
    string Source);
