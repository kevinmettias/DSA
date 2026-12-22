namespace DSAExperimentation.Domain.Mathematics.Algebra.CanonicalForm;

// The review's symmetry capabilities (the architecture review of 2026-12-04, its Domain passage) name
// equivalence, canonical forms, orbits, invariants and parity beside the permutation groups. A
// rotation is the cyclic group's action on a sequence, and its canonical form is the least rotation:
// two sequences equivalent under rotation have the same canonical start, which is what makes a
// necklace comparable without enumerating its orbit. The contract states only the start the canonical
// rotation begins at, in the sequence's own comparison order.
//
// A strategy is a static witness generic over the element type, like the algebra witnesses: the
// comparison is the element's own, so a caller needs no comparer and no allocation. Two strategies
// exist - the direct one and Booth's linear-time one - which is what earns the contract.
/// <summary>Finds the start of a sequence's least rotation, its representative among rotations.</summary>
/// <typeparam name="TElement">The element type, ordered by its own comparison.</typeparam>
public interface IRotationCanonicalForm<TElement>
    where TElement : IComparable<TElement>
{
    /// <summary>Finds where the lexicographically least rotation begins.</summary>
    /// <param name="sequence">The sequence whose rotations are compared; empty has start 0.</param>
    /// <returns>The start, from 0 below the sequence's length, of its least rotation.</returns>
    static abstract int CanonicalStart(ReadOnlySpan<TElement> sequence);
}
