using DSAExperimentation.Domain.Science.Chemistry;
using DSAExperimentation.Operations.Modules.Representations;
using DSAExperimentation.Transformations.LinearMaps;

namespace DSAExperimentation.Tests.Domain.Science.Chemistry;

// Molecules as positions and generated point groups, checked against the mode counts and symmetry types in the textbooks.
public sealed partial class MathematicalChemistryTests
{
    private static readonly double[,] XyMirror = Diagonal(1, 1, -1);
    private static readonly double[,] XzMirror = Diagonal(1, -1, 1);
    private static readonly double[,] Inversion = Diagonal(-1, -1, -1);
    private static readonly double[,] FourfoldRotoreflection = { { 0, 1, 0 }, { -1, 0, 0 }, { 0, 0, -1 } };
    private static readonly double[,] AxisCycle = { { 0, 0, 1 }, { 1, 0, 0 }, { 0, 1, 0 } };

    private static readonly double[][] Water = [[0, 0, 0], [0.8, 0, 0.6], [-0.8, 0, 0.6]];
    private static readonly double[][] CarbonDioxide = [[0, 0, 0], [0, 0, 1.2], [0, 0, -1.2]];
    private static readonly double[][] HydrogenCyanide = [[0, 0, -1.1], [0, 0, 0], [0, 0, 1.2]];
    private static readonly double[][] Methane = [[0, 0, 0], [1, 1, 1], [1, -1, -1], [-1, 1, -1], [-1, -1, 1]];
    private static readonly double[][] SulfurHexafluoride = [[0, 0, 0], [1, 0, 0], [-1, 0, 0], [0, 1, 0], [0, -1, 0], [0, 0, 1], [0, 0, -1]];

    [Fact]
    public void MolecularVibrations_CountTheModesOfEachSymmetryType()
    {
        var water = Generated(PointGroupModels.CyclicRotation(2, 1), XzMirror);
        var waterModes = MolecularVibrations.Character(water, Water);
        Assert.Equal((3, 2, 0, 1, 0), (Dimension(waterModes, water), Count(waterModes, water, Trivial), Count(waterModes, water, Pseudoscalar),
            Count(waterModes, water, g => g[0, 0]), Count(waterModes, water, g => g[1, 1])));

        // Methane: one breathing mode, one E and two T2.
        var tetrahedral = Generated(AxisCycle, FourfoldRotoreflection);
        var methaneModes = MolecularVibrations.Character(tetrahedral, Methane);
        Assert.Equal((24, 9), (tetrahedral.Length, Dimension(methaneModes, tetrahedral)));
        Assert.Equal((1, 0, 1, 0, 2), (Count(methaneModes, tetrahedral, Trivial), Count(methaneModes, tetrahedral, Pseudoscalar),
            Count(methaneModes, tetrahedral, AxisPair), Count(methaneModes, tetrahedral, Turns), Count(methaneModes, tetrahedral, Trace)));

        // Carbon dioxide: two stretches and one bend, which is a pair. That is 3N - 5 modes and not 3N - 6.
        var axial = Generated(PointGroupModels.CyclicRotation(6, 1), XzMirror);
        Assert.All([CarbonDioxide, HydrogenCyanide], linear =>
        {
            var modes = MolecularVibrations.Character(axial, linear);
            Assert.Equal((4, 2, 1), (Dimension(modes, axial), Count(modes, axial, Trivial), Count(modes, axial, AcrossTheAxis)));
        });
    }

    [Fact]
    public void MolecularVibrations_AMoleculeTheOperationsDoNotKeep_Throws()
    {
        var group = Generated(PointGroupModels.CyclicRotation(2, 1), XzMirror);

        Assert.Throws<ArgumentException>(() => MolecularVibrations.Character(group, [[0, 0, 0]]));
        Assert.Throws<ArgumentException>(() => MolecularVibrations.Character(group, [[0, 0, 0], [0.8, 0, 0.6]]));
        Assert.Throws<ArgumentException>(() => MolecularVibrations.Character(group, [[0, 0, 0], [0, 0, 0]]));
        Assert.Throws<ArgumentException>(() => MolecularVibrations.Character(group, [[0, 0], [0, 1], [0, -1]]));
        Assert.Throws<ArgumentException>(() => MolecularVibrations.Character([.. group.Take(3)], Water));
    }

