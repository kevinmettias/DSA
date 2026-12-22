namespace DSAExperimentation.Domain.Mathematics.Algebra.Game;

// A game in which both players have the same moves from every position, as in Nim, so the position
// alone decides the game. By the Sprague-Grundy theorem each position has a Grundy number, the minimum
// excludant of the numbers of the positions it moves to; under normal play, where the player left
// without a move loses, the player to move wins exactly when that number is not zero, and a sum of
// independent games has the exclusive or of its parts' numbers. Moves are numbered 0 to MoveCount - 1,
// and the rules are an instance struct carrying the problem's input, as in IAlternatingGame.
/// <summary>A game in which both players have the same moves from every position.</summary>
/// <typeparam name="TState">A position.</typeparam>
public interface IImpartialGame<TState> : ITransition<TState>
{
}
