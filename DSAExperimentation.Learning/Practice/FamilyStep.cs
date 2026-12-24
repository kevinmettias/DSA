using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Practice;

// A family's next step in the study plan: the concept to study, which still waits for others when it is
// not ready; null when the family is mastered.
internal sealed record FamilyStep(FamilyDefinition Family, ConceptStanding? Concept);
