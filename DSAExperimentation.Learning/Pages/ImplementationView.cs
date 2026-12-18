namespace DSAExperimentation.Learning.Pages;

// One implementation a concept page names (ARCHITECTURE 21.4): the derived count of enrolled
// strategies whose code reaches the type, the curated relationship that names it, or both. A type
// both curated and reached keeps the curated source as the stronger statement and still states the
// derived count beside it, so the breadth of catalog use is visible where the type is named. A type
// curated as an alternative implementation also names each peer and the source of that claim.
internal sealed record ImplementationView(
    string Identity,
    int? ReachingStrategies,
    string? CuratedSource,
    IReadOnlyList<(string Identity, string Source)>? Alternatives = null);
