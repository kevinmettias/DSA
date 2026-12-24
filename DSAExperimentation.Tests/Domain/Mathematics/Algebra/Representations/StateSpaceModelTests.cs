using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class StateSpaceModelTests
{
    [Fact]
    public void StateSpaceModel_StepsAndChecksControllabilityAndObservability()
    {
        var model = new StateSpaceModel(
            [[0, 1], [-2, -3]],
            [[0], [1]],
            [[1, 0]],
            [[0]]);

        var (nextState, output) = model.Step([1, 2], [0]);
        Assert.Equal([2, -8], nextState);
        Assert.Equal([1], output);
        Assert.True(model.IsControllable());
        Assert.True(model.IsObservable());

        var hidden = new StateSpaceModel(
            [[1, 0], [0, 2]],
            [[1], [0]],
            [[1, 0]],
            [[0]]);
        Assert.False(hidden.IsControllable());
        Assert.False(hidden.IsObservable());
    }

    // A diagonal system with distinct modes, each driven and measured, is controllable and observable
    // however slow or fast the modes are.
    [Theory]
    [InlineData(1e-6)]
    [InlineData(1e-3)]
    [InlineData(1.0)]
    [InlineData(1e6)]
    public void DistinctDrivenModes_AreControllableAtEveryTimeScale(double scale)
    {
        const int Modes = 20;
        var a = Enumerable.Range(0, Modes)
            .Select(row => Enumerable.Range(0, Modes).Select(column => row == column ? scale * (row + 1) : 0).ToArray())
            .ToArray();
        double[][] b = [.. Enumerable.Repeat(0, Modes).Select(_ => new[] { 1e-9 })];
        double[][] c = [[.. Enumerable.Repeat(1e9, Modes)]];
        var model = new StateSpaceModel(a, b, c, [[0]]);

        Assert.True(model.IsControllable());
        Assert.True(model.IsObservable());
    }

    // (1,1) is an eigenvector with eigenvalue 3, and in the second system (1,1,1) is in the kernel, so the input
    // reaches one direction only.
    [Theory]
    [InlineData(0)]
    [InlineData(20)]
    [InlineData(-20)]
    public void InputAlongAnEigenvector_IsNotControllableAtAnyScale(int exponent)
    {
        var eigen = Scaled([[1, 2], [3, 0]], exponent);
        var kernel = Scaled([[1, 2, -3], [3, -1, -2], [-2, 5, -3]], exponent);

        Assert.False(new StateSpaceModel(eigen, [[1], [1]], [[1, 0]], [[0]]).IsControllable());
        Assert.False(new StateSpaceModel(kernel, [[1], [1], [1]], [[1, 0, 0]], [[0]]).IsControllable());
    }

    // In the first system AB = (9,-3,-6) and A²B = -3AB. In the second AB = (11,12,8) is 4B plus a multiple of the
    // first axis, which A sends to zero. Each input reaches two directions out of three.
    [Theory]
    [InlineData(new double[] { -3, 0, 0, 2, 3, 0, 2, 0, 0 }, new double[] { -3, 1, 0 })]
    [InlineData(new double[] { 0, 3, 1, 0, 2, 3, 0, 2, 1 }, new double[] { 0, 3, 2 })]
    public void InputThatReachesAPlane_IsNotControllable(double[] entries, double[] input)
    {
        double[][] a = [.. entries.Chunk(3)];
        double[][] transposed = [.. Enumerable.Range(0, 3).Select(row => a.Select(source => source[row]).ToArray())];
        double[][] column = [.. input.Select(entry => new[] { entry })];

        Assert.False(new StateSpaceModel(a, column, [[1, 0, 0]], [[0]]).IsControllable());
        Assert.False(new StateSpaceModel(transposed, [[1], [0], [0]], [input], [[0]]).IsObservable());
    }

    // A coupling far below rounding error of the other entries still reaches the second state. The nearest doubles
    // to 0.1 and 0.2 do not add up to the nearest double to 0.3, so (1,1) is not quite an eigenvector here.
    [Fact]
    public void Entries_AreTakenAtTheirExactValues()
    {
        Assert.True(new StateSpaceModel([[1, 0], [1e-300, 1]], [[1], [0]], [[1, 0]], [[0]]).IsControllable());
        Assert.False(new StateSpaceModel([[1, 0], [0, 1]], [[1], [0]], [[1, 0]], [[0]]).IsControllable());
        Assert.True(new StateSpaceModel([[0.1, 0.2], [0.3, 0]], [[1], [1]], [[1, 0]], [[0]]).IsControllable());
    }

    // Small integer systems, where the determinants of all square blocks of [B, AB, A²B] decide the rank exactly.
    [Fact]
    public void SparseIntegerSystems_AgreeWithTheDeterminantOfTheControllabilityMatrix()
    {
        var random = new Random(20261223);
        var uncontrollable = 0;

        for (var trial = 0; trial < 20000; trial++)
        {
            var a = Enumerable.Range(0, 3)
                .Select(_ => Enumerable.Range(0, 3).Select(_ => random.Next(2) * random.Next(-3, 4)).ToArray())
                .ToArray();
            int[] first = [random.Next(-3, 4), random.Next(-3, 4), random.Next(-3, 4)];
            var second = Times(a, first);
            var third = Times(a, second);
            var determinant = (first[0] * ((second[1] * third[2]) - (second[2] * third[1])))
                - (second[0] * ((first[1] * third[2]) - (first[2] * third[1])))
                + (third[0] * ((first[1] * second[2]) - (first[2] * second[1])));
            var model = new StateSpaceModel(
                [.. a.Select(row => row.Select(entry => (double)entry).ToArray())],
                [.. first.Select(entry => new[] { (double)entry })],
                [[1, 0, 0]],
                [[0]]);

            Assert.Equal(determinant != 0, model.IsControllable());
            uncontrollable += determinant == 0 ? 1 : 0;
        }

        Assert.InRange(uncontrollable, 1000, 19000);

        static int[] Times(int[][] matrix, int[] vector) =>
            [.. matrix.Select(row => row.Zip(vector, (left, right) => left * right).Sum())];
    }

    private static double[][] Scaled(double[][] matrix, int exponent) =>
        [.. matrix.Select(row => row.Select(entry => Math.ScaleB(entry, exponent)).ToArray())];

    // A pushed mass gains h²/2 of position and h of speed from one unit of force held for h, and a mass on a spring turns.
    [Theory]
    [InlineData(0.1)]
    [InlineData(2.0)]
    public void Sampled_FollowsMotionsWithKnownSolutions(double interval)
    {
        var mass = StateSpaceModel.Sampled([[0, 1], [0, 0]], [[0], [1]], [[1, 0]], [[0]], interval).Step([3, 5], [2]).NextState;
        Assert.Equal(3 + (5 * interval) + (interval * interval), mass[0], 12);
        Assert.Equal(5 + (2 * interval), mass[1], 12);

        var spring = StateSpaceModel.Sampled([[0, 1], [-1, 0]], [[0], [1]], [[1, 0]], [[0]], interval).Step([1, 0], [3]).NextState;
        Assert.Equal(Math.Cos(interval) + (3 * (1 - Math.Cos(interval))), spring[0], 12);
        Assert.Equal(-Math.Sin(interval) + (3 * Math.Sin(interval)), spring[1], 12);
    }

    [Fact]
    public void Sampled_RefusesATimeThatIsNotPositive()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => StateSpaceModel.Sampled([[0]], [[1]], [[1]], [[0]], 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => StateSpaceModel.Sampled([[0]], [[1]], [[1]], [[0]], double.NaN));
    }
}
