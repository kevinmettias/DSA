namespace DSAExperimentation.Learning.Model;

// How a relationship is known (ARCHITECTURE 21.4): Declared by a type constraint, interface or
// attribute; Derived from Roslyn, IL or composition analysis; Verified by contract tests or explicit
// validation; Measured by benchmark results; or Proposed, an unimplemented reduction or a potential
// applicability. Proposed is never presented as an implemented fact.
internal enum EvidenceClass
{
    Declared,
    Derived,
    Verified,
    Measured,
    Proposed,
}
