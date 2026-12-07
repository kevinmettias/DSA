namespace DSAExperimentation.Domain.Games.Go;

// A point of a Go board: empty, or holding a black or a white stone. Black plays first.
/// <summary>A point's content on a Go board.</summary>
public enum GoStone : byte
{
    /// <summary>No stone.</summary>
    Empty = 0,

    /// <summary>A black stone; Black plays first.</summary>
    Black = 1,

    /// <summary>A white stone.</summary>
    White = 2,
}