    // The theorem's own case: in a nonlinear molecule every degenerate state distorts, whatever the group.
    [Fact]
    public void PredictsDistortion_EveryDegenerateStateOfANonlinearMolecule()
    {
        AssertDistorts(3, true, AcrossTheAxis);
        AssertDistorts(4, true, AcrossTheAxis);
        AssertDistorts(3, false, Trivial, Pseudoscalar);
        AssertDistorts(4, false, Trivial, Pseudoscalar);

        var tetrahedral = Generated(AxisCycle, FourfoldRotoreflection);
        Assert.All([AxisPair, Turns, Trace], state => Assert.True(Distorts(tetrahedral, Methane, state)));
        Assert.All([Trivial, Pseudoscalar], state => Assert.False(Distorts(tetrahedral, Methane, state)));

        var octahedral = Generated(AxisCycle, FourfoldRotoreflection, Inversion);
        Assert.Equal(48, octahedral.Length);
        Assert.All([AxisPair, Turns, Trace], state => Assert.True(Distorts(octahedral, SulfurHexafluoride, state)));
        Assert.All([Trivial, Pseudoscalar], state => Assert.False(Distorts(octahedral, SulfurHexafluoride, state)));
    }

    // A linear molecule's bend has angular momentum 1 about the axis, and the square of a state only 0 and an even number.
    [Fact]
    public void PredictsDistortion_NoStateOfALinearMolecule()
    {
        var axial = Generated(PointGroupModels.CyclicRotation(6, 1), XzMirror);
        double Delta(double[,] g) => (AcrossTheAxis(g) * AcrossTheAxis(g)) - 1 - Pseudoscalar(g);

        Assert.All([Trivial, Pseudoscalar, AcrossTheAxis, Delta], state =>
        {
            Assert.False(Distorts(axial, CarbonDioxide, state));
            Assert.False(Distorts(axial, HydrogenCyanide, state));
        });
    }

    // The fourfold rotation-reflection group has neither a mirror nor an inversion, and its molecules are still not chiral.
    [Fact]
    public void IsChiral_OnlyWithoutAnyImproperOperation()
    {
        Assert.True(ChiralityModels.IsChiral([Diagonal(1, 1, 1)]));
        Assert.True(ChiralityModels.IsChiral(PointGroupModels.Cyclic(3)));
        Assert.True(ChiralityModels.IsChiral(Generated(AxisCycle, PointGroupModels.CyclicRotation(2, 1))));
        Assert.False(ChiralityModels.IsChiral(Generated(XyMirror)));
        Assert.False(ChiralityModels.IsChiral(Generated(Inversion)));
        Assert.False(ChiralityModels.IsChiral(Generated(FourfoldRotoreflection)));
        Assert.Throws<ArgumentException>(() => ChiralityModels.IsChiral([FourfoldRotoreflection]));
    }

