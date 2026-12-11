using DSAExperimentation.Mechanisms.Allocation;
using DSAExperimentation.Mechanisms.Allocation.Arenas;

namespace DSAExperimentation.Tests.Mechanisms.Allocation.Arenas;

// The arena with permanent handles (program S, R9) held to the base contract's laws too. Its scope is the caller's, and
// two live arenas sharing one would resolve each other's handles - the collision the refinement makes the caller's to
// prevent - so each arena this configuration creates takes the next scope.
public static partial class GenerationalArenaLaws
{
    /// <summary>The general arena over retiring generations and a caller's scope.</summary>
    public sealed class PermanentHandles : GenerationalArenaLawTests<PermanentHandleArena<int, SmallestFreeAllocator, RetiringGenerations>>
    {
        private int _scope;

        protected override PermanentHandleArena<int, SmallestFreeAllocator, RetiringGenerations> Create() =>
            new(new SmallestFreeAllocator(0), ++_scope);
    }
}
