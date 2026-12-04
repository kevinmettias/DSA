namespace DSAExperimentation.Learning.Model;

// The problems that apply a concept through one variation of it (ARCHITECTURE 21.4): the variation,
// and the problems grouped under it. A page writes one section per variation, so the problems that
// take the concept the same way read together.
internal sealed record VariationApplications(
    Variation Variation,
    IReadOnlyList<ProblemApplication> Problems);
