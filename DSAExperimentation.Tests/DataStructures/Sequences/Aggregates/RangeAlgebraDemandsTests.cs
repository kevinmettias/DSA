using DSAExperimentation.DataStructures.Sequences.Aggregates;
using DSAExperimentation.Domain.Mathematics.Algebra.Monoids;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Fenwick;
using DSAExperimentation.Relations.Graphs.Acyclic.Forests.Trees.Binary.Segment;

namespace DSAExperimentation.Tests.DataStructures.Sequences.Aggregates;

// What each version of the family demands of its operation, read off the type rather than off a comment (program
// Y, proof C). The versions that read a range as a difference of prefixes or as two overlapping windows ask for
// more than association, and joining strings has no more to give - so the compiler refuses them, and this is the
// test that would notice if one of those demands were quietly relaxed.
//
// It reads the constraint the type declares on its operation parameter and asks whether Concatenation satisfies
// it. Loosening SparseTable to IMonoid would make this fail, which a test comparing answers never could: there
// would be no answer to compare, only a wrong one.
public sealed class RangeAlgebraDemandsTests
{
    public static TheoryData<Type> VersionsNeedingMoreThanAssociation =>
        new() { typeof(PrefixSums<,>), typeof(FenwickTree<,>), typeof(SparseTable<,>), typeof(RangeFenwickTree<,>) };

    public static TheoryData<Type> VersionsNeedingAssociationAlone =>
        new() { typeof(FoldedRange<,>), typeof(SegmentTree<,>), typeof(BottomUpSegmentTree<,>) };

    [Theory]
    [MemberData(nameof(VersionsNeedingMoreThanAssociation))]
    public void AVersionNeedingAnInverseOrIdempotence_RefusesJoining(Type version)
    {
        var demands = Demanded(version);

        Assert.NotEmpty(demands);
        Assert.All(demands, demand => Assert.DoesNotContain(demand, Satisfied));
    }

    [Theory]
    [MemberData(nameof(VersionsNeedingAssociationAlone))]
    public void AVersionNeedingOnlyAssociation_AcceptsJoining(Type version)
    {
        var demands = Demanded(version);

        Assert.NotEmpty(demands);
        Assert.All(demands, demand => Assert.Contains(demand, Satisfied));
    }

    // Every operation contract Concatenation satisfies, as open generic definitions.
    private static IReadOnlyList<Type> Satisfied { get; } =
        [.. typeof(Concatenation).GetInterfaces().Where(face => face.IsGenericType).Select(face => face.GetGenericTypeDefinition())];

    // The algebra contracts a version declares on the operation it is built over.
    private static IReadOnlyList<Type> Demanded(Type version) =>
        [.. version.GetGenericArguments()
            .SelectMany(parameter => parameter.GetGenericParameterConstraints())
            .Where(constraint => constraint.IsGenericType && constraint.Namespace?.Contains("Monoids", StringComparison.Ordinal) == true)
            .Select(constraint => constraint.GetGenericTypeDefinition())
            .Distinct()];
}
