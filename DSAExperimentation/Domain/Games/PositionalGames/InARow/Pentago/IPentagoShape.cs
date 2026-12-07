namespace DSAExperimentation.Domain.Games.PositionalGames.InARow.Pentago;

// The shape of a Pentago-like game: an m,n,k board that is square and cut into square blocks, each of
// which a move may turn a quarter of a turn. Pentago itself is six by six, cut into four blocks of
// three, five in a row to win (ClassicPentago); the side must be a multiple of the block's.
/// <summary>A Pentago-like game's shape: a square m,n,k board cut into square blocks that turn.</summary>
public interface IPentagoShape : IMnkShape
{
    /// <summary>The side of one block, which divides the board's side.</summary>
    static abstract int BlockSide { get; }
}
