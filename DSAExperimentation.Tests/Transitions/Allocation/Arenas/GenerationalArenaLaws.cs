using DSAExperimentation.Experiments.Declarations;
using DSAExperimentation.Experiments.Families.Arenas;

namespace DSAExperimentation.Tests.Transitions.Allocation.Arenas;

// The arena configurations, each running GenerationalArenaLawTests (program S): the arena over three growable slot
// allocators - the smallest-free allocator, its general arm over the int heap, and the scanned flags - the first again
// under the retiring generation rule, the arena over the free-list allocator, the dense arena, and the free-list arena
// with no allocator - the same rule fused into its slot array.
// Its configurations are generated from GenerationalArenaConfigurations (phase 5, P5.2), one per configuration declared
// Verified.
[LawConfigurations(typeof(GenerationalArenaConfigurations))]
public static partial class GenerationalArenaLaws;
