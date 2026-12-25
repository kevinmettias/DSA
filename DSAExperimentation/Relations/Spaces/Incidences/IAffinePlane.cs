namespace DSAExperimentation.Relations.Spaces.Incidences;

// Incidence geometry: points, lines and incidence, with no coordinates and no field in the contracts.
// A finite projective plane satisfies the two-point/two-line uniqueness laws, line size and a quadrangle;
// a finite affine plane adds Playfair's parallel axiom. FanoProjectivePlane is the
// order-2 witness. SpreadProjectivePlane constructs the order-9 translation planes from a spread of 2D
// subspaces of F_3^4: the regular spread gives the Desarguesian plane and replacing one regulus by its
// opposite regulus gives the Hall plane, a finite non-Desarguesian plane.
/// <summary>A finite affine plane: an incidence structure satisfying the affine plane axioms.</summary>
/// <typeparam name="TPoint">The point type.</typeparam>
/// <typeparam name="TLine">The line type.</typeparam>
public interface IAffinePlane<TPoint, TLine> : IIncidenceStructure<TPoint, TLine>;