    // Feinberg's example: A <-> 2B, and A + C <-> D -> B + E -> A + C. Five complexes, two classes, rank three.
    [Fact]
    public void Deficiency_AndWeakReversibility_AreReadOffTheNetwork()
    {
        (int[], int[])[] feinberg = [([0], [1, 1]), ([1, 1], [0]), ([0, 2], [3]), ([3], [2, 0]), ([3], [1, 4]), ([4, 1], [0, 2])];
        Assert.Equal(0, ReactionNetworkCrownLaws.Deficiency(5, feinberg));
        Assert.True(ReactionNetworkCrownLaws.IsWeaklyReversible(feinberg));
        Assert.True(ReactionNetworkCrownLaws.GuaranteesUniqueStableEquilibrium(5, feinberg));

        // Without the last reaction nothing leads back from B + E.
        Assert.Equal(0, ReactionNetworkCrownLaws.Deficiency(5, feinberg[..^1]));
        Assert.False(ReactionNetworkCrownLaws.IsWeaklyReversible(feinberg[..^1]));
        Assert.False(ReactionNetworkCrownLaws.GuaranteesUniqueStableEquilibrium(5, feinberg[..^1]));

        // Schloegl's 2X <-> 3X and X <-> nothing. At rates 6, 1, 11, 6 its x' = 6 - 11x + 6x^2 - x^3 rests at 1, 2 and 3.
        (int[], int[])[] schloegl = [([0, 0], [0, 0, 0]), ([0, 0, 0], [0, 0]), ([0], []), ([], [0])];
        Assert.Equal(1, ReactionNetworkCrownLaws.Deficiency(1, schloegl));
        Assert.True(ReactionNetworkCrownLaws.IsWeaklyReversible(schloegl));
        Assert.False(ReactionNetworkCrownLaws.GuaranteesUniqueStableEquilibrium(1, schloegl));

        // A one-way ring is weakly reversible although no single reaction is.
        (int[], int[])[] ring = [([0], [1]), ([1], [2]), ([2], [0])];
        Assert.True(ReactionNetworkCrownLaws.GuaranteesUniqueStableEquilibrium(3, ring));
    }

    // A ring of n atoms in the plane under C_nv, whose mirror planes hold the axis.
    private static void AssertDistorts(int size, bool expected, params Func<double[,], double>[] states)
    {
        var group = Generated(PointGroupModels.CyclicRotation(size, 1), XzMirror);
        double[][] ring = [.. Enumerable.Range(0, size).Select(atom => 2 * Math.PI * atom / size).Select(angle => new[] { Math.Cos(angle), Math.Sin(angle), 0 })];

        Assert.Equal(2 * size, group.Length);
        Assert.All(states, state => Assert.Equal(expected, Distorts(group, ring, state)));
    }

    private static bool Distorts(double[][,] group, double[][] atoms, Func<double[,], double> state) =>
        JahnTeller.PredictsDistortion(group, atoms, [.. group.Select(state)]);

    // Every product of the generators.
    private static double[][,] Generated(params double[][,] generators)
    {
        List<double[,]> group = [Diagonal(1, 1, 1)];

        for (var next = 0; next < group.Count; next++)
        {
            foreach (var product in generators.Select(generator => RealMatrix.Product(generator, group[next])).ToList())
            {
                if (!group.Any(element => RealMatrix.AreClose(element, product, 1e-9)))
                {
                    group.Add(product);
                }
            }
        }

        return [.. group];
    }

    private static int Dimension(double[] modes, double[][,] group) =>
        (int)Math.Round(modes[Array.FindIndex(group, element => RealMatrix.AreClose(element, Diagonal(1, 1, 1), 1e-9))]);

    private static int Count(double[] modes, double[][,] group, Func<double[,], double> type)
    {
        var count = RealCharacter.Pairing(modes, [.. group.Select(type)]);

        Assert.Equal(Math.Round(count), count, 9);
        return (int)Math.Round(count);
    }

    private static double[,] Diagonal(double x, double y, double z) => new[,] { { x, 0, 0 }, { 0, y, 0 }, { 0, 0, z } };

    private static double Trivial(double[,] element) => 1;

    // The determinant of an orthogonal matrix is the triple product of its columns.
    private static double Pseudoscalar(double[,] g) =>
        (g[0, 0] * ((g[1, 1] * g[2, 2]) - (g[1, 2] * g[2, 1])))
        - (g[0, 1] * ((g[1, 0] * g[2, 2]) - (g[1, 2] * g[2, 0])))
        + (g[0, 2] * ((g[1, 0] * g[2, 1]) - (g[1, 1] * g[2, 0])));

    private static double Trace(double[,] g) => g[0, 0] + g[1, 1] + g[2, 2];

    private static double Turns(double[,] g) => Pseudoscalar(g) * Trace(g);

    private static double AcrossTheAxis(double[,] g) => g[0, 0] + g[1, 1];

    // How the three axes are permuted, whichever way each then points, less the trivial part: the cubic groups' E.
    private static double AxisPair(double[,] g) => Math.Abs(g[0, 0]) + Math.Abs(g[1, 1]) + Math.Abs(g[2, 2]) - 1;
}
