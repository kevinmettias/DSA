namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The arena with permanent handles (program S, R9) held to the base contract's laws too. Its scope is the caller's, and
// two live arenas sharing one would resolve each other's handles - the collision the refinement makes the caller's to
// prevent - so each arena this configuration creates takes the next scope. The configuration is generated from its
// declaration (phase 5, P5.2); this part supplies the scope its factory takes.
public static partial class GenerationalArenaLaws
{
    public sealed partial class PermanentHandles
    {
        private int _scope;

        private int Scope() => ++_scope;
    }
}
