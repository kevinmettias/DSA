using DSAExperimentation.Recursion.Recurrences;
using DSAExperimentation.Relations.Graphs.Acyclic.Folding;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Folding;
using DSAExperimentation.Transformations.LinearMaps.Fourier;

namespace DSAExperimentation.Learning.Specializations;

// The library's types that a program wrote, each with the general type it was worked out from by running that one on
// formulas. No reader of compiled code can tell this: a type that is written out calls nothing of the general one.
internal static class WrittenOut
{
    // How the source of such a type begins its account of itself.
    public const string Mark = "// Not written by hand: ";

    public static IReadOnlyList<(Type Written, Type General)> Types { get; } =
    [
        (typeof(EightPointTransform<,>), typeof(SplitTransform<,,,>)),
        (typeof(SixteenPointTransform<,>), typeof(SplitTransform<,,,>)),
        (typeof(TwoSlotFoldRecurrence<,,,,>), typeof(FoldRecurrence<,,,,>)),
        (typeof(BinaryPathSum), typeof(FoldRecurrence<,,,,>)),
        (typeof(ShortStepWalks), typeof(WalkSumRecurrence<,,,,,>)),
    ];
}
