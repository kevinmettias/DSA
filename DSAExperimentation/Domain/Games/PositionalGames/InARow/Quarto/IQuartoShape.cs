namespace DSAExperimentation.Domain.Games.PositionalGames.InARow.Quarto;

// The shape of a Quarto-like game: an m,n,k board and pieces that each carry some binary attributes,
// one piece for every combination, so there are 2^Attributes pieces and each is used at most once.
// A line wins when it is full and its pieces all agree on some attribute, all having it or all
// lacking it. Quarto itself is four by four, four in a row, four attributes and so sixteen pieces
// (ClassicQuarto). A position packs every cell's piece into one 64-bit word, Attributes bits a cell,
// so the cells times the attributes are at most 64.
/// <summary>A Quarto-like game's shape: an m,n,k board and how many binary attributes a piece has.</summary>
public interface IQuartoShape : IMnkShape
{
    /// <summary>How many binary attributes a piece carries; the board's cells times this is at most 64.</summary>
    static abstract int Attributes { get; }
}
