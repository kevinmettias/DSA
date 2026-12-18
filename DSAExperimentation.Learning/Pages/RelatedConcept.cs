using DSAExperimentation.Learning.Index;
using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Pages;

// One related-concept statement a page writes (ARCHITECTURE 21.4): the two concepts and the direction,
// the kind it states, the class of its evidence and the source it came from. The concepts are carried
// by type as well as title, so the writer links each to its page and groups on the kind and evidence
// without reconstructing the relationship.
internal sealed record RelatedConcept(
    Type FromType,
    string FromTitle,
    Type ToType,
    string ToTitle,
    RelationshipKind Kind,
    EvidenceClass Evidence,
    string Source,
    Variation? Variation)
{
    // The plain sentence, for the orders and for anything that reads it as text.
    public string Statement => $"{FromTitle} {RelationshipKindText.Of(Kind)} {ToTitle}";
}
