using DSAExperimentation.Domain.Mathematics.Algebra.Homology;
using DSAExperimentation.Domain.Mathematics.Topology;
using DSAExperimentation.Domain.Games.LightsOut;
using DSAExperimentation.Domain.Mathematics.Lattices;
using DSAExperimentation.Domain.Mathematics.Modular;

namespace DSAExperimentation.Tests.Domain.Games.LightsOut;

// Lights with a composite number of states, solved over the residues modulo it: each count of
// solutions and fewest presses below is what a separate Python program found by trying every set of
// presses, and every solution found darkens its board when played. With four states a 2x3 board with
// every light at 1 has 8 solutions, the fewest 6 presses, and with every light at 2 it has 8, the
// fewest 4; with six states and every light at 1 it has 12, the fewest 10; with four states 2x2 has one
// solution of 4 presses and 3x3 one of 23; and a 2x2 board with six states showing 1, 2, 3 and 4 has
// none.
public sealed partial class LightsOutCompositeStatesTests
{
    [Theory]
    [InlineData(2, 3, 1, 8, 6)]
    [InlineData(2, 3, 2, 8, 4)]
    [InlineData(2, 2, 1, 1, 4)]
    [InlineData(3, 3, 1, 1, 23)]
    public void FourStates_EveryLightLit_HasTheSolutionsAndFewestPressesFound(int rows, int columns, int lit, int solutions, int fewest) =>
        Assert.Equal((solutions, fewest), SolutionsAndFewest<FourStates>(new GridPresses(rows, columns, GridDirections.Orthogonal, wraps: false), lit));

    [Fact]
    public void SixStates_EveryLightAtOne_HasTwelveSolutionsTheFewestTen() =>
        Assert.Equal((12, 10), SolutionsAndFewest<SixStates>(new GridPresses(2, 3, GridDirections.Orthogonal, wraps: false), lit: 1));

    [Fact]
    public void SixStates_ABoardOrthogonalToNoSolution_IsUnsolvable()
    {
        var rule = new GridPresses(2, 2, GridDirections.Orthogonal, wraps: false);
        var target = LightsOutRules<SixStates>.DarkeningTarget([1, 2, 3, 4]);

        Assert.False(ResidueRingLinearSystem<SixStates>.TrySolve(LightsOutRules<SixStates>.PressMatrix(rule), target, out _));
    }

    // Counts the board's solutions, solves it for its fewest presses, plays them, and checks it goes dark.
    private static (int Solutions, long Fewest) SolutionsAndFewest<TStates>(GridPresses rule, int lit)
        where TStates : struct, IModulus
    {
        var lights = Enumerable.Repeat(lit, rule.LightCount).ToArray();
        var matrix = LightsOutRules<TStates>.PressMatrix(rule);
        var target = LightsOutRules<TStates>.DarkeningTarget(lights);

        Assert.True(ResidueRingLinearSystem<TStates>.TrySolveLeastSum(matrix, target, out var presses));

        for (var button = 0; button < presses.Length; button++)
        {
            for (var press = 0; press < presses[button]; press++)
            {
                LightsOutRules<TStates>.Press(rule, lights, button);
            }
        }

        Assert.True(LightsOutRules<TStates>.IsDark(lights));
        return ((int)ResidueRingLinearSystem<TStates>.CountSolutions(matrix, target), presses.Sum());
    }

    private readonly struct FourStates : IModulus
    {
        public static long Value => 4;
    }

    private readonly struct SixStates : IModulus
    {
        public static long Value => 6;
    }
}
