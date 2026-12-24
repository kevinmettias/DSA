using DSAExperimentation.Domain.Mathematics.Algebra.Representations;

namespace DSAExperimentation.Tests.Domain.Mathematics.Algebra.Representations;

public sealed class StabilizerCodeTests
{
    [Fact]
    public void BitFlipCode_SyndromesAndCorrectsSingleXErrors()
    {
        var code = StabilizerCode.BitFlipThreeQubit();

        Assert.Equal([1, 0], code.Syndrome(PauliString.Parse("XII")));
        Assert.Equal([1, 1], code.Syndrome(PauliString.Parse("IXI")));
        Assert.Equal([0, 1], code.Syndrome(PauliString.Parse("IIX")));

        for (var qubit = 0; qubit < 3; qubit++)
        {
            var error = PauliString.Single(3, qubit, PauliOperator.X);
            Assert.Equal(error, code.LeastErrorOf(code.Syndrome(error)));
        }
    }

    [Fact]
    public void PhaseFlipCode_SyndromesAndCorrectsSingleZErrors()
    {
        var code = StabilizerCode.PhaseFlipThreeQubit();

        Assert.Equal([1, 0], code.Syndrome(PauliString.Parse("ZII")));
        Assert.Equal([1, 1], code.Syndrome(PauliString.Parse("IZI")));
        Assert.Equal([0, 1], code.Syndrome(PauliString.Parse("IIZ")));
        Assert.Equal(PauliString.Parse("IZI"), code.LeastErrorOf([1, 1]));
        Assert.True(code.LeastErrorOf([0, 0]).IsIdentity);
        Assert.Throws<ArgumentException>(() => code.LeastErrorOf([1]));
    }

    // The parameters [[n, k, d]] as they are published.
    public static TheoryData<string, int, int, int> Published => new()
    {
        { "bit flip", 3, 1, 1 }, { "phase flip", 3, 1, 1 }, { "five", 5, 1, 3 }, { "Steane", 7, 1, 3 }, { "Shor", 9, 1, 3 },
        { "toric 2", 8, 2, 2 }, { "toric 3", 18, 2, 3 }, { "toric 4", 32, 2, 4 },
    };

    [Theory]
    [MemberData(nameof(Published))]
    public void Distance_PublishedCodes_IsThePublishedOne(string name, int qubits, int logical, int distance)
    {
        var code = Named(name);

        Assert.Equal((qubits, logical, distance), (code.QubitCount, code.LogicalQubitCount, code.Distance()));
        Assert.Throws<InvalidOperationException>(() => new StabilizerCode(2, [PauliString.Parse("XX"), PauliString.Parse("ZZ")]).Distance());
    }

    // All errors on fewer than d/2 qubits, for the toric code of distance 5 random ones.
    [Theory]
    [InlineData("five", 1)]
    [InlineData("Steane", 1)]
    [InlineData("Shor", 1)]
    [InlineData("toric 3", 1)]
    [InlineData("toric 5", 2)]
    public void LeastErrorOf_ErrorsWithinTheDistance_UndoesThem(string name, int weight)
    {
        var code = Named(name);
        var random = new Random(9);
        var singles = Enumerable.Range(0, code.QubitCount)
            .SelectMany(qubit => "XYZ".Select(letter => PauliString.Parse(new string('I', qubit) + letter + new string('I', code.QubitCount - qubit - 1)))).ToArray();
        var errors = weight == 1 ? singles : [.. Enumerable.Range(0, 100).Select(_ => singles[random.Next(singles.Length)].Times(singles[random.Next(singles.Length)]))];

        Assert.All(errors, error => Assert.True(code.IsStabilizer(error.Times(code.LeastErrorOf(code.Syndrome(error))))));
    }

    // Codes from random commuting strings, against all 4ⁿ strings and all products of the generators.
    [Fact]
    public void DistanceAndLeastError_RandomCodes_MatchTheListOfAllErrors()
    {
        const int Qubits = 5;
        var random = new Random(10);
        PauliString[] all = [.. Enumerable.Range(0, 1 << (2 * Qubits)).Select(code =>
            PauliString.Parse(string.Concat(Enumerable.Range(0, Qubits).Select(qubit => "IXYZ"[(code >> (2 * qubit)) & 3]))))];
        int Weight(PauliString error) => error.Operators.Count(own => own != PauliOperator.Identity);

        for (var round = 0; round < 25; round++)
        {
            var generators = new List<PauliString>();
            HashSet<PauliString> group = [PauliString.IdentityString(Qubits)];

            for (var count = random.Next(1, Qubits); generators.Count < count;)
            {
                var next = all[random.Next(all.Length)];

                if (!group.Contains(next) && generators.TrueForAll(next.CommutesWith))
                {
                    generators.Add(next);
                    group.UnionWith(group.Select(next.Times).ToArray());
                }
            }

            var code = new StabilizerCode(Qubits, generators);
            Assert.All(all, error => Assert.Equal(group.Contains(error), code.IsStabilizer(error)));
            Assert.Equal(all.Where(error => generators.TrueForAll(error.CommutesWith) && !group.Contains(error)).Min(Weight), code.Distance());

            foreach (var sameSyndrome in all.GroupBy(error => string.Join(' ', generators.Select(generator => generator.CommutesWith(error) ? 0 : 1))))
            {
                var least = code.LeastErrorOf([.. sameSyndrome.Key.Split(' ').Select(int.Parse)]);
                Assert.Contains(least, sameSyndrome);
                Assert.Equal(sameSyndrome.Min(Weight), Weight(least));
            }
        }
    }

    // The generators must have a common eigenvector to encode in, so they commute; one that is a product of the others
    // checks nothing new.
    [Fact]
    public void Generators_MustCommuteAndBeIndependent()
    {
        PauliString[] Strings(params string[] letters) => [.. letters.Select(PauliString.Parse)];

        Assert.Throws<ArgumentException>(() => new StabilizerCode(2, Strings("XI", "ZI")));
        Assert.Throws<ArgumentException>(() => new StabilizerCode(2, Strings("XX", "ZZ", "YY")));
        Assert.Throws<ArgumentException>(() => new StabilizerCode(2, Strings("II")));
        Assert.Equal(2, new StabilizerCode(2, Strings("XX", "ZZ")).GeneratorCount);
    }

    [Fact]
    public void PauliStrings_WithTheSameOperators_AreEqual()
    {
        Assert.Equal(PauliString.Parse("IXI"), PauliString.Single(3, 1, PauliOperator.X));
        Assert.NotEqual(PauliString.Single(3, 1, PauliOperator.X), PauliString.Single(3, 1, PauliOperator.Y));
        Assert.Single(new HashSet<PauliString> { PauliString.IdentityString(2), PauliString.IdentityString(2) });
        Assert.Equal(PauliString.Parse("YZIX"), PauliString.Parse("XZXI").Times(PauliString.Parse("ZIXX")));
        Assert.Throws<ArgumentException>(() => PauliString.Parse("XQ"));
    }

    private static StabilizerCode Named(string name) => name switch
    {
        "bit flip" => StabilizerCode.BitFlipThreeQubit(),
        "phase flip" => StabilizerCode.PhaseFlipThreeQubit(),
        "five" => StabilizerCode.FiveQubit(),
        "Steane" => StabilizerCode.Steane(),
        "Shor" => StabilizerCode.Shor(),
        _ => StabilizerCode.Toric(name[^1] - '0'),
    };
}
