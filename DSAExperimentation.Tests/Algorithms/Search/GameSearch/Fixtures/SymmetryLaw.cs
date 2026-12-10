namespace DSAExperimentation.Tests.Algorithms.Search.GameSearch.Fixtures;

// The laws a symmetry witness owes a shared transposition table (program S, R7), one per theory in
// PositionSymmetryLawTests.
internal enum SymmetryLaw
{
    // The group has the board's number of symmetries.
    Order,

    // The identity leaves every position, and each symmetry's inverse undoes it.
    Group,

    // One canonical position per orbit, reached by the symmetry named.
    Canonical,

    // The image of each move's result is the result of the image move.
    Equivariance,

    // Every image keeps the game's move count and outcome.
    Invariance,
}
