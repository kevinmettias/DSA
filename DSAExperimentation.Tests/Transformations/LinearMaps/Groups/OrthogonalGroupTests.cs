using DSAExperimentation.Transformations.LinearMaps.Groups;

namespace DSAExperimentation.Tests.Transformations.LinearMaps.Groups;

public sealed partial class OrthogonalGroupTests
{
    private static readonly double[,] Identity = { { 1, 0 }, { 0, 1 } };
    private static readonly double[,] QuarterTurn = { { 0, -1 }, { 1, 0 } };
    private static readonly double[,] HalfTurn = { { -1, 0 }, { 0, -1 } };
    private static readonly double[,] ThreeQuarterTurn = { { 0, 1 }, { -1, 0 } };
    private static readonly double[,] Reflection = { { 1, 0 }, { 0, -1 } };

    [Fact]
    public void Contains_RotationsAndReflectionsAndNothingThatStretchesShearsOrDrops()
    {
        Assert.All([Identity, QuarterTurn, HalfTurn, Reflection], matrix => Assert.True(OrthogonalGroup.Contains(matrix)));
        Assert.False(OrthogonalGroup.Contains(new double[,] { { 2, 0 }, { 0, 0.5 } }));
        Assert.False(OrthogonalGroup.Contains(new double[,] { { 1, 1 }, { 0, 1 } }));
        Assert.False(OrthogonalGroup.Contains(new double[,] { { 1, 0 } }));
    }

    [Fact]
    public void IsRotation_OnlyOrthogonalMatricesThatKeepOrientation()
    {
        Assert.All([Identity, QuarterTurn, HalfTurn, ThreeQuarterTurn], matrix => Assert.True(OrthogonalGroup.IsRotation(matrix)));
        Assert.False(OrthogonalGroup.IsRotation(Reflection));
        Assert.False(OrthogonalGroup.IsRotation(new double[,] { { -1, 0, 0 }, { 0, -1, 0 }, { 0, 0, -1 } }));
        Assert.False(OrthogonalGroup.IsRotation(new double[,] { { 2, 0 }, { 0, 0.5 } }));
    }

    [Fact]
    public void IsFiniteSubgroup_WhenEveryProductIsAMember()
    {
        Assert.True(OrthogonalGroup.IsFiniteSubgroup([Identity]));
        Assert.True(OrthogonalGroup.IsFiniteSubgroup([Identity, Reflection]));
        Assert.True(OrthogonalGroup.IsFiniteSubgroup([QuarterTurn, ThreeQuarterTurn, Identity, HalfTurn]));
    }

    [Fact]
    public void IsFiniteSubgroup_NothingOrAMissingProductOrANonmember_IsNot()
    {
        Assert.False(OrthogonalGroup.IsFiniteSubgroup([]));
        Assert.False(OrthogonalGroup.IsFiniteSubgroup([Reflection]));
        Assert.False(OrthogonalGroup.IsFiniteSubgroup([Identity, QuarterTurn, HalfTurn]));
        Assert.False(OrthogonalGroup.IsFiniteSubgroup([Identity, HalfTurn, Reflection]));
        Assert.False(OrthogonalGroup.IsFiniteSubgroup([Identity, new double[,] { { 1, 0 }, { 0, 0 } }]));
        Assert.False(OrthogonalGroup.IsFiniteSubgroup([Identity, new double[,] { { 1 } }]));
    }
}
