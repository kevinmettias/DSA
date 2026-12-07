namespace DSAExperimentation.Domain.Games.OctalGames;

// A move in an octal game position of several heaps: which heap it takes from, by its place in the
// position, and what the take leaves of it.
/// <summary>A move in an octal game: the heap taken from and the option played on it.</summary>
/// <param name="Heap">The heap's place in the position, from 0.</param>
/// <param name="Option">The take and the heaps it leaves in that heap's place.</param>
public readonly record struct OctalMove(int Heap, OctalOption Option);
