using DSAExperimentation.Domain.Games.LightsOut;
using DSAExperimentation.Domain.Mathematics.Lattices;

namespace DSAExperimentation.Tests.Domain.Games.LightsOut;

// A press advances its lights one state, wrapping after the last; pressing a button once per state
// does nothing; and the system's matrix and target say exactly that, entry by entry.
public sealed partial class LightsOutRulesTests
{
    private static readonly GridPresses TwoByTwo = new(2, 2, GridDirections.Orthogonal, wraps: false);

    [Fact]
    public void Press_TwoStates_TogglesTheButtonsLights()
    {
        int[] lights = [0, 1, 0, 0];

        LightsOutRules<TwoStateLights>.Press(TwoByTwo, lights, 0);

        Assert.Equal([1, 0, 1, 0], lights);
    }

    [Fact]
    public void Press_ThreeStates_AdvancesAndWraps()
    {
        int[] lights = [2, 1, 0, 0];

        LightsOutRules<ThreeStateLights>.Press(TwoByTwo, lights, 0);

        Assert.Equal([0, 2, 1, 0], lights);
    }

    [Fact]
    public void Press_OncePerState_RestoresTheBoard()
    {
        int[] lights = [2, 1, 0, 1];

        for (var press = 0; press < ThreeStateLights.Value; press++)
        {
            LightsOutRules<ThreeStateLights>.Press(TwoByTwo, lights, 3);
        }

        Assert.Equal([2, 1, 0, 1], lights);
    }

    [Fact]
    public void IsDark_IsWhetherEveryLightIsOff()
    {
        Assert.True(LightsOutRules<TwoStateLights>.IsDark([0, 0, 0]));
        Assert.False(LightsOutRules<TwoStateLights>.IsDark([0, 1, 0]));
        Assert.True(LightsOutRules<TwoStateLights>.IsDark([]));
    }

    [Fact]
    public void PressMatrix_CountsEachButtonsLightsByColumn()
    {
        // On 2x2 each button advances itself, the cell beside it and the cell below or above it.
        long[][] expected = [[1, 1, 1, 0], [1, 1, 0, 1], [1, 0, 1, 1], [0, 1, 1, 1]];

        Assert.Equal(expected, LightsOutRules<TwoStateLights>.PressMatrix(TwoByTwo));
    }

    [Fact]
    public void PressMatrix_ALightReachedTwice_CountsTwiceModuloTheStates()
    {
        // On a wrapping 1x2 board up and down return to the pressed cell and left and right both
        // reach the other: a press advances its own cell three times and the other twice.
        var narrow = new GridPresses(1, 2, GridDirections.Orthogonal, wraps: true);
        long[][] modTwo = [[1, 0], [0, 1]];
        long[][] modThree = [[0, 2], [2, 0]];

        Assert.Equal(modTwo, LightsOutRules<TwoStateLights>.PressMatrix(narrow));
        Assert.Equal(modThree, LightsOutRules<ThreeStateLights>.PressMatrix(narrow));
    }

    [Fact]
    public void DarkeningTarget_IsEachStatesNegative() =>
        Assert.Equal([0, 2, 1], LightsOutRules<ThreeStateLights>.DarkeningTarget([0, 1, 2]));

    [Fact]
    public void LightStates_AreTwoAndThree()
    {
        Assert.Equal(2, TwoStateLights.Value);
        Assert.Equal(3, ThreeStateLights.Value);
    }
}
