namespace DSAExperimentation.Domain.Games.TwistyPuzzles;

// One sticker of an n by n by n cube: the cubie it sits on and the face it looks out of. A cubie's
// coordinates are doubled and centred, each from -(n - 1) to n - 1 in steps of two, so a quarter
// turn about an axis is an integer rotation and the cube's center is the origin.
/// <summary>A sticker: the cubie it is on, in doubled centred coordinates, and the face it shows.</summary>
/// <param name="X">The cubie's x coordinate, doubled and centred.</param>
/// <param name="Y">The cubie's y coordinate, doubled and centred.</param>
/// <param name="Z">The cubie's z coordinate, doubled and centred.</param>
/// <param name="Face">The direction the sticker faces.</param>
public readonly record struct Facelet(int X, int Y, int Z, CubeFace Face);
