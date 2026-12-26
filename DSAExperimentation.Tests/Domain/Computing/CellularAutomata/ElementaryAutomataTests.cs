using DSAExperimentation.Domain.Computing.CellularAutomata;

namespace DSAExperimentation.Tests.Domain.Computing.CellularAutomata;

// Elementary cellular automaton rules.
public sealed class ElementaryAutomataTests
{
    [Fact]
    public void Rules_ZeroAndIdentityBehaveAsExpected()
    {
        var zero = new ElementaryAutomaton(0);
        var identity = new ElementaryAutomaton(204);

        Assert.False(zero.Next(true, true, true));
        Assert.True(new ElementaryAutomaton(255).Next(false, false, false));
        Assert.True(identity.Next(false, true, false));
        Assert.False(identity.Next(true, false, true));
        Assert.Equal([false, true, false], identity.After([false, true, false], 1));
    }

    // From one live cell, rule 90 leaves the odd binomial coefficients alive, which is Sierpinski's triangle.
    [Fact]
    public void After_RuleNinety_DrawsPascalsTriangleModuloTwo()
    {
        var row = new bool[33];
        row[16] = true;

        for (var generation = 0; generation <= 16; generation++)
        {
            var expected = new bool[33];

            for (var chosen = 0; chosen <= generation; chosen++)
            {
                // Kummer: a binomial coefficient is odd when no digit is carried in adding its two parts in binary.
                expected[16 - generation + (2 * chosen)] = (chosen & (generation - chosen)) == 0;
            }

            Assert.Equal(expected, new ElementaryAutomaton(90).After(row, generation));
        }
    }

    // Wolfram's classes as Martinez tabulates them for the 88 rules that differ by more than a reflection or an
    // exchange of the two colours ("A Note on Elementary Cellular Automata Classification", table 2).
    [Fact]
    public void Classification_IsWolframsForEveryRule()
    {
        int[] homogeneous = [0, 8, 32, 40, 128, 136, 160, 168];
        int[] chaotic = [18, 22, 30, 45, 60, 90, 105, 122, 126, 146, 150];
        int[] complex = [41, 54, 106, 110];
        var representatives = new HashSet<int>();

        for (var rule = 0; rule < 256; rule++)
        {
            var reflected = Conjugate(rule, reflect: true, exchange: false);
            var exchanged = Conjugate(rule, reflect: false, exchange: true);
            var representative = new[] { rule, reflected, exchanged, Conjugate(exchanged, reflect: true, exchange: false) }.Min();
            representatives.Add(representative);

            var expected = homogeneous.Contains(representative) ? WolframClass.Homogeneous
                : chaotic.Contains(representative) ? WolframClass.Chaotic
                : complex.Contains(representative) ? WolframClass.Complex
                : WolframClass.Periodic;
            Assert.Equal(expected, new ElementaryAutomaton(rule).Classification);
        }

        Assert.Equal(88, representatives.Count);
        Assert.Equal(WolframClass.Complex, new ElementaryAutomaton(124).Classification);
        Assert.Equal(WolframClass.Homogeneous, new ElementaryAutomaton(255).Classification);
        Assert.Equal(WolframClass.Periodic, new ElementaryAutomaton(170).Classification);
    }

    private static int Conjugate(int rule, bool reflect, bool exchange)
    {
        var result = 0;
        for (var pattern = 0; pattern < 8; pattern++)
        {
            var source = reflect ? ((pattern & 1) << 2) | (pattern & 2) | (pattern >> 2) : pattern;
            var cell = exchange ? 1 - ((rule >> (7 - source)) & 1) : (rule >> source) & 1;
            result |= cell << pattern;
        }

        return result;
    }
}
