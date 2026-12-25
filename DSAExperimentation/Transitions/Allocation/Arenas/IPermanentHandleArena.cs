namespace DSAExperimentation.Transitions.Allocation.Arenas;

// The arenas whose handles are identities for good (program S, R9; the owner's decision of 2026-12-10): IGenerationalArena
// states two bounded guarantees every arena meets, and this refinement removes both bounds where an arena pays for it. A
// handle whose value was removed never resolves again, however often its slot is reused, because the slot retires before a
// generation could repeat; and the arena's scope is the caller's, not a process-wide counter, so an arena rebuilt with the
// same scope and fed the same operations issues the same handles. That is what an entity-identity model with
// deterministic replay needs: identities stable across a run and reproducible across runs. A scope collision between
// live arenas becomes the caller's to prevent.
//
// Laws, beyond the base contract's: a handle never resolves once its value is removed; every handle issued carries
// Scope; two arenas with one scope, given one sequence of operations, issue one sequence of handles.
/// <summary>A generational arena whose removed handles never resolve again, its handles scoped by its caller.</summary>
/// <typeparam name="Element">The values the arena holds.</typeparam>
public interface IPermanentHandleArena<Element> : IGenerationalArena<Element>
{
    /// <summary>Gets the scope the caller supplied, which every handle the arena issues carries.</summary>
    int Scope { get; }
}
