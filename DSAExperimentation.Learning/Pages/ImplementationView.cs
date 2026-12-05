namespace DSAExperimentation.Learning.Pages;

// One implementation a concept page names (ARCHITECTURE 21.4): the derived count of enrolled
// strategies whose code reaches the type, or the curated relationship that names it, never both.
// A type both curated and reached keeps the curated source, since that is the stronger statement.
internal sealed record ImplementationView(string Identity, int? ReachingStrategies, string? CuratedSource);
