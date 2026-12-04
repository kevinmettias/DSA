namespace DSAExperimentation.Learning.Model;

// One of ARCHITECTURE 21.4's twelve authored sections of a concept page, and the prose the concept's
// Markdown carries for it. Body is null when the document does not carry the section yet, which the
// page renders as "not written yet" rather than failing, so a page is written before its prose is.
internal sealed record ConceptSection(string Title, string? Body);
