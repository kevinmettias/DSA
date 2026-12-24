using DSAExperimentation.Domain.Games.Tetris;

namespace DSAExperimentation.Algorithms.Search.GameSearch.Tetris;

/// <summary>How good a placement is, from the well it leaves and how the piece landed.</summary>
public interface IPlacementRating
{
    /// <summary>Rates a placement.</summary>
    /// <param name="after">The well once the piece has locked and the full rows have gone.</param>
    /// <param name="landing">How the piece landed.</param>
    /// <returns>The rating; the highest is chosen.</returns>
    double Rate(TetrisWell after, PieceLanding landing);
}
