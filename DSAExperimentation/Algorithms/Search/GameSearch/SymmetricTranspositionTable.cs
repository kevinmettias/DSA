using System.Numerics;
using DSAExperimentation.Domain.Mathematics.Algebra;
using DSAExperimentation.Domain.Mathematics.Algebra.Game;

namespace DSAExperimentation.Algorithms.Search.GameSearch;

// Symmetry reduction as the transposition table's identity (program S, R7): every position is remembered under its
// orbit's canonical position, so a search that meets a rotated or reflected position it has already searched recalls
// it. The remembered move is mapped into the canonical frame on the way in and back to the asking position's frame on
// the way out, since moves are numbered per position. Depth, value and bound pass unchanged, which the game's own
// invariance under the group licenses - a precondition the witness's per-game laws check, not this table.
//
// The search uses a remembered move only to order moves, so a wrong move map or a canonical form that is not one would
// change no value, only the work; the witness's laws are what hold them.
/// <summary>A transposition table shared across each orbit of a symmetry group, its best moves mapped through the symmetry.</summary>
/// <typeparam name="TState">The position type.</typeparam>
/// <typeparam name="TScore">The score type.</typeparam>
/// <typeparam name="TTable">The table the canonical positions are remembered in.</typeparam>
/// <typeparam name="TSymmetry">The group acting on the positions.</typeparam>
/// <param name="table">The table to remember canonical positions in.</param>
public readonly struct SymmetricTranspositionTable<TState, TScore, TTable, TSymmetry>(TTable table)
    : ITranspositionTable<TState, TScore>
    where TScore : INumber<TScore>, IMinMaxValue<TScore>
    where TTable : struct, ITranspositionTable<TState, TScore>
    where TSymmetry : struct, IPositionSymmetry<TState>
{
    /// <inheritdoc/>
    public bool TryRecall(TState state, out TableEntry<TScore> entry)
    {
        var (canonical, symmetry) = TSymmetry.Canonicalize(state);

        if (!table.TryRecall(canonical, out entry))
        {
            return false;
        }

        if (entry.Move >= 0)
        {
            entry = entry with { Move = TSymmetry.MapMove(canonical, entry.Move, TSymmetry.Inverse(symmetry)) };
        }

        return true;
    }

    /// <inheritdoc/>
    public void Remember(TState state, TableEntry<TScore> entry)
    {
        var (canonical, symmetry) = TSymmetry.Canonicalize(state);

        if (entry.Move >= 0)
        {
            entry = entry with { Move = TSymmetry.MapMove(state, entry.Move, symmetry) };
        }

        table.Remember(canonical, entry);
    }
}
