using System.Numerics;

namespace DSAExperimentation.Domain.Mathematics.Algebra.Game;

// A game with every score multiplied by a positive factor. Best play is the same and every value is the
// factor times the game's own. It makes room for an estimate: a game won or lost at 1 and -1 in whole
// numbers leaves IStaticEvaluation nothing strictly between but 0, and the same game at a thousand
// times the stakes leaves it a scale.
/// <summary>A game played for a positive multiple of its stakes.</summary>
/// <typeparam name="TGame">The game's rules.</typeparam>
/// <typeparam name="TState">A position, with the player to move implied.</typeparam>
/// <typeparam name="TScore">The game's score.</typeparam>
public readonly struct ScaledGame<TGame, TState, TScore> : IAlternatingGame<TState, TScore>
    where TGame : struct, IAlternatingGame<TState, TScore>
    where TScore : INumber<TScore>
{
    private readonly TGame _game;

    /// <summary>Scales a game.</summary>
    /// <param name="game">The game's rules.</param>
    /// <param name="factor">What every score is multiplied by, above zero.</param>
    /// <exception cref="ArgumentOutOfRangeException">The factor is zero or negative, which would change best play.</exception>
    public ScaledGame(TGame game, TScore factor)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(factor);
        _game = game;
        Factor = factor;
    }

    /// <summary>What every score is multiplied by.</summary>
    public TScore Factor { get; }

    /// <inheritdoc/>
    public int MoveCount(TState state) => _game.MoveCount(state);

    /// <inheritdoc/>
    public TState Next(TState state, int move) => _game.Next(state, move);

    /// <inheritdoc/>
    public TScore Gain(TState state, int move) => Factor * _game.Gain(state, move);

    /// <inheritdoc/>
    public TScore ValueWhenOver(TState state) => Factor * _game.ValueWhenOver(state);
}
