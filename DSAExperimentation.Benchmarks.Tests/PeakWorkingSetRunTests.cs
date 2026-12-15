using DSAExperimentation.Benchmarks.ProblemSolutions;

namespace DSAExperimentation.Benchmarks.Tests;

// A reading taken alone (ARCHITECTURE 21.14): the `peak` verb, run in the benchmark executable, starts the executable
// again for each reading of each case - under the dotnet host, handing it the benchmarks assembly - and reads back its
// two marks, writing a line per case whose last column is the rise between them.
public sealed partial class PeakWorkingSetRunTests
{
    [Fact]
    public void ReadAlone_EveryCaseOfAClassThroughThePeakVerb_WritesItsMarksAndTheirRise()
    {
        var lines = PeakWorkingSetVerbs.PeakLinesOf(nameof(PowerOfTwoBenchmarks));

        Assert.Equal(PeakWorkingSetCaseCommand.CasesOf(typeof(PowerOfTwoBenchmarks)).Count, lines.Count);
        Assert.All(lines, columns => Assert.True(HasMarksAndTheirRise(columns), string.Join(' ', columns)));
    }

    // A line's last three columns: a mark once prepared, a mark no lower once run, and the difference between them.
    private static bool HasMarksAndTheirRise(string[] columns)
    {
        if (columns is not [_, _, _, var prepared, var ran, var rise])
        {
            return false;
        }

        var (preparedBytes, ranBytes) = (PeakWorkingSetVerbs.Bytes(prepared), PeakWorkingSetVerbs.Bytes(ran));

        return preparedBytes > 0 && ranBytes >= preparedBytes && PeakWorkingSetVerbs.Bytes(rise) == ranBytes - preparedBytes;
    }
}
