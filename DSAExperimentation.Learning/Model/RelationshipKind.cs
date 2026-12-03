namespace DSAExperimentation.Learning.Model;

// The twelve kinds of relationship ARCHITECTURE 21.4 names. A kind is what the statement claims, apart
// from the class of evidence for it.
internal enum RelationshipKind
{
    Refines,
    Composes,
    Implements,
    Represents,
    ReducesTo,
    Requires,
    Eliminates,
    AlternativeTo,
    Uses,
    BenchmarkedAgainst,
    EquivalentTo,
    DualOf,
}
