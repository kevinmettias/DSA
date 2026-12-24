using DSAExperimentation.Domain.Mathematics.Algebra.Lie;
using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Lie;

public sealed class ScrewChainTests
{
    private const double Upper = 2.0;
    private const double Fore = 1.5;

    // Three hinges with upright axes and a slider: the arm that picks and places from above. The closed form is the
    // one of the textbooks: the angles add up, and each link points where the angles before it send it.
    [Fact]
    public void FourJoints_HaveThePoseOfTheClosedForm()
    {
        var arm = new ScrewChain(
            [
                Screw.Turning([0, 0, 1], [0, 0, 0]), Screw.Turning([0, 0, 1], [0, Upper, 0]),
                Screw.Turning([0, 0, 1], [0, Upper + Fore, 0]), Screw.Sliding([0, 0, 1]),
            ],
            Translation(0, Upper + Fore, 0.7));
        var random = new Random(164);

        for (var round = 0; round < 50; round++)
        {
            var amounts = Amounts(random, 4, Math.PI);
            var (first, second, turn) = (amounts[0], amounts[0] + amounts[1], amounts[0] + amounts[1] + amounts[2]);
            var expected = new[,]
            {
                { Math.Cos(turn), -Math.Sin(turn), 0, (-Upper * Math.Sin(first)) - (Fore * Math.Sin(second)) },
                { Math.Sin(turn), Math.Cos(turn), 0, (Upper * Math.Cos(first)) + (Fore * Math.Cos(second)) },
                { 0, 0, 1, 0.7 + amounts[3] },
                { 0, 0, 0, 1 },
            };

            Assert.True(RealMatrix.AreClose(expected, arm.Pose(amounts), 1e-12));
        }
    }

    // A threaded rod with a pitch of a quarter for each radian: after a whole turn it only has moved along.
    [Fact]
    public void AThread_AdvancesByItsPitch()
    {
        var rod = Screw.Turning([0, 0, 5], [3, 4, 0], pitch: 0.25);

        Assert.True(RealMatrix.AreClose(Translation(0, 0, Math.PI / 2.0), rod.Motion(Math.Tau), 1e-12));
        Assert.True(RealMatrix.AreClose(
            new[,] { { -1.0, 0, 0, 6 }, { 0, -1, 0, 8 }, { 0, 0, 1, -Math.PI / 4.0 }, { 0, 0, 0, 1 } }, rod.Motion(-Math.PI), 1e-12));
    }

    [Fact]
    public void Velocities_AreTheSlopesOfThePose()
    {
        var random = new Random(3);
        var arm = RandomArm(random, 6);
        var amounts = Amounts(random, 6, 2.0);
        var velocities = arm.Velocities(amounts);

        for (var joint = 0; joint < 6; joint++)
        {
            var (more, less) = (arm.Pose(Changed(amounts, joint, 1e-5)), arm.Pose(Changed(amounts, joint, -1e-5)));
            var slope = RealMatrix.Tabulate(4, 4, (row, column) => (more[row, column] - less[row, column]) / 2e-5);

            Assert.True(RealMatrix.AreClose(slope, velocities[joint], 1e-7));
        }
    }

    // The law of cosines gives the elbow, once bent to each side; the first guess decides which is found.
    [Theory]
    [InlineData(1.0)]
    [InlineData(-1.0)]
    public void TwoLinks_BendAsTheLawOfCosinesSays(double side)
    {
        var arm = new ScrewChain(
            [Screw.Turning([0, 0, 1], [0, 0, 0]), Screw.Turning([0, 0, 1], [Upper, 0, 0])], Translation(Upper + Fore, 0, 0));
        var (across, up) = (1.2, 2.1);
        var elbow = side * Math.Acos(((across * across) + (up * up) - (Upper * Upper) - (Fore * Fore)) / (2.0 * Upper * Fore));
        var shoulder = Math.Atan2(up, across) - Math.Atan2(Fore * Math.Sin(elbow), Upper + (Fore * Math.Cos(elbow)));
        var (cosine, sine) = (Math.Cos(shoulder + elbow), Math.Sin(shoulder + elbow));
        var target = new[,] { { cosine, -sine, 0, across }, { sine, cosine, 0, up }, { 0, 0, 1, 0 }, { 0, 0, 0, 1 } };

        var found = arm.Reach(target, [shoulder + 0.4, elbow - (0.3 * side)]);

        Assert.NotNull(found);
        Assert.Equal(shoulder, found[0], 1e-9);
        Assert.Equal(elbow, found[1], 1e-9);
    }

    // Seven joints leave one motion that does not move the hand, so the amounts found need not be the ones hidden.
    [Theory]
    [InlineData(6)]
    [InlineData(7)]
    public void AHiddenPose_IsReached(int joints)
    {
        var random = new Random(joints);
        for (var round = 0; round < 30; round++)
        {
            var arm = RandomArm(random, joints);
            var hidden = Amounts(random, joints, 2.0);
            var target = arm.Pose(hidden);

            var found = arm.Reach(target, [.. hidden.Select(amount => amount + (0.2 * random.NextDouble()))]);

            Assert.NotNull(found);
            Assert.True(RealMatrix.AreClose(target, arm.Pose(found), 1e-9));
        }
    }

    [Fact]
    public void APlaceBeyondTheArm_IsNotReached()
    {
        var arm = new ScrewChain([Screw.Turning([0, 0, 1], [0, 0, 0])], Translation(1, 0, 0));

        Assert.Null(arm.Reach(Translation(0, 2, 0), [0.3]));
    }

    [Fact]
    public void ADirectionWithoutLength_IsRefused()
    {
        Assert.Throws<ArgumentException>(() => Screw.Sliding([0, 0, 0]));
        Assert.Throws<ArgumentException>(() => new ScrewChain([Screw.Sliding([1, 0, 0])], Translation(0, 0, 0)).Pose([1, 2]));
    }

    private static double[] Amounts(Random random, int count, double most) =>
        [.. Enumerable.Range(0, count).Select(_ => most * ((2.0 * random.NextDouble()) - 1.0))];

    private static double[] Changed(double[] amounts, int joint, double change) =>
        [.. amounts.Select((amount, index) => index == joint ? amount + change : amount)];

    private static ScrewChain RandomArm(Random random, int joints) => new(
        [.. Enumerable.Range(0, joints).Select(joint =>
            joint == 2 ? Screw.Sliding(Amounts(random, 3, 1.0)) : Screw.Turning(Amounts(random, 3, 1.0), Amounts(random, 3, 2.0)))],
        Translation(1, 2, 3));

    private static double[,] Translation(double across, double along, double up) =>
        new[,] { { 1.0, 0, 0, across }, { 0, 1, 0, along }, { 0, 0, 1, up }, { 0, 0, 0, 1 } };
}
