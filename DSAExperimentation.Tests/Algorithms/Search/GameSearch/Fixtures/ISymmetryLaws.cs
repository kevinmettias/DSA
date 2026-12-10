namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

// One board's symmetry laws, each giving the violations it finds, none when the law holds (program S, R7): the
// type-erased face of SymmetryLaws, so PositionSymmetryLawTests can run every board through one theory per law and
// assert on what comes back.
internal interface ISymmetryLaws
{
    IEnumerable<string> Violations(SymmetryLaw law);
}
