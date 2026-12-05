namespace DSAExperimentation.Learning.Pages;

// One application a concept page proposes but the code does not answer (ARCHITECTURE 21.4): a
// question curated as a proposal for this concept, with its page's URL and the variation it would
// take when the proposal names one. It renders apart from the implemented problems, so potential
// applicability is never presented as a solution.
internal sealed record ProposedApplication(string Title, string Slug, string Url, string? Variation);
