namespace DSAExperimentation.Learning.Model;

// The thirteen kinds of relationship ARCHITECTURE 21.4 names. A kind is what the statement claims, apart
// from the class of evidence for it. States, the thirteenth (owner, 2026-12-08), connects a concept to the
// contract that states it in code, so the knowledge and its executable statement stay connected and apart.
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
    States,
}
