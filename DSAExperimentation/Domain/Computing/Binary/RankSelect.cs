using System.Numerics;
using System.Runtime.Intrinsics.X86;

namespace DSAExperimentation.Domain.Computing.Binary;

// Rank and select within one 64-bit word: how many set bits lie below a position, and where the set
// bit of a given rank is. They are the compaction a presence mask needs - a present child's slot in a
// packed array (rank), a child's letter or step from its rank (select) - written once (round 8, H2; the
// ledger's RQ3). Until then select was the same clear-the-lowest-bit loop in six places across
// DataStructures and Domain, and rank the same masked popcount in three across all three tiers. It sits
// in Domain, beside BitWidths, because it is a fact about machine words that every tier reads, as Scan
// is a fact about monoids.
//
// Select uses BMI2's parallel bit deposit where the processor has it - one instruction, the choice
// Bitboard256 had already made for its own copy - and the clearing loop otherwise. Both give the same
// answer, which RankSelectTests holds them to.
//
// Four layers, named for program H and kept as they are (the owner, 2026-12-07): the mathematical
// operation (rank and select, the methods' contracts); the algorithmic realization (clearing the lowest
// bit k times, SelectByClearing; binary subdivision would be another); the hardware realization (population
// count, parallel bit deposit); and the selection between them (Bmi2.X64.IsSupported, read here). No
// dispatch framework is built over them in this prototype; a strategy surface comes when an experiment
// needs to compare the realizations apart (the ledger's item M).
/// <summary>Rank and select within one 64-bit word.</summary>
public static class RankSelect
{
    // What Select answers when the word has no set bit of the rank asked for: one past the last position.
    internal const int NoBit = 64;

    /// <summary>Counts the set bits below a position.</summary>
    /// <param name="word">The word.</param>
    /// <param name="position">The position, from 0 to 63.</param>
    /// <returns>How many of the word's set bits sit below <paramref name="position"/>.</returns>
    public static int RankBelow(ulong word, int position) => BitOperations.PopCount(word & ((1UL << position) - 1));

    /// <summary>Finds the position of the set bit of a given rank, counting from the lowest.</summary>
    /// <param name="word">The word.</param>
    /// <param name="rank">The bit's rank among the word's set bits, from 0 to 63.</param>
    /// <returns>
    /// The bit's position, from 0 to 63; 64 when the word has no set bit of that rank.
    /// </returns>
    public static int Select(ulong word, int rank) =>
        Bmi2.X64.IsSupported
            ? BitOperations.TrailingZeroCount(Bmi2.X64.ParallelBitDeposit(1UL << rank, word))
            : SelectByClearing(word, rank);

    // The portable form: clear the lowest set bit rank times, then read the lowest remaining.
    internal static int SelectByClearing(ulong word, int rank)
    {
        for (var cleared = 0; cleared < rank; cleared++)
        {
            word &= word - 1;
        }

        return BitOperations.TrailingZeroCount(word);
    }
}
