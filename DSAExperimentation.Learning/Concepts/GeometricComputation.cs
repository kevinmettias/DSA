using DSAExperimentation.Learning.Model;

namespace DSAExperimentation.Learning.Concepts;

// Geometric computation: one of the direct computations recorded beside the core concept families.
internal sealed record GeometricComputation : Concept
{
    public override string Title => "Geometric computation";

    public override IReadOnlyList<ConceptFamily> Families => [ConceptFamily.StructuredDataManipulation];

    public static Variation AxisIntervalOverlapCheck { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Axis-interval overlap check",
        Change = "each rectangle's projections onto both axes are compared as intervals to decide whether their interiors overlap",
    };

    public static Variation CandidateCircleDartSweep { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Candidate-circle dart sweep",
        Change = "candidate dartboards are placed through pairs of darts and each candidate's contained darts are counted to keep the maximum",
    };

    public static Variation CircleRectangleDistanceCheck { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Circle-rectangle distance check",
        Change = "the nearest point of the rectangle to the circle's center is clamped from coordinates and its distance is compared to the radius",
    };

    public static Variation ConvexHullMonotoneChain { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Convex-hull monotone chain",
        Change = "points sorted by coordinates form lower and upper hulls by popping while the cross product turns clockwise",
    };

    public static Variation CrossProductCollinearityCheck { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Cross-product collinearity check",
        Change = "an anchored direction vector's cross product with each remaining point's vector is tested for zero to decide collinearity",
    };

    public static Variation DiagonalGroupAreaScan { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Diagonal-group area scan",
        Change = "point pairs are grouped by shared midpoint and diagonal length, and orthogonal diagonals form rectangles whose minimum area is tracked",
    };

    public static Variation DiagonalPairAreaScan { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Diagonal-pair area scan",
        Change = "pairs of points sharing an x-coordinate suggest rectangle diagonals, and a lookup confirms the other two corners to minimize area",
    };

    public static Variation DirectionalQueenReach { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Directional queen reach",
        Change = "eight ray directions radiate from the king, and the first queen encountered on each ray is the only attacker along that direction",
    };

    public static Variation DistanceSignatureCheck { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Distance-signature check",
        Change = "all pairwise squared distances between four points are compared against the pattern of four equal sides and two equal diagonals",
    };

    public static Variation InclusionExclusionArea { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Inclusion-exclusion area",
        Change = "two rectangle areas are summed and the area of their axis-aligned overlap is subtracted once",
    };

    public static Variation LatticeCircleEnumeration { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Lattice-circle enumeration",
        Change = "integer grid points within bounded circle radii are enumerated by bounding boxes and deduplicated in a set",
    };

    public static Variation LineOfSightMoveCheck { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Line-of-sight move check",
        Change = "the queen is tested for one-move capture along rook or bishop sight lines, with a single blocking piece checked between them",
    };

    public static Variation ManhattanTransformPairing { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Manhattan-transform pairing",
        Change = "points are transformed into u and v coordinates where Manhattan distance becomes a maximum, and sorted sweeps find the closest pair",
    };

    public static Variation PairwiseManhattanSum { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Pairwise Manhattan sum",
        Change = "coordinate differences are summed over all position pairs by closed-form row and column contributions",
    };

    public static Variation PointDiagonalRectangleScan { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Point-diagonal rectangle scan",
        Change = "point pairs are treated as rectangle diagonals and a corner lookup confirms whether the other two corners exist",
    };

    public static Variation RectangleCoverageValidation { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Rectangle-coverage validation",
        Change = "rectangle areas sum to the bounding rectangle's area and corner parity toggling must leave only the four outer corners",
    };

    public static Variation SideLengthClassification { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Side-length classification",
        Change = "sorted side lengths are checked for the triangle inequality and equalities to classify the triangle by its angles and sides",
    };

    public static Variation SlopeFrequencyScan { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Slope-frequency scan",
        Change = "for each anchor point reduced slope keys are tallied in a map, and the largest collinear count is the maximum anchor frequency",
    };

    public static Variation SortedPairSquareScan { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Sorted pair-square scan",
        Change = "rectangle pairs are sorted and pruned to intersect, taking the smaller side of each overlapping pair as the largest square side",
    };

    public static Variation SortedPolygonPerimeterScan { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Sorted polygon perimeter scan",
        Change = "side lengths are sorted ascending and a running sum confirms each candidate side against the polygon inequality",
    };

    public static Variation SortedTriangleTripleScan { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Sorted triangle triple scan",
        Change = "side lengths are sorted descending and consecutive triples are tested against the triangle inequality to find the largest perimeter",
    };

    public static Variation SweepLineAreaBisection { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Sweep-line area bisection",
        Change = "squares are swept by x to compute covered width as a function of y, and binary search finds the horizontal line halving total area",
    };

    public static Variation SweepLineUnionArea { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Sweep-line union area",
        Change = "rectangle edge events are swept by x-coordinate while an active y-interval union measures covered height between consecutive events",
    };

    public static Variation TriangleAngleComputation { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Triangle angle computation",
        Change = "valid side lengths form a triangle and the law of cosines or supplementary angle identities compute its interior angles",
    };

    public static Variation TriangleSpreadExtremum { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Triangle spread extremum",
        Change = "coordinate extremes by row or column bound the base and height, and their product gives the maximum triangle area",
    };

    public static Variation TripleCoordinateAreaEnumeration { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Triple coordinate area enumeration",
        Change = "point triples are enumerated and their cross-product area is compared to keep the largest triangle area",
    };

    // Summing absolute differences between consecutive entries, with an implicit leading
    // zero, accumulates total travel distance along a one-dimensional sequence of stops.
    public static Variation ConsecutiveDistanceAccumulation { get; } = new()
    {
        Concept = typeof(GeometricComputation),
        Title = "Consecutive-distance accumulation",
        Change = "absolute differences between consecutive entries, measured from an implicit leading zero, are summed to give total distance along the sequence",
    };
}
