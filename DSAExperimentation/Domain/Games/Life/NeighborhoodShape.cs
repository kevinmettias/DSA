namespace DSAExperimentation.Domain.Games.Life;

// The shape of a Larger than Life neighborhood of range r: Moore's box, every cell at most r rows and r
// columns away, (2r + 1)^2 - 1 of them, or von Neumann's diamond, every cell at most r steps away along
// rows and columns, 2r(r + 1) of them. Golly writes them NM and NN.
/// <summary>The shape of a Larger than Life neighborhood: a box or a diamond of the rule's range.</summary>
public enum NeighborhoodShape
{
    /// <summary>Moore's box: every cell at most the range away in rows and in columns.</summary>
    Moore = 0,

    /// <summary>Von Neumann's diamond: every cell whose rows and columns away add up to at most the range.</summary>
    VonNeumann = 1,
}
